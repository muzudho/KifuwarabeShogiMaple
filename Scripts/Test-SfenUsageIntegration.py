"""The first-pass lesson needs only the caller; its parser is supplied complete."""
from pathlib import Path
import os
import subprocess
import sys
import tempfile

ROOT=Path(__file__).resolve().parents[1]
STARTER=ROOT/'Lessons000_Basic/KifuwarabeShogiMaple.Step04_SfenBoard/starter/src'
ARTIFACTS=ROOT/'artifacts';ARTIFACTS.mkdir(exist_ok=True)
env=os.environ.copy();env['DOTNET_CLI_TELEMETRY_OPTOUT']='1'
env['DOTNET_CLI_USE_MSBUILD_SERVER']='0';env['MSBUILDUSESERVER']='0'
with tempfile.TemporaryDirectory(prefix='sfen-usage-',dir=ARTIFACTS) as directory:
    work=Path(directory).resolve();assert work.is_relative_to(ARTIFACTS.resolve())
    parser=(STARTER/'Engine/Foundation/Step04_SfenBoard/SfenBoard.cs').read_text(encoding='utf-8')
    assert '// TODO[' not in parser and 'NotImplementedException' not in parser
    (work/'SfenBoard.cs').write_text(parser,encoding='utf-8')
    caller=(STARTER/'Development/Examples/SfenBoardExample.cs').read_text(encoding='utf-8')
    assert caller.count('// TODO[')==1
    caller=caller.replace('throw new System.NotImplementedException("Step04: Show を実装してください。");',
                          'Board board = SfenBoard.Read(placement);\n        BoardText.Print(board);')
    (work/'SfenBoardExample.cs').write_text(caller,encoding='utf-8')
    (work/'Program.cs').write_bytes((STARTER/'Program.cs').read_bytes())
    for name,relative in [('Board.cs','Engine/Foundation/Step02_EmptyBoard/Board.cs'),('BoardText.cs','Development/Examples/BoardText.cs')]:
        (work/name).write_bytes((ROOT/'KifuwarabeShogiMaple.Reference/src'/relative).read_bytes())
    project=work/'Test.csproj'
    project.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings></PropertyGroup></Project>',encoding='utf-8')
    subprocess.run(['dotnet','build',str(project),'-c','Release','--nologo','-m:1','-p:UseSharedCompilation=false','-nodeReuse:false'],env=env,check=True,timeout=90)
    subprocess.run([sys.executable,'-X','utf8',str(ROOT/'Scripts/Check-Exercise.py'),'--step','4','--target',str(work/'bin/Release/net8.0/Test.dll')],env=env,check=True,timeout=60)
print('PASS: first-pass Step04 passes by implementing only the two caller statements; parser has no tasks.')
