"""Safety checks for starter export. All mutations stay in a private test directory."""
import importlib.util
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location('export_starter', Path(__file__).with_name('Export-Starter.py'))
exporter = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = exporter
spec.loader.exec_module(exporter)


class ExportTests(unittest.TestCase):
    def setUp(self):
        artifacts = ROOT / 'artifacts'
        artifacts.mkdir(exist_ok=True)
        self.temporary = tempfile.TemporaryDirectory(prefix='export-test-', dir=artifacts)
        self.base = Path(self.temporary.name).resolve()
        self.assertTrue(self.base.is_relative_to(artifacts.resolve()))
        self.lessons = self.base / 'Lessons000_Basic'
        self.first = self.lessons / 'KifuwarabeShogiMaple.Step01_First/starter'
        self.second = self.lessons / 'KifuwarabeShogiMaple.Step02_Second/starter'
        for folder in [self.first, self.second]:
            (folder / 'src').mkdir(parents=True)
            (folder / 'src/Program.cs').write_text('System.Console.WriteLine("entry");', encoding='utf-8')
        (self.first / 'src/Shared.cs').write_text('class Shared { }', encoding='utf-8')
        (self.second / 'src/NewPart.cs').write_text('class NewPart { }', encoding='utf-8')
        for number, folder in [(1, self.first), (2, self.second)]:
            inherited = '<Compile Include="../../KifuwarabeShogiMaple.Step01_First/starter/src/Shared.cs" />' if number == 2 else ''
            (folder / f'Step{number:02d}.Starter.csproj').write_text(
                '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
                '<TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings>'
                '</PropertyGroup><ItemGroup><Compile Include="src/**/*.cs" />' + inherited + '</ItemGroup></Project>', encoding='utf-8')

    def tearDown(self):
        self.temporary.cleanup()

    def plan(self, step=2, destination=None, previous=()):
        return exporter.make_plan(step, destination or self.base / 'work/new-step', previous, self.lessons)

    def test_preview_creates_no_parent_or_destination(self):
        plan = self.plan()
        self.assertFalse(plan.destination.parent.exists())
        self.assertIn(Path('src/Shared.cs'), plan.files)

    def test_existing_directory_is_untouched(self):
        target = self.base / 'existing'
        target.mkdir()
        sentinel = target / 'Program.cs'
        sentinel.write_bytes(b'my completed program')
        with self.assertRaises(exporter.ExportError):
            self.plan(destination=target)
        self.assertEqual(sentinel.read_bytes(), b'my completed program')
        self.assertEqual(list(target.iterdir()), [sentinel])

    def test_existing_empty_directory_is_rejected(self):
        target = self.base / 'empty'
        target.mkdir()
        with self.assertRaises(exporter.ExportError):
            self.plan(destination=target)
        self.assertEqual(list(target.iterdir()), [])

    def test_existing_file_is_untouched(self):
        target = self.base / 'file'
        target.write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError):
            self.plan(destination=target)
        self.assertEqual(target.read_bytes(), b'keep')

    def test_cannot_export_inside_lessons(self):
        target = self.lessons / 'accidental-new-project'
        with self.assertRaises(exporter.ExportError):
            self.plan(destination=target)
        self.assertFalse(target.exists())

    def test_missing_prerequisite_does_not_create_destination(self):
        (self.first / 'src/Shared.cs').unlink()
        with self.assertRaises(exporter.ExportError):
            self.plan()
        self.assertFalse((self.base / 'work').exists())

    def test_copy_is_standalone_and_source_is_unchanged(self):
        source = self.first / 'src/Shared.cs'
        before = source.read_bytes()
        (self.second / 'bin').mkdir()
        (self.second / 'bin/not-for-export.dll').write_bytes(b'output')
        plan = self.plan()
        exporter.apply_plan(plan)
        self.assertEqual((plan.destination / 'src/Shared.cs').read_bytes(), before)
        self.assertEqual(source.read_bytes(), before)
        xml = ET.parse(plan.destination / plan.project_name)
        self.assertEqual([item.get('Include') for item in xml.findall('.//Compile')], ['src/**/*.cs'])
        self.assertFalse((plan.destination / 'bin').exists())
        self.assertTrue((plan.destination / 'README.md').exists())

    def test_previous_implementation_is_preserved(self):
        previous = self.base / 'previous'
        (previous / 'src').mkdir(parents=True)
        own = b'class Shared { /* learner implementation */ }'
        (previous / 'src/Shared.cs').write_bytes(own)
        (previous / 'src/Program.cs').write_bytes(b'old entry must not be reused')
        plan = self.plan(previous=[previous])
        self.assertEqual(plan.reused, 1)
        exporter.apply_plan(plan)
        self.assertEqual((plan.destination / 'src/Shared.cs').read_bytes(), own)
        self.assertEqual((previous / 'src/Shared.cs').read_bytes(), own)
        self.assertEqual((plan.destination / 'src/Program.cs').read_bytes(), (self.second / 'src/Program.cs').read_bytes())

    def test_conflicting_previous_implementations_stop_before_copy(self):
        previous = []
        for i in range(2):
            path = self.base / f'previous-{i}'
            (path / 'src').mkdir(parents=True)
            (path / 'src/Shared.cs').write_text(str(i), encoding='utf-8')
            previous.append(path)
        with self.assertRaises(exporter.ExportError):
            self.plan(previous=previous)
        self.assertFalse((self.base / 'work').exists())

    def test_missing_previous_project_is_rejected(self):
        with self.assertRaises(exporter.ExportError):
            self.plan(previous=[self.base / 'missing'])
        self.assertFalse((self.base / 'work').exists())

    def test_destination_created_after_preview_is_untouched(self):
        plan = self.plan()
        plan.destination.mkdir(parents=True)
        sentinel = plan.destination / 'keep'
        sentinel.write_bytes(b'keep')
        with self.assertRaises(exporter.ExportError):
            exporter.apply_plan(plan)
        self.assertEqual(sentinel.read_bytes(), b'keep')
        self.assertEqual(list(plan.destination.iterdir()), [sentinel])

    def test_exclusive_writes_never_replace_a_racing_file(self):
        plan = self.plan()
        original = Path.open
        injected = []

        def racing_open(path, mode='r', *args, **kwargs):
            if mode == 'xb' and not injected:
                with original(path, 'wb') as file:
                    file.write(b'concurrent file')
                injected.append(path)
            return original(path, mode, *args, **kwargs)

        with patch.object(Path, 'open', racing_open):
            with self.assertRaises(FileExistsError):
                exporter.apply_plan(plan)
        self.assertEqual(injected[0].read_bytes(), b'concurrent file')

    def test_model_is_copied(self):
        (self.second / 'ExampleData').mkdir()
        (self.second / 'ExampleData/sample-policy.json').write_bytes(b'{"Version":1}')
        plan = self.plan()
        exporter.apply_plan(plan)
        self.assertEqual((plan.destination / 'ExampleData/sample-policy.json').read_bytes(), b'{"Version":1}')

    def test_source_outside_lessons_is_rejected(self):
        outside = self.base / 'outside.cs'
        outside.write_bytes(b'not a lesson source')
        project = self.second / 'Step02.Starter.csproj'
        xml = ET.parse(project)
        ET.SubElement(xml.getroot().find('ItemGroup'), 'Compile', Include='../../../outside.cs')
        xml.write(project)
        with self.assertRaises(exporter.ExportError):
            self.plan()
        self.assertFalse((self.base / 'work').exists())

    def test_external_dependency_is_not_silently_dropped(self):
        project = self.second / 'Step02.Starter.csproj'
        xml = ET.parse(project)
        ET.SubElement(xml.getroot(), 'Import', Project='unknown.props')
        xml.write(project)
        with self.assertRaises(exporter.ExportError):
            self.plan()
        self.assertFalse((self.base / 'work').exists())

    def test_missing_drive_is_rejected(self):
        # Simulate an absent root without probing any real (possibly network) drive.
        with patch.object(exporter, 'check_plain_path'), patch.object(exporter, 'exists', return_value=False), patch.object(Path, 'exists', return_value=False):
            with self.assertRaises(exporter.ExportError):
                exporter.destination_path(self.base / 'missing-parent/new-copy')

    def test_symlink_destination_is_rejected(self):
        actual = self.base / 'actual'
        actual.mkdir()
        link = self.base / 'link'
        try:
            link.symlink_to(actual, target_is_directory=True)
        except OSError:
            self.skipTest('Creating symlinks is unavailable to this Windows account.')
        try:
            with self.assertRaises(exporter.ExportError):
                self.plan(destination=link / 'new')
            self.assertFalse((actual / 'new').exists())
        finally:
            link.unlink()


if __name__ == '__main__':
    unittest.main()
