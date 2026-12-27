"""Check a learner's built executable, using the same checks as the reference."""
import argparse
import os
from pathlib import Path
import subprocess
import sys

from growth_stage_checks import check_stage


def main():
    parser = argparse.ArgumentParser(description='自分で作った実行ファイルを段階別に動作確認します。先にビルドしてください。')
    parser.add_argument('--step', type=int, choices=range(1, 13), required=True, help='課題の段階番号（1〜12）')
    parser.add_argument('--target', type=Path, required=True, help='自分のビルド済み .exe または .dll のパス')
    options = parser.parse_args()
    target = options.target.resolve()
    if not target.is_file() or target.suffix.lower() not in ('.dll', '.exe'):
        parser.error('--target に存在する .exe または .dll を指定してください。')
    command = ['dotnet', str(target)] if target.suffix.lower() == '.dll' else [str(target)]
    environment = os.environ.copy()
    environment['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
    print(f'Step{options.step:02d} 確認対象: {target}', flush=True)

    def run(*args, input=None, ok=True):
        result = subprocess.run([*command, *args], cwd=target.parent,
                                input=None if input is None else input.encode('utf-8'),
                                capture_output=True,
                                timeout=15, env=environment)
        def decode(data):
            try:
                return data.decode('utf-8').replace('\r\n', '\n')
            except UnicodeDecodeError:
                # Windows may write an unhandled .NET exception using its local code page.
                return data.decode('cp932', errors='replace').replace('\r\n', '\n')
        stdout, stderr = decode(result.stdout), decode(result.stderr)
        if (result.returncode == 0) != ok:
            raise AssertionError(f'終了コードが期待と違います（実際: {result.returncode}）。\n{stderr}\n{stdout}')
        if ok and stderr:
            raise AssertionError('予期しない標準エラー出力があります。\n' + stderr)
        return stdout

    try:
        if options.step == 12:
            result = subprocess.run([sys.executable, '-X', 'utf8', str(Path(__file__).with_name('Test-Usi.py')),
                                     '--any-name', *command], capture_output=True, text=True,
                                    encoding='utf-8', timeout=120, env=environment)
            if result.returncode:
                raise AssertionError(result.stdout + result.stderr)
        else:
            check_stage(options.step, run)
    except (AssertionError, OSError, subprocess.TimeoutExpired, UnicodeError, ValueError) as error:
        print(f'FAIL Step{options.step:02d}: {error}', file=sys.stderr)
        return 1
    print(f'PASS Step{options.step:02d}: 用意した確認例をすべて通過しました。')
    print('未確認の局面や条件を含め、すべての正しさを保証する判定ではありません。')
    return 0


if __name__ == '__main__':
    sys.exit(main())
