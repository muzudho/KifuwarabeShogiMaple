"""Shared, implementation-independent checks for the lesson executables."""
import re

INITIAL_SFEN = 'lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL'
INITIAL = [list(row) for row in ['lnsgkgsnl', '.r.....b.', 'ppppppppp',
                               '.........', '.........', '.........',
                               'PPPPPPPPP', '.B.....R.', 'LNSGKGSNL']]
EMPTY = [['.'] * 9 for _ in range(9)]
LEGAL = set('9g9f 8g8f 7g7f 6g6f 5g5f 4g4f 3g3f 2g2f 1g1f '
            '2h7h 2h6h 2h5h 2h4h 2h3h 2h1h 9i9h 7i7h 7i6h '
            '6i7h 6i6h 6i5h 5i6h 5i5h 5i4h 4i5h 4i4h 4i3h '
            '3i4h 3i3h 1i1h'.split())


def require(condition, message):
    if not condition:
        raise AssertionError(message)


def board_rows(output):
    rows = [line.split()[1:] for line in output.splitlines()[1:]]
    require(len(rows) == 9 and all(len(row) == 9 for row in rows),
            '盤面を見出しの後に９行×９マスで表示してください。\n' + output)
    return rows


def check_sfen_exercise(exercise, run):
    """Exercise 1/2 test small functions through the supplied lesson entry."""
    require(exercise in range(1, 6), 'Step04の課題番号は1～5です。')
    for digit in '149':
        require(run('--lesson-exercise', '1', digit).strip() == digit,
                '数字１文字を空マスの個数として返してください。')
    for bad in ['0', 'x', '+']:
        run('--lesson-exercise', '1', bad, ok=False)
    if exercise >= 2:
        for row, column, piece in [('4k4', 4, 'k'), ('K8', 0, 'K'), ('8K', 8, 'K')]:
            expected = [line[:] for line in EMPTY]
            expected[4][column] = piece
            require(board_rows(run('--lesson-exercise', '2', row)) == expected,
                    '１段だけ読み、指定された段の指定された列に玉を置いてください。')
        require(board_rows(run('--lesson-exercise', '2', '9')) == EMPTY,
                '空の１段を読み取れません。')
        for bad in ['8', '91', '9K']:
            run('--lesson-exercise', '2', bad, ok=False)
    if exercise >= 3:
        check_sfen_board(exercise - 2, run)


def check_sfen_board(exercise, run):
    """Cumulative checks, allowing the remaining piece readers to be unfinished."""
    require(exercise in (1, 2, 3), 'Step04の課題番号は1～3です。')
    expected = [row[:] for row in EMPTY]
    expected[0][4], expected[8][4] = 'k', 'K'
    require(board_rows(run('4k4/9/9/9/9/9/9/9/4K4')) == expected,
            '上段の中央にk、下段の中央にKを置いてください。')
    require(board_rows(run('9/9/9/9/9/9/9/9/9')) == EMPTY, '空のSFENを読めません。')
    expected = [row[:] for row in EMPTY]
    expected[1][1], expected[6][7] = 'k', 'K'
    require(board_rows(run('9/1k7/9/9/9/9/7K1/9/9')) == expected,
            '数字で進めた先のマスに玉を配置してください。')
    for bad in ['9/9', '/'.join(['9'] * 10), '8/9/9/9/9/9/9/9/9',
                '91/9/9/9/9/9/9/9/9', '9K/9/9/9/9/9/9/9/9']:
        run(bad, ok=False)
    if exercise >= 2:
        require(board_rows(run(INITIAL_SFEN)) == INITIAL, '成っていない駒の配置が違います。')
        for bad in ['4x4/9/9/9/9/9/9/9/9', '4X4/9/9/9/9/9/9/9/9',
                    '0k8/9/9/9/9/9/9/9/9']:
            run(bad, ok=False)
    if exercise >= 3:
        placement = '+P+L+N+S+B+R3/+p+l+n+s+b+r3/9/9/9/9/9/9/9'
        expected = [row[:] for row in EMPTY]
        expected[0] = ['+P', '+L', '+N', '+S', '+B', '+R', '.', '.', '.']
        expected[1] = ['+p', '+l', '+n', '+s', '+b', '+r', '.', '.', '.']
        require(board_rows(run(placement)) == expected, '成駒の種類・大文字と小文字・マス数を確認してください。')
        for bad in ['4+K4/9/9/9/9/9/9/9/9', '4+G4/9/9/9/9/9/9/9/9',
                    '4+g4/9/9/9/9/9/9/9/9', '8+/9/9/9/9/9/9/9/9',
                    '4++P4/9/9/9/9/9/9/9/9']:
            run(bad, ok=False)


def check_stage(number, run):
    """run(*args, input=None, ok=True) executes only the program under test."""
    if number == 2:
        require(board_rows(run()) == EMPTY, '空の盤の81マスを . で表示してください。')
    elif number == 3:
        require(board_rows(run()) == INITIAL, '平手の40枚の配置が期待と違います。')
    elif number == 4:
        check_sfen_board(3, run)
    elif number == 5:
        legal = run().splitlines()
        require(len(legal) == 30 and set(legal) == LEGAL,
                '開始局面の合法手30手が重複なく揃っていません。\n' + '\n'.join(legal))
    elif number == 8:
        history = run().splitlines()
        require(len(history) == 5, '既定の玉の往復例は履歴5件です。')
        require(history[0].startswith('0: occurrence=1 mover=start'), history)
        require(history[4].startswith('4: occurrence=2 mover=white'), history)
    elif number == 9:
        practice = run().splitlines()
        counts = re.fullmatch(r'legal=(\d+) candidates=(\d+)', practice[0] if practice else '')
        require(counts is not None and int(counts[1]) == 30, '先頭に legal=30 candidates=件数 を表示してください。')
        require(0 < int(counts[2]) < 30 and len(practice[1:]) == int(counts[2]), practice)
        require(set(practice[1:]) <= LEGAL, '候補に開始局面の合法手以外が含まれています。')
        require('9i9h' not in practice[1:] and '1i1h' not in practice[1:], '隅の香車の静かな移動が残っています。')
    elif number == 10:
        evaluations = {}
        for line in run().splitlines():
            row = re.fullmatch(r'(\S+) probability=([\d.]+) penalty=(-?\d+)', line)
            require(row is not None, '評価の表示形式が違います: ' + line)
            require(row[1] not in evaluations, '着手が重複しています: ' + row[1])
            evaluations[row[1]] = (float(row[2]), int(row[3]))
        require(set(evaluations) == LEGAL, '全合法手の評価が揃っていません。')
        require(all(0 <= p <= 1 for p, _ in evaluations.values()), '確率は0〜1です。')
        require(abs(sum(p for p, _ in evaluations.values()) - 1) < 0.0001, '確率の合計が1ではありません。')
        require(evaluations['9g9f'][0] < evaluations['7g7f'][0], '説明用モデルの確率の大小が違います。')
        require(evaluations['9g9f'][1] < 0 and evaluations['7g7f'][1] == 0, '説明用モデルの減点が違います。')
    elif number == 11:
        search = run().splitlines()
        require(len(search) == 2, 'bestmove と探索結果の２行を表示してください。')
        require(search[0].removeprefix('bestmove ') in LEGAL, '開始局面の合法手を選べていません。')
        require(re.fullmatch(r'depth=\d+ nodes=\d+ score=-?\d+ timedOut=(True|False)', search[1]) is not None,
                'depth、nodes、score、timedOut を表示してください。')
    elif number not in (1, 6, 7):
        raise ValueError('このチェックが扱う段階は01〜11です。')

    if number in (1, 6, 7):
        output = run(input='usi\nisready\nusinewgame\nposition startpos\ngo\nquit\n')
        require('usiok\n' in output and 'readyok\n' in output, 'USIの接続確認の返事がありません。\n' + output)
        require('option name' not in output, 'この段階では後のオプションを公開しません。')
        moves = re.findall(r'^bestmove (.+)$', output, flags=re.MULTILINE)
        require(len(moves) == 1, 'go に対して bestmove を１回返してください。\n' + output)
        require(moves == ['resign'] if number == 1 else moves[0] in LEGAL,
                '投了または合法手の選択が期待と違います。\n' + output)
    if number == 7:
        capture = '4k4/9/9/4r4/4R4/9/9/9/4K4 b - 1'
        output = run(input=f'position sfen {capture}\ngo\nquit\n')
        require(output == 'bestmove 5e5d\n', '飛車を取る 5e5d を選ぶ例が失敗しました。\n' + output)
    if number in (6, 7):
        mate = '4k4/9/9/9/9/9/4r4/3r1r3/4K4 b - 1'
        output = run(input=f'position sfen {mate}\ngo\nquit\n')
        require(output == 'bestmove resign\n', '合法手がない局面で投了してください。\n' + output)
        output = run(input=f'position sfen {mate}\nusinewgame\ngo\nquit\n')
        moves = re.findall(r'^bestmove (.+)$', output, flags=re.MULTILINE)
        require(len(moves) == 1 and moves[0] in LEGAL, 'usinewgame で開始局面に戻れていません。\n' + output)
