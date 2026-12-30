"""Safety and incremental wiring checks for shared-src study deployment."""
from pathlib import Path
import json
import sys
import tempfile
import unittest
from unittest.mock import patch
import xml.etree.ElementTree as ET

import study_deployment as exporter
from lesson_text import platform_text

ROOT = Path(__file__).resolve().parents[1]


class ExportTests(unittest.TestCase):
    def setUp(self):
        artifacts = ROOT / 'artifacts'
        artifacts.mkdir(exist_ok=True)
        self.temporary = tempfile.TemporaryDirectory(prefix='study-test-', dir=artifacts)
        self.base = Path(self.temporary.name).resolve()
        assert self.base.is_relative_to(artifacts.resolve())
        self.lessons = self.base / 'Lessons000_Basic'
        self.first = self.lessons / 'KifuwarabeShogiMaple.Step01_First/starter'
        self.second = self.lessons / 'KifuwarabeShogiMaple.Step02_Second/starter'
        for n, folder in [(1, self.first), (2, self.second)]:
            (folder / 'src').mkdir(parents=True)
            (folder / 'src/Program.cs').write_text('System.Console.WriteLine("entry");', encoding='utf-8')
            own = 'Shared.cs' if n == 1 else 'NewPart.cs'
            (folder / 'src' / own).write_text(f'class {Path(own).stem} {{ }}', encoding='utf-8')
            inherited = '<Compile Include="../../KifuwarabeShogiMaple.Step01_First/starter/src/Shared.cs" />' if n == 2 else ''
            (folder / f'Step{n:02d}.Starter.csproj').write_text(
                '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
                '<TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings>'
                '</PropertyGroup><ItemGroup><Compile Include="src/**/*.cs" />' + inherited + '</ItemGroup></Project>', encoding='utf-8')
        self.destination = self.base / 'work/practice'

    def tearDown(self):
        self.temporary.cleanup()

    def plan(self, step=1, destination=None, previous=()):
        return exporter.make_plan(step, destination or self.destination, previous, self.lessons)

    def deploy(self, step=1):
        plan = self.plan(step)
        exporter.apply_plan(plan)
        return plan

    def snapshot(self):
        return {p.relative_to(self.destination): p.read_bytes() for p in self.destination.rglob('*') if p.is_file()}

    def legacy_guide(self, edited=False):
        self.deploy()
        old=self.destination/'studies/Step01/README.md'
        new=old.with_name('Step01-Guide.md')
        new.rename(old)
        state_path=self.destination/exporter.STATE
        state=json.loads(state_path.read_bytes())
        state['files']['studies/Step01/README.md']=state['files'].pop('studies/Step01/Step01-Guide.md')
        solution=self.destination/'KifuwarabePractice.slnx'
        solution.write_bytes(solution.read_bytes().replace(b'Step01/Step01-Guide.md',b'Step01/README.md'))
        state['files']['KifuwarabePractice.slnx']['sha256']=exporter.digest(solution.read_bytes())
        state_path.write_text(json.dumps(state),encoding='utf-8')
        if edited:
            old.write_text(old.read_text(encoding='utf-8')+'\nMy notes\n[All lessons](../README.md)\n',encoding='utf-8')
        return old,new

    def test_legacy_document_rename_preserves_notes_and_rewrites_links(self):
        old,new=self.legacy_guide(edited=True)
        before=self.snapshot()
        plan=self.plan()
        self.assertEqual(before,self.snapshot())
        self.assertEqual(plan.renames[old.relative_to(self.destination)],new.relative_to(self.destination))
        exporter.apply_plan(plan)
        self.assertFalse(old.exists())
        text=new.read_text(encoding='utf-8')
        self.assertIn('My notes',text)
        self.assertIn('[All lessons](../Study-Guide.md)',text)
        self.assertNotIn('Step01/Step01-Guide.md',(self.destination/'KifuwarabePractice.slnx').read_text(encoding='utf-8'))
        self.assertFalse(self.plan().files)
        self.assertFalse(self.plan().renames)

    def test_document_rename_collision_never_overwrites_files(self):
        old,new=self.legacy_guide()
        new.write_bytes(b'existing notes')
        before=self.snapshot()
        with self.assertRaises(exporter.ExportError):self.plan()
        self.assertEqual(before,self.snapshot())

    def old_exercise(self, edited=False):
        self.deploy()
        path=self.destination/'studies/Step01/exercises/Step01-Exercise.md'
        path.parent.mkdir()
        path.write_bytes(b'# Original exercise\n')
        state_path=self.destination/exporter.STATE
        state=json.loads(state_path.read_bytes())
        state['files'][path.relative_to(self.destination).as_posix()]={'mode':'preserve','sha256':exporter.digest(path.read_bytes())}
        state_path.write_text(json.dumps(state),encoding='utf-8')
        if edited:path.write_bytes(b'# Original exercise\nMy exercise notes\n')
        return path

    def test_consolidation_removes_old_exercise_and_empty_directory(self):
        old=self.old_exercise()
        source=self.destination/'src/Shared.cs'
        source.write_bytes(b'class Shared { /* learner */ }')
        plan=exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True)
        self.assertTrue(old.exists())
        exporter.apply_plan(plan)
        self.assertFalse(old.parent.exists())
        self.assertEqual(source.read_bytes(),b'class Shared { /* learner */ }')
        self.assertFalse(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True).files)

    def test_consolidation_keeps_edited_notes_and_unknown_files(self):
        old=self.old_exercise(edited=True)
        unknown=old.parent/'my-notes.txt';unknown.write_bytes(b'personal')
        guide=self.destination/'studies/Step01/Step01-Guide.md'
        guide.write_bytes(guide.read_bytes()+b'\nMy guide notes\n')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertFalse(old.exists())
        self.assertEqual(unknown.read_bytes(),b'personal')
        self.assertIn('My exercise notes',guide.read_text(encoding='utf-8'))
        self.assertIn('My guide notes',guide.read_text(encoding='utf-8'))
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertIn('My exercise notes',guide.read_text(encoding='utf-8'))

    def test_consolidation_stops_when_old_document_changes_after_preview(self):
        old=self.old_exercise()
        plan=exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True)
        old.write_bytes(b'new personal notes')
        before=self.snapshot()
        with self.assertRaises(exporter.ExportError):exporter.apply_plan(plan)
        self.assertEqual(before,self.snapshot())

    def test_edited_project_readme_keeps_notes_but_follows_document_renames(self):
        self.legacy_guide()
        readme=self.destination/'README.md'
        readme.write_text('My project notes\n[Lesson](studies/Step01/README.md)\n',encoding='utf-8')
        exporter.apply_plan(self.plan())
        self.assertEqual(readme.read_text(encoding='utf-8'),'My project notes\n[Lesson](studies/Step01/Step01-Guide.md)\n')

    def test_document_edit_after_rename_preview_stops_safely(self):
        old,new=self.legacy_guide()
        plan=self.plan()
        old.write_bytes(b'edited after preview')
        before=self.snapshot()
        with self.assertRaises(exporter.ExportError):exporter.apply_plan(plan)
        self.assertEqual(before,self.snapshot())
        self.assertFalse(new.exists())

    def test_document_created_after_rename_preview_is_preserved(self):
        old,new=self.legacy_guide()
        plan=self.plan()
        new.write_bytes(b'created after preview')
        before=self.snapshot()
        with self.assertRaises(exporter.ExportError):exporter.apply_plan(plan)
        self.assertEqual(before,self.snapshot())

    def test_refresh_updates_only_unedited_template_files(self):
        self.deploy(1)
        own = self.first/'src/Shared.cs'
        own.write_bytes(b'class Shared { /* revised skeleton */ }')
        (self.first.parent/'Step01-Guide.md').write_text('# Guide\n[Shared](starter/src/Shared.cs)\n', encoding='utf-8')
        plan=exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True)
        self.assertEqual((self.destination/'src/Shared.cs').read_bytes(),b'class Shared { }')
        exporter.apply_plan(plan)
        self.assertEqual((self.destination/'src/Shared.cs').read_bytes(),own.read_bytes())
        self.assertIn('../../src/Shared.cs',(self.destination/'studies/Step01/Step01-Guide.md').read_text(encoding='utf-8'))
        self.assertFalse(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True).files)

    def test_refresh_keeps_learner_source_and_notes(self):
        self.deploy(1)
        source=self.destination/'src/Shared.cs';source.write_bytes(b'class Shared { /* learner work */ }')
        notes=self.destination/'studies/Step01/Step01-Guide.md';notes.write_bytes(b'my notes')
        (self.first/'src/Shared.cs').write_bytes(b'class Shared { /* new skeleton */ }')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertEqual(source.read_bytes(),b'class Shared { /* learner work */ }')
        self.assertEqual(notes.read_bytes(),b'my notes')

    def test_refresh_one_step_leaves_other_study_unchanged(self):
        self.deploy(1);self.deploy(2)
        other=self.destination/'studies/Step02'
        before={p:p.read_bytes() for p in other.rglob('*') if p.is_file()}
        (self.first/'src/Shared.cs').write_bytes(b'class Shared { /* new skeleton */ }')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertEqual(before,{p:p.read_bytes() for p in other.rglob('*') if p.is_file()})
        state=json.loads((self.destination/exporter.STATE).read_bytes())
        self.assertEqual(state['steps'],[1,2])
        self.assertIn('Step02/Entry.cs',(self.destination/'studies/Active.props').read_text())

    def test_normal_deploy_does_not_refresh_old_skeleton(self):
        self.deploy(1)
        (self.first/'src/Shared.cs').write_bytes(b'class Shared { /* new skeleton */ }')
        self.deploy(1)
        self.assertEqual((self.destination/'src/Shared.cs').read_bytes(),b'class Shared { }')

    def test_nested_hint_markdown_is_deployed_with_local_links(self):
        folder=self.first.parent/'hints/tasks'
        folder.mkdir(parents=True)
        (folder/'README.md').write_text('[Read hint](Hint01.md)\n',encoding='utf-8')
        (folder/'Hint01.md').write_text('# Secret hint\n\n[Back](README.md)\n',encoding='utf-8')
        self.deploy(1)
        target=self.destination/'studies/Step01/hints/tasks'
        self.assertEqual((target/'Step01-HintIndex.md').read_text(encoding='utf-8'),'[Read hint](Hint01.md)\n')
        self.assertIn('# Secret hint',(target/'Hint01.md').read_text(encoding='utf-8'))

    def add_hint_fixture(self, content):
        folder=self.first.parent/'hints/tasks'
        folder.mkdir(parents=True)
        (folder/'Hint01.cs').write_text(content,encoding='utf-8')
        path=self.first/'Step01.Starter.csproj'
        tree=ET.parse(path)
        item=ET.SubElement(tree.getroot().find('ItemGroup'),'Compile',Include='../hints/tasks/*.cs')
        ET.SubElement(item,'LessonHint').text='true'
        tree.write(path,encoding='utf-8')

    def test_comment_only_hint_is_a_separate_compiled_document(self):
        content='// TODO[Step01-01]-[01]: Question only\n\n#region ヒント本文\n// Secret answer\n#endregion\n'
        self.add_hint_fixture(content)
        self.deploy()
        hint=self.destination/'studies/Step01/hints/tasks/Hint01.cs'
        self.assertEqual(hint.read_text(encoding='utf-8'),content)
        self.assertFalse((self.destination/'src/Hint01.cs').exists())
        study=ET.parse(self.destination/'studies/Step01/Step01.csproj')
        self.assertTrue(any(item.get('Include')=='hints/tasks/*.cs' for item in study.findall('.//Compile')))
        root=ET.parse(self.destination/'KifuwarabePractice.csproj')
        self.assertTrue(any(item.get('Include')=='studies/Step*/hints/tasks/*.cs' for item in root.findall('.//Compile')))

    def test_hint_with_executable_code_is_rejected_before_writes(self):
        self.add_hint_fixture('System.Console.WriteLine("not a comment");\n')
        with self.assertRaises(exporter.ExportError):self.plan()
        self.assertFalse(self.destination.exists())

    def test_unbalanced_hint_region_is_rejected(self):
        self.add_hint_fixture('#region ヒント本文\n// answer\n')
        with self.assertRaises(exporter.ExportError):self.plan()
        self.assertFalse(self.destination.exists())

    def add_spec_fixture(self, content='// TODO[Step01-01]-[01]: Contract (required)\n// Return exactly resign.\n'):
        folder=self.first.parent/'docs'
        folder.mkdir(parents=True,exist_ok=True)
        (folder/'Spec.cs').write_text(content,encoding='utf-8')
        (folder/'README.md').write_text('[Contract](Spec.cs)\n',encoding='utf-8')
        path=self.first/'Step01.Starter.csproj'
        tree=ET.parse(path)
        item=ET.SubElement(tree.getroot().find('ItemGroup'),'Compile',Include='../docs/*.cs')
        ET.SubElement(item,'LessonSpec').text='true'
        tree.write(path,encoding='utf-8')

    def test_required_specs_are_separate_compiled_documents(self):
        self.add_spec_fixture()
        (self.first.parent/'Step01-Guide.md').write_text('[Required](docs/Step01-Specifications.md)\n',encoding='utf-8')
        self.deploy()
        folder=self.destination/'studies/docs/Step01'
        self.assertIn('Return exactly resign.',(folder/'Spec.cs').read_text(encoding='utf-8'))
        self.assertFalse((self.destination/'src/Spec.cs').exists())
        self.assertIn('[Step01](Step01/Step01-Specifications.md)',(folder.parent/'Specification-Index.md').read_text(encoding='utf-8'))
        self.assertIn('../docs/Step01/Step01-Specifications.md',(self.destination/'studies/Step01/Step01-Guide.md').read_text(encoding='utf-8'))
        study=ET.parse(self.destination/'studies/Step01/Step01.csproj')
        self.assertTrue(any(item.get('Include')=='../docs/Step01/*.cs' for item in study.findall('.//Compile')))
        root=ET.parse(self.destination/'KifuwarabePractice.csproj')
        self.assertTrue(any(item.get('Include')=='studies/docs/Step*/*.cs' for item in root.findall('.//Compile')))

    def test_common_reference_material_is_copied_once_and_linked(self):
        self.add_spec_fixture('// TODO[Step01-01]-[01]: Read the communication reference\n')
        references=self.lessons/'docs/References'
        references.mkdir(parents=True)
        (references/'README.md').write_text('[Protocol](Protocol.md)\n',encoding='utf-8')
        (references/'Protocol.md').write_text('# All responses\nMove, resign, win and gameover.\n',encoding='utf-8')
        self.deploy()
        deployed=self.destination/'studies/docs/References/Protocol.md'
        self.assertEqual(deployed.read_bytes(),platform_text((references/'Protocol.md').read_bytes(),deployed))
        project=ET.parse(self.destination/'studies/Step01/Step01.csproj')
        self.assertTrue(any(item.get('Include')=='../docs/References/*.md' and item.get('Link')=='docs/References/%(Filename)%(Extension)' for item in project.findall('.//None')))
        (references/'Protocol.md').write_bytes(b'# Revised complete reference\n')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertEqual(deployed.read_bytes(),platform_text((references/'Protocol.md').read_bytes(),deployed))
        deployed.write_bytes(b'# Learner notes\n')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertEqual(deployed.read_bytes(),b'# Learner notes\n')

    def test_spec_code_and_hidden_regions_are_rejected_before_writes(self):
        for content in ['class Hidden {}\n','#region Contract\n// Required\n#endregion\n']:
            with self.subTest(content=content):
                self.add_spec_fixture(content)
                with self.assertRaises(exporter.ExportError):self.plan()
                self.assertFalse(self.destination.exists())

    def test_refresh_keeps_edited_spec_but_updates_unedited_specs(self):
        self.add_spec_fixture()
        self.deploy()
        spec=self.destination/'studies/docs/Step01/Spec.cs'
        (self.first.parent/'docs/Spec.cs').write_bytes(b'// Revised contract\n')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertEqual(spec.read_bytes(),platform_text(b'// Revised contract\n',spec))
        spec.write_bytes(b'// My notes\n')
        (self.first.parent/'docs/Spec.cs').write_bytes(b'// New contract\n')
        exporter.apply_plan(exporter.make_plan(1,self.destination,lessons=self.lessons,refresh=True))
        self.assertEqual(spec.read_bytes(),b'// My notes\n')

    def test_preview_creates_nothing(self):
        self.plan()
        self.assertFalse(self.destination.parent.exists())

    def solution_plan(self, step=1, name='MyEngine'):
        return exporter.make_solution_plan(step, self.destination, name, lessons=self.lessons)

    def test_solution_preview_and_named_layout(self):
        plan = self.solution_plan()
        self.assertFalse(self.destination.exists())
        exporter.apply_plan(plan)
        self.assertTrue((self.destination/'MyEngine/MyEngine.csproj').is_file())
        self.assertFalse((self.destination/'MyEngine/MyEngine.slnx').exists())
        xml = ET.parse(self.destination/'MyEngine/MyEngine.csproj')
        self.assertEqual(xml.find('.//AssemblyName').text, 'MyEngine')
        self.assertTrue((self.destination/'MyEngine.slnx').is_file())
        self.assertFalse(self.solution_plan().files)

    def test_existing_solution_preserves_registrations_and_user_src(self):
        self.destination.mkdir(parents=True)
        solution = self.destination/'Existing.slnx'
        solution.write_text('<Solution><!--keep--><Configurations><Platform Name="x64" /></Configurations><Project Path="Other/Other.csproj" /><Folder Name="/Notes/"><File Path="notes.md" /></Folder></Solution>', encoding='utf-8')
        (self.destination/'notes.md').write_bytes(b'keep')
        exporter.apply_plan(self.solution_plan())
        source = self.destination/'MyEngine/src/Shared.cs'
        source.write_bytes(b'class Shared { /* my code */ }')
        exporter.apply_plan(self.solution_plan(2))
        text=solution.read_text(encoding='utf-8')
        self.assertIn('<!--keep-->',text)
        self.assertIn('Other/Other.csproj',text)
        self.assertIn('Platform Name="x64"',text)
        self.assertIn('notes.md',text)
        self.assertEqual(source.read_bytes(),b'class Shared { /* my code */ }')
        self.assertEqual((self.destination/'notes.md').read_bytes(),b'keep')
        self.assertFalse(self.solution_plan(1).files)

    def test_step_guides_appear_only_in_projects(self):
        exporter.apply_plan(self.solution_plan())
        solution=self.destination/'MyEngine.slnx'
        tree=ET.parse(solution)
        folder=tree.find('Folder')
        ET.SubElement(folder,'File',Path='MyEngine/studies/Step01/Step01-Guide.md')
        tree.write(solution,encoding='utf-8')
        guide=self.destination/'MyEngine/studies/Step01/Step01-Guide.md'
        before=guide.read_bytes()
        exporter.apply_plan(self.solution_plan())
        paths=[item.get('Path') for item in ET.parse(solution).iter('File')]
        self.assertEqual(paths,['MyEngine/studies/Study-Guide.md'])
        self.assertEqual(guide.read_bytes(),before)
        self.assertFalse(self.solution_plan().files)

    def test_solution_changed_after_preview_stops(self):
        self.destination.mkdir(parents=True)
        p=self.destination/'Existing.slnx';p.write_bytes(b'<Solution />')
        plan=self.solution_plan();p.write_bytes(b'<Solution><!--edited--></Solution>')
        with self.assertRaises(exporter.ExportError):exporter.apply_plan(plan)
        self.assertFalse((self.destination/'MyEngine').exists())

    def test_existing_unmanaged_named_project_is_not_overwritten(self):
        p=self.destination/'MyEngine';p.mkdir(parents=True)
        (p/'MyEngine.csproj').write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError):self.solution_plan()
        self.assertEqual((p/'MyEngine.csproj').read_bytes(),b'keep')
        self.assertFalse((self.destination/'MyEngine.slnx').exists())

    def test_unsafe_project_names_are_rejected(self):
        for name in ['../escape', 'A/B', 'C:\\escape', 'CON', 'NUL.cs', 'foo.', 'a b', '']:
            with self.subTest(name=name), self.assertRaises(exporter.ExportError):self.solution_plan(name=name)

    def test_ambiguous_solutions_and_legacy_format_stop(self):
        self.destination.mkdir(parents=True)
        a=self.destination/'A.slnx';a.write_bytes(b'<Solution/>')
        b=self.destination/'B.slnx';b.write_bytes(b'<Solution/>')
        with self.assertRaises(exporter.ExportError):self.solution_plan()
        a.unlink();b.unlink()
        (self.destination/'Legacy.sln').write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError):self.solution_plan()

    def test_unmanaged_project_is_untouched(self):
        self.destination.mkdir(parents=True)
        p = self.destination / 'mine.csproj'
        p.write_bytes(b'keep')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): self.plan()
        self.assertEqual(self.snapshot(), before)

    def test_empty_destination_can_be_initialized(self):
        self.destination.mkdir(parents=True)
        self.deploy()
        self.assertTrue((self.destination / 'src/Shared.cs').is_file())

    def test_file_destination_is_untouched(self):
        self.destination.parent.mkdir(parents=True)
        self.destination.write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError): self.plan()
        self.assertEqual(self.destination.read_bytes(), b'keep')

    def test_cannot_deploy_inside_lessons(self):
        with self.assertRaises(exporter.ExportError): self.plan(destination=self.lessons / 'new')

    def test_incremental_deployment_preserves_learner_code(self):
        self.deploy(1)
        source = self.destination / 'src/Shared.cs'
        source.write_bytes(b'class Shared { /* my implementation */ }')
        before = source.read_bytes()
        first_entry = (self.destination / 'studies/Step01/Entry.cs').read_bytes()
        self.deploy(2)
        self.assertEqual(source.read_bytes(), before)
        self.assertEqual((self.destination / 'studies/Step01/Entry.cs').read_bytes(), first_entry)
        self.assertTrue((self.destination / 'src/NewPart.cs').exists())
        self.assertTrue((self.destination / 'studies/Step02/Step02.csproj').exists())
        self.assertFalse((self.destination / 'Step02').exists())
        xml = ET.parse(self.destination / 'studies/Step02/Step02.csproj')
        links = [x.get('Include') for x in xml.findall('.//Compile')]
        self.assertIn('../../src/Shared.cs', links)
        self.assertIn('../../src/Program.cs', links)
        self.assertIn('Entry.cs', links)

    def test_study_uses_only_required_sources(self):
        self.deploy(1); self.deploy(2)
        xml = ET.parse(self.destination / 'studies/Step01/Step01.csproj')
        self.assertNotIn('../../src/NewPart.cs', [x.get('Include') for x in xml.findall('.//Compile')])

    def test_repeat_is_noop_and_review_does_not_downgrade(self):
        self.deploy(1); self.deploy(2)
        (self.destination / 'src/Shared.cs').write_bytes(b'class Shared { /* done */ }')
        before = self.snapshot()
        plan = self.plan(1)
        self.assertFalse(plan.files)
        self.assertEqual(plan.active_step, 2)
        exporter.apply_plan(plan)
        self.assertEqual(before, self.snapshot())

    def test_conflicting_unregistered_file_blocks_all_writes(self):
        self.deploy()
        p = self.destination / 'src/NewPart.cs'
        p.write_bytes(b'mine')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): self.plan(2)
        self.assertEqual(before, self.snapshot())

    def test_modified_managed_file_is_not_replaced(self):
        self.deploy()
        (self.destination / 'KifuwarabePractice.slnx').write_bytes(b'manual changes')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): self.plan(2)
        self.assertEqual(before, self.snapshot())

    def test_missing_learner_file_is_not_reset_to_template(self):
        self.deploy()
        (self.destination / 'src/Shared.cs').unlink()
        with self.assertRaises(exporter.ExportError): self.plan(2)
        self.assertFalse((self.destination / 'src/Shared.cs').exists())

    def test_edit_after_preview_is_preserved(self):
        self.deploy()
        plan = self.plan(2)
        (self.destination / 'src/Shared.cs').write_bytes(b'edited after preview')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): exporter.apply_plan(plan)
        self.assertEqual(before, self.snapshot())

    def test_new_file_after_preview_is_not_overwritten(self):
        self.deploy()
        plan = self.plan(2)
        (self.destination / 'src/NewPart.cs').write_bytes(b'new concurrent file')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): exporter.apply_plan(plan)
        self.assertEqual(before, self.snapshot())

    def test_file_created_during_writing_is_not_replaced(self):
        plan = self.plan()
        original = Path.open
        injected = []
        def racing_open(path, mode='r', *args, **kwargs):
            if mode == 'xb' and path.suffix == '.cs' and not injected:
                with original(path, 'wb') as stream:
                    stream.write(b'concurrent source')
                injected.append(path)
            return original(path, mode, *args, **kwargs)
        with patch.object(Path, 'open', racing_open):
            with self.assertRaises(FileExistsError): exporter.apply_plan(plan)
        self.assertEqual(injected[0].read_bytes(), b'concurrent source')
        self.assertFalse((self.destination / exporter.LOCK).exists())

    def test_destination_created_after_preview_is_untouched(self):
        plan = self.plan()
        self.destination.mkdir(parents=True)
        p = self.destination / 'mine'
        p.write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError): exporter.apply_plan(plan)
        self.assertEqual(list(self.destination.iterdir()), [p])

    def test_empty_destination_changed_after_preview_is_untouched(self):
        self.destination.mkdir(parents=True)
        plan = self.plan()
        p = self.destination / 'mine'
        p.write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError): exporter.apply_plan(plan)
        self.assertEqual(list(self.destination.iterdir()), [p])

    def test_previous_migration_can_import_matching_implementation(self):
        old = self.base / 'previous'
        (old / 'src').mkdir(parents=True)
        (old / 'src/Shared.cs').write_bytes(b'class Shared { /* completed */ }')
        (old / 'src/Program.cs').write_bytes(b'old custom entry')
        plan = self.plan(1, previous=[old])
        exporter.apply_plan(plan)
        self.assertEqual((self.destination / 'src/Shared.cs').read_bytes(), (old / 'src/Shared.cs').read_bytes())
        self.assertNotEqual((self.destination / 'src/Program.cs').read_bytes(), (old / 'src/Program.cs').read_bytes())
        self.assertEqual((old / 'src/Program.cs').read_bytes(), b'old custom entry')

    def test_conflicting_previous_sources_are_rejected(self):
        previous = []
        for n in range(2):
            p = self.base / f'previous-{n}'
            (p / 'src').mkdir(parents=True)
            (p / 'src/Shared.cs').write_bytes(str(n).encode())
            previous.append(p)
        with self.assertRaises(exporter.ExportError): self.plan(previous=previous)
        self.assertFalse(self.destination.exists())

    def test_previous_cannot_replace_existing_implementation(self):
        self.deploy()
        p = self.base / 'previous'
        (p / 'src').mkdir(parents=True)
        (p / 'src/Shared.cs').write_bytes(b'different old implementation')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): self.plan(2, previous=[p])
        self.assertEqual(before, self.snapshot())

    def test_missing_prerequisite_is_detected_before_writes(self):
        (self.first / 'src/Shared.cs').unlink()
        with self.assertRaises(exporter.ExportError): self.plan(2)
        self.assertFalse(self.destination.parent.exists())

    def test_model_is_shared_and_linked(self):
        folder = self.second / 'ExampleData'
        folder.mkdir(); (folder / 'sample-policy.json').write_bytes(b'{}')
        self.deploy(2)
        self.assertEqual((self.destination / 'ExampleData/sample-policy.json').read_bytes(), b'{}')
        xml = ET.parse(self.destination / 'studies/Step02/Step02.csproj')
        self.assertEqual(xml.find('.//None').get('Include'), '../../ExampleData/sample-policy.json')

    def test_source_escape_is_rejected(self):
        (self.base / 'outside.cs').write_bytes(b'no')
        p = self.second / 'Step02.Starter.csproj'; xml = ET.parse(p)
        ET.SubElement(xml.getroot().find('ItemGroup'), 'Compile', Include='../../../outside.cs'); xml.write(p)
        with self.assertRaises(exporter.ExportError): self.plan(2)

    def test_external_dependency_is_not_dropped(self):
        p = self.second / 'Step02.Starter.csproj'; xml = ET.parse(p)
        ET.SubElement(xml.getroot(), 'Import', Project='unknown.props'); xml.write(p)
        with self.assertRaises(exporter.ExportError): self.plan(2)

    def test_deployment_lock_is_respected(self):
        self.deploy()
        (self.destination / exporter.LOCK).write_bytes(b'another process')
        before = self.snapshot()
        with self.assertRaises(exporter.ExportError): self.plan(2)
        self.assertEqual(before, self.snapshot())

    def test_corrupt_manifest_is_rejected(self):
        self.deploy()
        (self.destination / exporter.STATE).write_bytes(b'{bad')
        with self.assertRaises(exporter.ExportError): self.plan(2)

    def test_missing_drive_is_rejected_without_probing_drives(self):
        with patch.object(exporter, 'check_plain_path'), patch.object(exporter, 'exists', return_value=False), patch.object(Path, 'exists', return_value=False):
            with self.assertRaises(exporter.ExportError): exporter.destination_path(self.destination)

    def test_own_source_is_not_modified(self):
        before = {p: p.read_bytes() for p in self.lessons.rglob('*') if p.is_file()}
        self.deploy(1); self.deploy(2)
        self.assertEqual(before, {p: p.read_bytes() for p in self.lessons.rglob('*') if p.is_file()})


if __name__ == '__main__':
    unittest.main()
