"""Check ranking, learning, model loading and actual move-selection influence."""
import json, pathlib, subprocess, sys, tempfile

engine = sys.argv[1:]
assert engine, 'Pass engine executable, or dotnet engine.dll'

def run(*args, input=None, ok=True):
    result = subprocess.run([*engine, *args], input=input, text=True, capture_output=True, timeout=30)
    assert (result.returncode == 0) == ok, result.stderr
    return result.stdout

with tempfile.TemporaryDirectory() as folder:
    root = pathlib.Path(folder)
    record, model = root/'record.json', root/'model.json'
    record.write_text(json.dumps({'moves':['7g7f', '3c3d', '2g2f', '8c8d']}))
    first = json.loads(run('--avoid-policy', 'train', str(record), str(model)))
    assert first['Observations'] == 4
    assert first['rows'][0]['legalCount'] == 30
    assert first['rows'][0]['tieAdjustedPrefix'] == 14.5
    assert first['rows'][0]['exclusionFraction'] == .5
    before = model.read_bytes()
    report = json.loads(run('--avoid-policy', 'evaluate', str(record), str(model)))
    assert model.read_bytes() == before  # evaluation cannot train on its answers
    for row in report['rows']:
        ranked = row['ranking']
        assert len({m['move'] for m in ranked}) == row['legalCount']
        assert ranked[row['correctPrefix']]['move'] == row['actualMove']
        assert all(0 <= m['notPlayedProbability'] <= 1 for m in ranked)
        assert abs(sum(1-m['notPlayedProbability'] for m in ranked)-1) < 1e-10
    # Strong learned aversion to baseline 9g9f must affect actual USI choice.
    model.write_text(json.dumps({'Version':1,'Observations':1,'Weights':{'to:Pawn:45':-10}}))
    plain = run(input='position startpos\ngo movetime 1000\nquit\n')
    learned = run(input=f'setoption name AvoidPolicyFile value {model}\nposition startpos\ngo movetime 1000\nquit\n')
    assert 'bestmove 9g9f' in plain, plain
    assert 'bestmove ' in learned and 'bestmove 9g9f' not in learned, learned
    record.write_text(json.dumps({'moves':['7g7a']}))
    run('--avoid-policy', 'train', str(record), str(model), ok=False)
    assert json.loads(model.read_text())['Observations'] == 1  # failed record not saved
print('PASS: ranking, tie baseline, probability sum, frozen evaluation, selection influence, illegal record')
