"""Generate numbered starter guidance from the reviewed implementation sequence."""
import argparse
import json
from pathlib import Path
import re
from lesson_numbering import todo_id, task_token

ROOT = Path(__file__).resolve().parents[1]
LESSONS = ROOT / 'Lessons000_Basic'
TODO = re.compile(r'(?m)^([ \t]*)// TODO(?:\[[^\]]+\])?(?:-\[[^\]]+\])?:[^\n]*'
                  r'(?:\n[ \t]*// TODO(?:\[[^\]]+\])?(?:-\[[^\]]+\])?:[^\n]*)*'
                  r'\n([ \t]*throw new System.NotImplementedException\("Step(\d+): (.+?) を実装してください。"\);)')


def main():
    parser = argparse.ArgumentParser(description='教材の実装順番号と案内を更新します。学習者の作業先は編集しません。')
    parser.add_argument('--check', action='store_true', help='変更せず、生成結果との一致を確認する')
    options = parser.parse_args()
    sequence = json.loads((LESSONS/'implementation-order.json').read_text(encoding='utf-8'))
    changed = []

    def write(path, text):
        old = path.read_text(encoding='utf-8-sig') if path.is_file() else None
        if old != text:
            changed.append(path.relative_to(ROOT).as_posix())
            if not options.check:
                path.write_text(text, encoding='utf-8')

    for number in range(1, 13):
        lesson, = LESSONS.glob(f'KifuwarabeShogiMaple.Step{number:02d}_*')
        starter = lesson/'starter'
        entries = sequence[str(number)]
        mapping = {(e['file'], e['member']): (i, e)
                   for i, e in enumerate(entries, 1)}
        assert len(mapping) == len(entries), ('Duplicate member', number)
        for entry in entries:
            assert isinstance(entry.get('hints'), list) and entry['hints'], ('Missing hints', number, entry['member'])
            assert all(isinstance(h, str) and h.strip() and '\n' not in h and '\r' not in h
                       for h in entry['hints']), ('Invalid hint', number, entry['member'])
        found = set()
        for source in sorted((starter/'src').rglob('*.cs')):
            relative = source.relative_to(starter/'src').as_posix()
            text = source.read_text(encoding='utf-8-sig')

            def annotate(match):
                assert int(match[3]) == number
                key = (relative, match[4])
                assert key in mapping, ('Missing order', number, key)
                assert key not in found, ('Duplicate stub', number, key)
                found.add(key)
                index, entry = mapping[key]
                comments = [f'// {task_token(number, index)}: ■ 実装：{entry["goal"]}']
                comments += [f'// {task_token(number, index, hint_number)}: ・ ヒント：{hint}'
                             for hint_number, hint in enumerate(entry['hints'], 1)]
                return '\n'.join(match[1] + line for line in comments) + '\n' + match[2]

            updated = TODO.sub(annotate, text)
            if updated != text:
                write(source, updated)
        assert found == set(mapping), ('Stale order', number, set(mapping)-found)
        guide = f'''# Step{number:02d}：実装する順番

最初は下の **Step{number:02d}-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step{number:02d}-01]-[00]` が本体、同じ項目番号の `[01]` 以降がヒントです。「説明」列を昇順にすると本体→ヒント→次の本体と並びます。ヒントは各メソッド内のコメントにあり、実装の中身は自分で書きます。

本体は **■ 実装：**、ヒントは **・ ヒント：** が目印です。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

'''
        for i, entry in enumerate(entries, 1):
            label = todo_id(number, i)
            guide += f"- [ ] **{label}** [{Path(entry['file']).name}](src/{entry['file']}) — `{entry['member']}`\n  {entry['goal']}\n\n"
        guide += '''## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
'''
        write(starter/'implementation-order.md', guide)
        for path, link in [(starter/'README.md', 'implementation-order.md'),
                           (lesson/'README.md', 'starter/implementation-order.md'),
                           (lesson/'exercises/README.md', '../starter/implementation-order.md')]:
            text = path.read_text(encoding='utf-8-sig')
            marker = '[実装する順番]('
            if marker not in text:
                at = text.index('\n') + 1
                text = text[:at] + f'\n[実装する順番]({link})：**Step{number:02d}-01** から番号順に進めます。\n' + text[at:]
                write(path, text)
    if options.check and changed:
        print('FAIL: generated guidance differs:\n' + '\n'.join(changed))
        return 1
    print(f'PASS: 12 stages, {sum(len(v) for v in sequence.values())} numbered implementation tasks; {len(changed)} files updated.' if not options.check
          else 'PASS: all implementation numbers and guides match the reviewed sequence.')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
