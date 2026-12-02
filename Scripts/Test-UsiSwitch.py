import pathlib, subprocess, json, threading, queue, time, sys, tempfile, shutil
source=pathlib.Path(sys.argv[1]).resolve()
# Always test disposable copies, never mutate or consume live deployment requests.
workspace=tempfile.TemporaryDirectory(prefix='maple-switch-check-')
root=pathlib.Path(workspace.name)
for folder in ('','1系','2系'):
    destination=root/folder;destination.mkdir(parents=True,exist_ok=True)
    for f in (source/folder).iterdir():
        if f.is_file() and (f.suffix in ('.dll','.exe') or f.name.endswith(('.deps.json','.runtimeconfig.json'))):shutil.copy2(f,destination/f.name)
(root/'engine-switch.json').write_text(json.dumps({'primary':1,'engines':[{'path':f'{n}系/KifuwarabeShogiMaple.exe'} for n in range(1,10)]}),encoding='utf-8')
(root/'request-primary.json').write_text(json.dumps({'request-primary':2,'request-id':'isolated-regression'}),encoding='utf-8')
p=subprocess.Popen(['dotnet',str(root/'OasisShogi.Tools.UsiEngineSwitch.dll')],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.PIPE,text=True,encoding='utf-8')
q=queue.Queue()
threading.Thread(target=lambda:[q.put(line.strip()) for line in p.stdout],daemon=True).start()
seen=[]
def send(s): p.stdin.write(s+'\n');p.stdin.flush()
def until(target):
    deadline=time.monotonic()+180
    while time.monotonic()<deadline:
        s=q.get(timeout=max(1,deadline-time.monotonic()));seen.append(s)
        if s==target or s.startswith(target+' '):return s
    raise TimeoutError(target)
try:
    send('usi');until('usiok')
    assert any('Engine Switching' in s for s in seen if s.startswith('id name '))
    assert any(s.startswith('option name EngineSlot ') for s in seen)
    assert (root/'request-primary.json').exists(), 'preview consumed request'
    send('setoption name EngineSlot value auto');send('isready');until('readyok')
    receipt=json.loads((root/'request-primary-result.json').read_text(encoding='utf-8-sig'))
    assert receipt['status']=='accepted' and receipt['requestedPrimary']==2
    assert json.loads((root/'engine-switch.json').read_text(encoding='utf-8-sig'))['primary']==2
    send('usinewgame');send('position startpos');send('go btime 300000 wtime 300000 binc 10000 winc 10000');until('bestmove')
    assert any(s.startswith('info depth 1 ') for s in seen)
    send('setoption name EngineSlot value 9');until('info string EngineSwitch EngineSlot is locked after isready')
    send('position startpos moves 7g7f 3c3d');send('go infinite');send('stop');until('bestmove')
    send('gameover draw');send('quit');assert p.wait(timeout=30)==0
    assert not p.stderr.read()
    statuses=[json.loads(f.read_text()) for f in (root/'engine-status').glob('*.json')]
    assert any(s['runningPrimary']==2 and s['state']=='stopped' for s in statuses)
    print('PASS: USI preview preserves request, auto adopts slot 2, switching name/options, evaluation, async stop, slot lock and clean status')
finally:
    if p.poll() is None:p.kill();p.wait()
    workspace.cleanup()
