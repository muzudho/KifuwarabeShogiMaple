"""Check the optional parser implementation separately from the first-pass lessons."""
import argparse
import os
from pathlib import Path
import subprocess
import sys
from growth_stage_checks import check_sfen_exercise

parser=argparse.ArgumentParser(description='任意の発展課題：SFENパーサーを１問ずつ判定します。')
parser.add_argument('--exercise',type=int,choices=range(1,6),required=True)
parser.add_argument('--target',type=Path,required=True)
args=parser.parse_args()
target=args.target.resolve()
if not target.is_file() or target.suffix.lower() not in ['.dll','.exe']:
    parser.error('--targetにはビルド済みのexeまたはdllを指定してください。')
command=['dotnet',str(target)] if target.suffix.lower()=='.dll' else [str(target)]
env=os.environ.copy();env['DOTNET_CLI_TELEMETRY_OPTOUT']='1'
def run(*arguments,ok=True):
    result=subprocess.run([*command,*arguments],cwd=target.parent,capture_output=True,timeout=15,env=env)
    if (result.returncode==0)!=ok:
        raise AssertionError('終了コードが期待と違います。\n'+result.stderr.decode('utf-8',errors='replace'))
    if ok and result.stderr:raise AssertionError('予期しない標準エラー出力があります。')
    return result.stdout.decode('utf-8').replace('\r\n','\n')
try:check_sfen_exercise(args.exercise,run)
except (AssertionError,OSError,subprocess.TimeoutExpired,ValueError) as error:
    print(f'FAIL Parser-{args.exercise:02d}: {error}',file=sys.stderr)
    sys.exit(1)
print(f'PASS Parser-{args.exercise:02d}: 用意した確認例をすべて通過しました。')
