"""Exercise the independently built growth stages. Uses Python's standard library."""
from pathlib import Path
import re
import subprocess

ROOT = Path(__file__).resolve().parents[1]


def run(stage, *args, input=None, ok=True):
    name = 'KifuwarabeShogiMaple' + ('.' + stage if stage else '')
    dll = ROOT / name / 'bin/Release/net8.0' / (name + '.dll')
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

print('PASS: empty/initial/SFEN boards, malformed SFEN, three USI stages, legal replay, material capture, resignation fallback, new-game reset')
