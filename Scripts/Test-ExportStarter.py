"""Safety and incremental wiring checks for shared-src study deployment."""
from pathlib import Path
import json
import sys
import tempfile
import unittest
from unittest.mock import patch
import xml.etree.ElementTree as ET

import study_deployment as exporter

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

    def test_preview_creates_nothing(self):
        self.plan()
        self.assertFalse(self.destination.parent.exists())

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
