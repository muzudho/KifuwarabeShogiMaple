"""Check config-relative path resolution and avoid checking stale binaries."""
from contextlib import redirect_stdout
import io,json,subprocess,tempfile,unittest
from pathlib import Path
from unittest.mock import patch
from lesson_check_workspace import build_workspace_target
from lesson_configuration import ExportError

ROOT=Path(__file__).resolve().parents[1]


class CheckWorkspaceTests(unittest.TestCase):
    def setUp(self):
        (ROOT/'artifacts').mkdir(exist_ok=True)
        self.temporary=tempfile.TemporaryDirectory(prefix='check-workspace-',dir=ROOT/'artifacts')
        self.base=Path(self.temporary.name).resolve()
        self.config=self.base/'settings/workspace.json'
        self.config.parent.mkdir()
        self.config.write_text(json.dumps({'version':1,'solution_directory':'../solution','project_name':'MyEngine'}),encoding='utf-8')
        self.project=self.base/'solution/MyEngine/studies/Step01/Step01.csproj'
        self.project.parent.mkdir(parents=True)
        self.project.write_text('<Project />',encoding='utf-8')
        self.target=self.base/'custom output/実行ファイル.dll'
        self.target.parent.mkdir()
        self.target.write_bytes(b'already-built')

    def tearDown(self):
        self.temporary.cleanup()

    def test_config_locates_study_and_msbuild_supplies_the_output_path(self):
        responses=[subprocess.CompletedProcess([],0),subprocess.CompletedProcess([],0,str(self.target)+'\n','')]
        with patch('lesson_check_workspace.subprocess.run',side_effect=responses) as run, redirect_stdout(io.StringIO()):
            self.assertEqual(build_workspace_target(self.config,1,'Debug',{}),self.target)
        self.assertEqual(run.call_args_list[0].args[0][2],str(self.project))
        self.assertIn('Debug',run.call_args_list[0].args[0])
        self.assertIn('-getProperty:TargetPath',run.call_args_list[1].args[0])
        self.assertEqual(run.call_args_list[0].kwargs['cwd'],self.project.parent)

    def test_failed_build_stops_before_querying_or_running_an_old_binary(self):
        with patch('lesson_check_workspace.subprocess.run',return_value=subprocess.CompletedProcess([],1)) as run, redirect_stdout(io.StringIO()):
            with self.assertRaisesRegex(ExportError,'古いDLLも判定しません'):
                build_workspace_target(self.config,1,'Release',{})
        self.assertEqual(run.call_count,1)
        self.assertEqual(self.target.read_bytes(),b'already-built')

    def test_missing_step_does_not_start_a_build(self):
        with patch('lesson_check_workspace.subprocess.run') as run:
            with self.assertRaisesRegex(ExportError,'Step02'):
                build_workspace_target(self.config,2,'Release',{})
        run.assert_not_called()

    def test_successful_build_with_missing_output_does_not_pass(self):
        responses=[subprocess.CompletedProcess([],0),subprocess.CompletedProcess([],0,str(self.base/'missing.dll'),'')]
        with patch('lesson_check_workspace.subprocess.run',side_effect=responses), redirect_stdout(io.StringIO()):
            with self.assertRaisesRegex(ExportError,'実行ファイルがありません'):
                build_workspace_target(self.config,1,'Release',{})


if __name__=='__main__':
    unittest.main()
