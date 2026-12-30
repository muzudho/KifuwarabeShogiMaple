"""Check a learner's built executable, using the same checks as the reference."""
import argparse
import os
from pathlib import Path
import subprocess
import sys

from growth_stage_checks import check_stage
from lesson_check_workspace import build_workspace_target
from lesson_configuration import ExportError
from lesson_progress import Progress


def main():
    parser = argparse.ArgumentParser(description='設定ファイルを使ってビルドと段階別の動作確認を行います。')
    parser.add_argument('--step', type=int, choices=range(1, 13), required=True, help='課題の段階番号（1〜12）')
    parser.add_argument('--exercise', type=int, help=argparse.SUPPRESS)
    location = parser.add_mutually_exclusive_group(required=True)
    location.add_argument('--config', type=Path, help='デプロイと同じ作業先のJSON設定。対象Stepをビルドしてから判定します。')
    location.add_argument('--target', type=Path, help='従来方式：ビルド済み .exe または .dll を直接指定（自動ビルドなし）')
    parser.add_argument('--configuration', choices=['Debug', 'Release'], default='Release', help='--configでのビルド構成。既定はRelease。')
    options = parser.parse_args()
    if options.exercise is not None:
        parser.error('SFENパーサーの自作はAdvanced/SfenParserへ移動しました。初回の判定は--exerciseを外して実行してください。')
    label = f'Step{options.step:02d}'
    progress = Progress()
    progress.message(f'{label}の確認を開始')
    environment = os.environ.copy()
    environment['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
    environment['DOTNET_CLI_USE_MSBUILD_SERVER'] = '0'
    environment['MSBUILDUSESERVER'] = '0'
    try:
        target = (build_workspace_target(options.config, options.step, options.configuration, environment, progress=progress)
                  if options.config else options.target.resolve())
    except (ExportError, OSError, subprocess.TimeoutExpired) as error:
        print(f'判定中止 Step{options.step:02d}: {error}', file=sys.stderr)
        return 1
    if not target.is_file() or target.suffix.lower() not in ('.dll', '.exe'):
        parser.error('--target に存在する .exe または .dll を指定してください。')
    command = ['dotnet', str(target)] if target.suffix.lower() == '.dll' else [str(target)]
    print(f'Step{options.step:02d} 確認対象: {target}', flush=True)
    case_number = 0

    def run(*args, input=None, ok=True):
        nonlocal case_number
        case_number += 1
        detail = str(args[0]) if args else ('USI通信' if input is not None else '既定の入力')
        if len(detail) > 60:
            detail = detail[:57] + '…'
        expected = '通常の入力' if ok else '不正入力の拒否'
        with progress.phase(f'動作確認 {case_number:02d}：{expected} / {detail}'):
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
            with progress.phase('USI通信の動作確認'):
                result = subprocess.run([sys.executable, '-X', 'utf8', str(Path(__file__).with_name('Test-Usi.py')),
                                     '--any-name', *command], capture_output=True, text=True,
                                    encoding='utf-8', timeout=120, env=environment)
                if result.returncode:
                    raise AssertionError(result.stdout + result.stderr)
        else:
            check_stage(options.step, run)
    except (AssertionError, OSError, subprocess.TimeoutExpired, UnicodeError, ValueError) as error:
        print(f'FAIL {label}: {error}', file=sys.stderr)
        return 1
    print(f'PASS {label}: 用意した確認例をすべて通過しました。')
    progress.message('すべての確認が終了しました')
    print('未確認の局面や条件を含め、すべての正しさを保証する判定ではありません。')
    return 0


if __name__ == '__main__':
    sys.exit(main())
