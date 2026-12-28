"""Config parsing and real CLI preview/apply checks."""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

from lesson_workspace import load_workspace
from study_deployment import ExportError

ROOT = Path(__file__).resolve().parents[1]


class WorkspaceTests(unittest.TestCase):
    def setUp(self):
        (ROOT/'artifacts').mkdir(exist_ok=True)
        self.temp = tempfile.TemporaryDirectory(prefix='config-test-', dir=ROOT/'artifacts')
        self.base = Path(self.temp.name).resolve()
        self.config = self.base/'settings/workspace.json'
        self.config.parent.mkdir()
        self.data = {'version': 1, 'solution_directory': '../solution', 'project_name': 'MyEngine'}
        self.write()

    def tearDown(self):
        self.temp.cleanup()

    def write(self):
        self.config.write_text(json.dumps(self.data), encoding='utf-8')

    def cli(self, *args, success=True):
        process = subprocess.run([sys.executable, str(ROOT/'Scripts/Deploy-Starter.py'),
                                  '--config', str(self.config), '--step', '1', *args],
                                 cwd=self.base, capture_output=True)
        self.assertEqual(process.returncode == 0, success, process.stderr.decode('utf-8', errors='replace'))
        return process

    def test_relative_paths_use_config_location(self):
        self.data['previous'] = ['../old']; self.write()
        settings = load_workspace(self.config)
        self.assertEqual(settings['solution_directory'].resolve(), self.base/'solution')
        self.assertEqual(settings['previous'][0].resolve(), self.base/'old')

    def test_absolute_paths_unchanged(self):
        self.data['solution_directory'] = str(self.base/'absolute'); self.write()
        self.assertEqual(load_workspace(self.config)['solution_directory'], self.base/'absolute')

    def test_utf8_bom_accepted(self):
        self.config.write_text(json.dumps(self.data), encoding='utf-8-sig')
        self.assertEqual(load_workspace(self.config)['project_name'], 'MyEngine')

    def test_invalid_settings_fail_without_creating_destination(self):
        for key, value in [('version', True), ('version', 2), ('project_name', '../bad'),
                           ('solution_directory', ''), ('previous', 'not-an-array'),
                           ('previous', [3]), ('apply', True), ('step', 2)]:
            with self.subTest(key=key, value=value):
                data=dict(self.data);data[key]=value
                self.config.write_text(json.dumps(data), encoding='utf-8')
                with self.assertRaises(ExportError):load_workspace(self.config)
                self.assertFalse((self.base/'solution').exists())

    def test_missing_malformed_or_duplicate_fields_fail(self):
        for text in ['[]', '{bad', '{"version":1,"version":1}', '{"version":1}']:
            with self.subTest(text=text):
                self.config.write_text(text, encoding='utf-8')
                with self.assertRaises(ExportError):load_workspace(self.config)
        self.config.unlink()
        with self.assertRaises(ExportError):load_workspace(self.config)

    def test_preview_then_apply_then_repeat(self):
        self.cli()
        destination=self.base/'solution'
        self.assertFalse(destination.exists())
        self.cli('--apply')
        self.assertTrue((destination/'MyEngine/MyEngine.csproj').is_file())
        before={p:p.read_bytes() for p in destination.rglob('*') if p.is_file()}
        self.cli('--apply')
        self.assertEqual(before,{p:p.read_bytes() for p in destination.rglob('*') if p.is_file()})

    def test_cli_overrides_config_location_and_name(self):
        destination=self.base/'override'
        self.cli('--solution-directory',str(destination),'--project-name','Override','--apply')
        self.assertTrue((destination/'Override/Override.csproj').is_file())
        self.assertFalse((self.base/'solution').exists())

    def test_config_does_not_mix_with_legacy_destination(self):
        self.cli('--destination',str(self.base/'legacy'),success=False)
        self.assertFalse((self.base/'legacy').exists())


if __name__ == '__main__':
    unittest.main()
