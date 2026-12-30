"""Compile the optional advanced parser lesson; later methods stay unavailable."""
from pathlib import Path
import os
import subprocess
import sys
import tempfile

ROOT=Path(__file__).resolve().parents[1]
STARTER=ROOT/'Advanced/SfenParser/src'
ARTIFACTS=ROOT/'artifacts'
ARTIFACTS.mkdir(exist_ok=True)
env=os.environ.copy()
env['DOTNET_CLI_TELEMETRY_OPTOUT']='1'
env['DOTNET_CLI_USE_MSBUILD_SERVER']='0'
env['MSBUILDUSESERVER']='0'
implementations=[
    ('ReadEmptyCount', '''if (digit < '1' || digit > '9') throw new FormatException();
        return digit - '0';'''),
    ('ReadRank', '''int file = 0;
        foreach (string token in ReadTokens(row))
        {
            if (token.Length == 1 && token[0] >= '1' && token[0] <= '9')
                file += ReadEmptyCount(token[0]);
            else
            {
                if (file >= 9) throw new FormatException();
                board[file, rank] = ReadPieceToken(token);
                file++;
            }
            if (file > 9) throw new FormatException();
        }
        if (file != 9) throw new FormatException();'''),
    ('Read', '''for (int rank = 0; rank < rows.Length; rank++)
            ReadRank(board, rank, rows[rank]);
        return board;'''),
    ('ReadUnpromotedPiece', '''if (!"PLNSGBRKplnsgbrk".Contains(piece)) throw new FormatException();
        return piece.ToString();'''),
    ('ReadPromotedPiece', '''if (!"PLNSBRplnsbr".Contains(piece)) throw new FormatException();
        return "+" + piece;''')]
with tempfile.TemporaryDirectory(prefix='sfen-stages-',dir=ARTIFACTS) as directory:
    work=Path(directory).resolve()
    assert work.is_relative_to(ARTIFACTS.resolve())
    code=(STARTER/'Engine/Foundation/Step04_SfenBoard/SfenBoard.cs').read_text(encoding='utf-8')
    for stage,(member,body) in enumerate(implementations,1):
        stub=f'throw new System.NotImplementedException("Step04: {member} を実装してください。");'
        assert code.count(stub)==1
        guard=f'if (int.Parse(Environment.GetEnvironmentVariable("SFEN_TEST_STAGE")!) < {stage}) throw new NotImplementedException("Later exercise is unfinished");\n        '
        code=code.replace(stub,guard+body)
    (work/'SfenBoard.cs').write_text(code,encoding='utf-8')
    (work/'Program.cs').write_bytes((STARTER/'Program.cs').read_bytes())
    for name,relative in [('Board.cs','Engine/Foundation/Step02_EmptyBoard/Board.cs'),('BoardText.cs','Development/Examples/BoardText.cs')]:
        (work/name).write_bytes((ROOT/'KifuwarabeShogiMaple.Reference/src'/relative).read_bytes())
    project=work/'Test.csproj'
    project.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings></PropertyGroup></Project>',encoding='utf-8')
    subprocess.run(['dotnet','build',str(project),'-c','Release','--nologo','-m:1','-p:UseSharedCompilation=false','-nodeReuse:false'],env=env,check=True,timeout=90)
    target=work/'bin/Release/net8.0/Test.dll'
    for stage in range(1,6):
        env['SFEN_TEST_STAGE']=str(stage)
        subprocess.run([sys.executable,'-X','utf8',str(ROOT/'Advanced/SfenParser/tools/Check-Parser.py'),'--exercise',str(stage),'--target',str(target)],env=env,check=True,timeout=60)
    subprocess.run([sys.executable,'-X','utf8',str(ROOT/'Scripts/Check-Exercise.py'),'--step','4','--target',str(target)],env=env,check=True,timeout=60)
print('PASS: five optional advanced parser stages, later methods blocked, and final board check.')
