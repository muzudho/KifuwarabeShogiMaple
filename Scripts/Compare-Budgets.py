"""当然予算法: A200 / A'300 / B300. Offline, paired colours, auditable moves.

Input: {"positions":[{"id":"...","position":"startpos moves ..."}]}.
No calibration/training is performed on these positions. Incomplete games do not
count as draws or wins; this runner never deploys a candidate.
"""
import argparse, collections, hashlib, json, os, pathlib, subprocess, time

class Engine:
    def __init__(self, dll):
        self.process = subprocess.Popen(['dotnet', str(dll.resolve()), '--budget-research'],
            stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True,
            creationflags=subprocess.BELOW_NORMAL_PRIORITY_CLASS if os.name == 'nt' else 0)

    def ask(self, command, position, **kwargs):
        self.process.stdin.write(json.dumps(dict(command=command, position=position, **kwargs))+'\n')
        self.process.stdin.flush()
        response = self.process.stdout.readline()
        if not response:
            raise RuntimeError(self.process.stderr.read())
        result = json.loads(response)
        if 'error' in result:
            raise RuntimeError(result['error'])
        return result

    def close(self):
        self.process.stdin.close()
        try:
            assert self.process.wait(timeout=10) == 0
        finally:
            if self.process.poll() is None:
                self.process.kill()
                self.process.wait()

def search(engine, position, algorithm, nodes, depth=5, milliseconds=1000):
    result = engine.ask('search', position, algorithm=algorithm, nodes=nodes, depth=depth, milliseconds=milliseconds)
    assert result['Nodes'] <= nodes, result
    return result

def checks(engine):
    positions = ['startpos', 'sfen k3r4/9/9/9/9/9/9/4G4/4K4 b - 1',
                 'sfen k8/9/4p4/4R4/9/9/9/9/4K4 b - 1']
    for position in positions:
        legal = engine.ask('inspect', position)['legal']
        for algorithm in ['plain', 'ordered-ab']:
            for budget in [0, 1, 30, 200, 300]:
                result = search(engine, position, algorithm, budget)
                assert result['Move'] in legal
        # Same leaf evaluator / complete minimax must have the same value.
        a = search(engine, position, 'plain', 100000, depth=2)
        b = search(engine, position, 'ordered-ab', 100000, depth=2)
        assert a['Depth'] == b['Depth'] == 2, (a,b)
        assert a['Score'] == b['Score'], (a,b)
    mate = 'sfen 4k4/4p4/4RG3/9/9/9/9/9/4K4 b - 1'
    for algorithm in ['plain', 'ordered-ab']:
        result = search(engine, mate, algorithm, 10000, depth=1)
        assert result['Score'] == 99999, result
        final = engine.ask('inspect', mate+' moves '+result['Move'])
        assert final['check'] and not final['legal'], (result, final)
    zero = search(engine, 'startpos', 'ordered-ab', 0)
    one = search(engine, 'startpos', 'ordered-ab', 1)
    assert zero['Depth'] == one['Depth'] == 0
    partial = search(engine, 'startpos', 'ordered-ab', 2)
    assert partial['Depth'] == 0 and partial['PartialRoot'] and partial['Nodes'] == 2
    assert not search(engine, 'startpos', 'plain', 2)['PartialRoot']
    # Visit-count experiments must be reproducible independently of timing noise.
    a = search(engine, 'startpos', 'ordered-ab', 300)
    b = search(engine, 'startpos', 'ordered-ab', 300)
    for key in ['Move', 'Score', 'Depth', 'Nodes', 'OrderingInspections', 'Stop', 'PartialRoot']:
        assert a[key] == b[key], (a,b)
    print('PASS: exact node limits, legal fallback, complete minimax equivalence', flush=True)

def play(engine, opening, opponent_budget, candidate_black, max_plies, equal_time_ms=0):
    position = opening['position']
    # Validated position parser decides side, including SFEN starts and move histories.
    state = engine.ask('inspect', position)
    black = state['key'].startswith('b:')
    seen = collections.Counter()
    rows = []
    while True:
        legal = state['legal']
        if not legal:
            # A side without a move loses iff checked; otherwise it is a draw.
            winner = ('white' if black else 'black') if state['check'] else None
            outcome = 'win' if winner == ('black' if candidate_black else 'white') else 'loss' if winner else 'draw'
            return dict(outcome=outcome, reason='checkmate' if winner else 'no-legal-moves', rows=rows)
        seen[state['key']] += 1
        if seen[state['key']] >= 4:
            # Perpetual check requires adjudication; do not invent a draw.
            return dict(outcome='unresolved', reason='fourfold-needs-adjudication', rows=rows)
        if len(rows) >= max_plies:
            return dict(outcome='unresolved', reason='ply-cap', rows=rows)
        candidate = black == candidate_black
        result = search(engine, position, 'ordered-ab' if candidate else 'plain',
                        2147483647 if equal_time_ms else 300 if candidate else opponent_budget,
                        depth=9 if equal_time_ms else 5, milliseconds=equal_time_ms or 1000)
        assert result['Move'] in legal, result
        if result['Stop'] == 'time' and not equal_time_ms:
            return dict(outcome='unresolved', reason='time-cap', rows=rows)
        rows.append(dict(side='black' if black else 'white', engine='B' if candidate else 'A', **result))
        position += (' ' if ' moves ' in position or position.endswith(' moves') else ' moves ') + result['Move']
        state = engine.ask('inspect', position)
        black = not black

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('dll', type=pathlib.Path)
    parser.add_argument('--positions', type=pathlib.Path)
    parser.add_argument('--output', type=pathlib.Path)
    parser.add_argument('--max-plies', type=int, default=80)
    parser.add_argument('--equal-time-ms', type=int, default=0)
    args = parser.parse_args()
    engine = Engine(args.dll)
    try:
        checks(engine)
        if not args.positions:
            return
        assert args.output and args.max_plies > 0 and 0 <= args.equal_time_ms <= 10000
        data = json.loads(args.positions.read_text(encoding='utf-8-sig'))
        report = dict(schemaVersion=1, equalTimeMilliseconds=args.equal_time_ms, dllSha256=hashlib.sha256(args.dll.read_bytes()).hexdigest(),
                      datasetSha256=hashlib.sha256(args.positions.read_bytes()).hexdigest(),
                      nodeDefinition='one Negamax entry including root, leaves, repeated iterations; move-metadata ordering inspections separate, no child evaluation during ordering',
                      evaluation='material only, equal for A/A-prime/B; AvoidPolicy disabled', games=[])
        args.output.parent.mkdir(parents=True, exist_ok=True)
        for opening in data['positions']:
            for budget in ([300] if args.equal_time_ms else [200, 300]):
                for candidate_black in [True, False]:
                    result = play(engine, opening, budget, candidate_black, args.max_plies, args.equal_time_ms)
                    report['games'].append(dict(opening=opening, opponentBudget=budget, candidateBlack=candidate_black, **result))
                    report['summary'] = {str(n):dict(collections.Counter(g['outcome'] for g in report['games'] if g['opponentBudget']==n)) for n in [200,300]}
                    # Save after each game so interrupted work is reviewable and resumable as data.
                    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
                    print(json.dumps(dict(opening=opening['id'], opponentBudget=budget, candidateBlack=candidate_black,
                                          outcome=result['outcome'], reason=result['reason'], plies=len(result['rows']))), flush=True)
        print(json.dumps(report['summary']), flush=True)
    finally:
        engine.close()

if __name__ == '__main__':
    main()
