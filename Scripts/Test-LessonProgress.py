"""Progress remains visible during a silent child and stops on errors."""
import io
import subprocess
import sys
import threading
import unittest
from lesson_progress import Progress


class ProgressTests(unittest.TestCase):
    def test_silent_child_keeps_reporting_and_stdout_is_preserved(self):
        output=io.StringIO();progress=Progress(interval=.02,stream=output)
        with progress.phase('動作確認'):
            result=subprocess.run([sys.executable,'-c','import time; time.sleep(.15); print("engine reply")'],capture_output=True,text=True,check=True)
        self.assertEqual(result.stdout.strip(),'engine reply')
        self.assertIn('動作確認中（この処理 ',output.getvalue())
        self.assertIn('動作確認：完了',output.getvalue())
        self.assertRegex(output.getvalue(),r'\[経過 \d+\.\d秒\]')
        finished=output.getvalue();threading.Event().wait(.05)
        self.assertEqual(output.getvalue(),finished)

    def test_failure_does_not_report_success_or_leave_a_heartbeat(self):
        output=io.StringIO();progress=Progress(interval=.02,stream=output)
        with self.assertRaisesRegex(RuntimeError,'failed'):
            with progress.phase('ビルド'):raise RuntimeError('failed')
        self.assertIn('ビルド：中断・失敗',output.getvalue())
        self.assertNotIn('：完了',output.getvalue())
        finished=output.getvalue();threading.Event().wait(.05)
        self.assertEqual(output.getvalue(),finished)


if __name__=='__main__':unittest.main()
