import os,sys,subprocess,tempfile,shutil
from pathlib import Path
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Scripts'))
import study_deployment as d
env=os.environ.copy();env.update(DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_USE_MSBUILD_SERVER='0',MSBUILDUSESERVER='0')
def run(args,cwd):
    p=subprocess.run(args,cwd=cwd,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
    if p.returncode:
        print(p.stdout.decode('utf-8',errors='replace'),flush=True);raise RuntimeError(args)
def build(work):
    run(['dotnet','build','KifuwarabePractice.slnx','-c','Release','-m:1','--nologo','--ignore-failed-sources','-p:UseSharedCompilation=false','-nodeReuse:false'],work)
with tempfile.TemporaryDirectory(prefix='studies-',dir=root/'artifacts') as temp:
    work=Path(temp)/'work'
    for n in range(1,13):
        d.apply_plan(d.make_plan(n,work))
    print('All 12 stages deployed into one workspace.',flush=True)
    assert not list((work/'studies').glob('Step*/src'))
    build(work); print('All skeleton projects build.',flush=True)
    reference=root/'KifuwarabeShogiMaple.Reference/src'
    for p in (work/'src').rglob('*.cs'):
        if p.name=='Program.cs':continue
        source=reference/p.relative_to(work/'src')
        assert source.is_file(),source
        shutil.copyfile(source,p)
    assert not d.make_plan(1,work).files
    build(work);print('Completed implementations build in all study views and root.',flush=True)
    for n in range(1,13):
        run([sys.executable,'studies/tools/Check-Exercise.py','--step',str(n),'--target',f'studies/Step{n:02}/bin/Release/net8.0/KifuwarabeStudy.Step{n:02}.dll'],work)
        print(f'Step{n:02} checks passed.',flush=True)
    run([sys.executable,'studies/tools/Check-Exercise.py','--step','12','--target','bin/Release/net8.0/KifuwarabePractice.dll'],work)
    print('Root active stage 12 checks passed.',flush=True)
