"""Exercise the independently built growth stages. Uses Python's standard library."""
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
PROJECTS = {
    'Search': 'KifuwarabeShogiMaple.Step11_Search',
    'LearnedEvaluation': 'KifuwarabeShogiMaple.Step10_LearnedEvaluation',
    'PracticeOptions': 'KifuwarabeShogiMaple.Step09_PracticeOptions',
    'RepetitionHistory': 'KifuwarabeShogiMaple.Step08_RepetitionHistory',
    'LegalMove': 'KifuwarabeShogiMaple.Step05_LegalMove',
    'Resign': 'KifuwarabeShogiMaple.Step01_Resign',
    'EmptyBoard': 'KifuwarabeShogiMaple.Step02_EmptyBoard',
    'InitialPosition': 'KifuwarabeShogiMaple.Step03_InitialPosition',
    'SfenBoard': 'KifuwarabeShogiMaple.Step04_SfenBoard',
    'RandomMove': 'KifuwarabeShogiMaple.Step06_RandomMove',
    'MaterialGain': 'KifuwarabeShogiMaple.Step07_MaterialGain',
    '': 'KifuwarabeShogiMaple.Step12_CurrentEngine',
}


def run(stage, *args, input=None, ok=True):
    name = PROJECTS[stage]
    assembly = name if stage else 'KifuwarabeShogiMaple'
    dll = ROOT / 'Step000_Basic' / name / 'bin/Release/net8.0' / (assembly + '.dll')
    result = subprocess.run(['dotnet', str(dll), *args], input=input,
                            capture_output=True, text=True, encoding='utf-8', timeout=15)
    assert (result.returncode == 0) == ok, (stage, result.stderr)
    return result.stdout


def board_rows(output):
    rows = [line.split()[1:] for line in output.splitlines()[1:]]
    assert len(rows) == 9 and all(len(row) == 9 for row in rows), output
    return rows


empty = board_rows(run('EmptyBoard'))
assert all(cell == '.' for row in empty for cell in row)
initial = board_rows(run('InitialPosition'))
assert ''.join(initial[0]) == 'lnsgkgsnl'
assert ''.join(initial[7]) == '.B.....R.'
assert sum(cell != '.' for row in initial for cell in row) == 40
initial_sfen = 'lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL'
assert board_rows(run('SfenBoard', initial_sfen)) == initial
assert board_rows(run('SfenBoard', '9/9/9/9/9/9/9/9/9')) == empty
promoted = board_rows(run('SfenBoard', '4k4/9/9/9/4+P4/9/9/9/4K4'))
assert promoted[4][4] == '+P'
for bad in ['9/9', '8/9/9/9/9/9/9/9/9', '91/9/9/9/9/9/9/9/9',
            '4+K4/9/9/9/9/9/9/9/9', '4x4/9/9/9/9/9/9/9/9']:
    run('SfenBoard', bad, ok=False)

for stage in ['Resign', 'RandomMove', 'MaterialGain']:
    output = run(stage, input='usi\nisready\nusinewgame\nposition startpos\ngo\nquit\n')
    assert 'usiok\n' in output and 'readyok\n' in output, output
    assert 'option name' not in output, output
    moves = re.findall(r'^bestmove (.+)$', output, flags=re.MULTILINE)
    assert len(moves) == 1, output
    if stage == 'Resign':
        assert moves == ['resign']
    else:
        replay = run('', input=f'position startpos moves {moves[0]}\nisready\nquit\n')
        assert replay == 'readyok\n', (stage, moves, replay)

capture = '4k4/9/9/4r4/4R4/9/9/9/4K4 b - 1'
output = run('MaterialGain', input=f'position sfen {capture}\ngo\nquit\n')
assert output == 'bestmove 5e5d\n', output
mate = '4k4/9/9/9/9/9/4r4/3r1r3/4K4 b - 1'
for stage in ['RandomMove', 'MaterialGain']:
    output = run(stage, input=f'position sfen {mate}\ngo\nquit\n')
    assert output == 'bestmove resign\n', (stage, output)
    reset = run(stage, input=f'position sfen {mate}\nusinewgame\ngo\nquit\n')
    assert 'resign' not in reset and reset.startswith('bestmove '), (stage, reset)

legal = run('LegalMove').splitlines()
assert len(legal) == 30 and len(set(legal)) == 30, legal
assert '7g7f' in legal and '2g2f' in legal
history = run('RepetitionHistory').splitlines()
assert len(history) == 5, history
assert history[0].startswith('0: occurrence=1 mover=start'), history
assert history[4].startswith('4: occurrence=2 mover=white'), history
practice = run('PracticeOptions').splitlines()
counts = re.fullmatch(r'legal=(\d+) candidates=(\d+)', practice[0])
assert counts and int(counts[1]) == 30, practice
assert 0 < int(counts[2]) < 30 and len(practice[1:]) == int(counts[2]), practice
assert set(practice[1:]) <= set(legal), practice
assert '9i9h' not in practice[1:] and '1i1h' not in practice[1:]
evaluations = {}
for line in run('LearnedEvaluation').splitlines():
    row = re.fullmatch(r'(\S+) probability=([\d.]+) penalty=(-?\d+)', line)
    assert row, line
    evaluations[row[1]] = (float(row[2]), int(row[3]))
assert set(evaluations) == set(legal), evaluations
assert abs(sum(p for p, _ in evaluations.values()) - 1) < 0.0001
assert evaluations['9g9f'][0] < evaluations['7g7f'][0]
assert evaluations['9g9f'][1] < 0 and evaluations['7g7f'][1] == 0
search = run('Search').splitlines()
assert search[0].removeprefix('bestmove ') in legal, search
assert re.fullmatch(r'depth=\d+ nodes=\d+ score=-?\d+ timedOut=(True|False)', search[1]), search

# A runnable step must not compile sources from a later growth stage.
solution = ET.parse(ROOT / 'KifuwarabeShogiMaple.slnx')
reference = solution.find('Project')
assert reference is not None and reference.attrib['Path'] == 'KifuwarabeShogiMaple.Reference/KifuwarabeShogiMaple.Reference.csproj'
folder = solution.find('Folder')
assert folder is not None and folder.attrib['Name'] == '/Step000_Basic/'
projects = folder.findall('Project')
assert len(projects) == 12
numbers = []
for entry in projects:
    project = ROOT / entry.attrib['Path']
    number = int(re.search(r'\.Step(\d+)_', project.stem)[1])
    numbers.append(number)
    for item in ET.parse(project).findall('.//Compile'):
        files = list(project.parent.glob(item.attrib['Include']))
        assert files, (project, item.attrib['Include'])
        if 'KifuwarabeShogiMaple.Reference/src/' in item.attrib['Include']:
            assert item.get('Link', '').startswith('solutions/src/'), (project, item.attrib)
        for source in files:
            relative = source.resolve().as_posix().split('/src/', 1)[1]
            for later in re.findall(r'(?:^|/)Step(\d+)_', relative):
                assert int(later) <= number, (project, source)
assert sorted(numbers) == list(range(1, 13)), numbers

print('PASS: all twelve stages, board parsing, USI lifecycle, legal moves, history, filtered candidates, model scores, search, and independent source boundaries')
