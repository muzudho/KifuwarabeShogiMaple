"""Generate numbered starter guidance from the reviewed implementation sequence."""
import argparse
import json
from pathlib import Path
import re
from lesson_numbering import todo_id, task_token, hint_filename, format_number, spec_filename, hint_task_token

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
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text(text, encoding='utf-8')

    for number in range(1, 13):
        lesson, = LESSONS.glob(f'KifuwarabeShogiMaple.Step{number:02d}_*')
        starter = lesson/'starter'
        entries = sequence[str(number)]
        mapping = {(e['file'], e['member']): (i, e)
                   for i, e in enumerate(entries, 1)}
        assert len(mapping) == len(entries), ('Duplicate member', number)
        for entry in entries:
            assert isinstance(entry.get('spec'), list) and entry['spec'], ('Missing specification', number, entry['member'])
            assert all(isinstance(s, str) and s.strip() and '\n' not in s and '\r' not in s
                       for s in entry['spec']), ('Invalid specification', number, entry['member'])
            assert isinstance(entry.get('spec_title'), str) and entry['spec_title'].strip()
            assert isinstance(entry.get('hints'), list) and entry['hints'], ('Missing hints', number, entry['member'])
            assert all(isinstance(h, str) and h.strip() and '\n' not in h and '\r' not in h
                       for h in entry['hints']), ('Invalid hint', number, entry['member'])
            assert isinstance(entry.get('hint_titles'), list) and len(entry['hint_titles']) == len(entry['hints']), ('Missing hint titles', number, entry['member'])
            assert all(isinstance(h, str) and h.strip() and '\n' not in h and '\r' not in h
                       for h in entry['hint_titles']), ('Invalid hint title', number, entry['member'])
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
                return '\n'.join(match[1] + line for line in comments) + '\n' + match[2]

            updated = TODO.sub(annotate, text)
            if updated != text:
                write(source, updated)
        assert found == set(mapping), ('Stale order', number, set(mapping)-found)
        guide = f'''# Step{number:02d}：実装する順番

最初は下の **Step{number:02d}-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step{number:02d}-01]-[00]` が実装、同じ項目番号の `[01]` が必読の仕様、`[02]` 以降が任意のヒントです。「説明」列を昇順にすると実装→仕様→ヒント→次の実装と並びます。項目を選んだら、コードを書く前に必ず仕様を開いてください。

本体は **■ 実装：**、必読の仕様は **■ 仕様：**、任意のヒントは **・ ヒント：** が目印です。

仕様には入力・戻り値・出力文字列・守る条件を記載し、折りたたみ用のregionには隠していません。[仕様一覧](../docs/README.md)からも開けます。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

'''
        for i, entry in enumerate(entries, 1):
            label = todo_id(number, i)
            guide += f"- [ ] **{label}** [{Path(entry['file']).name}](src/{entry['file']}) — `{entry['member']}`\n  {entry['goal']}\n\n"
            guide += f'  **実装前に必ず読む：** [仕様](../docs/{spec_filename(number, i)})\n\n'
        spec_index = f'# Step{number:02d}：仕様一覧（必読）\n\n各項目の実装前に対応する仕様を開いてください。完成時の入出力や守る条件を定めています。ヒントは必要なときだけ読むものですが、仕様は全員が参照する前提です。\n\n'
        for index, entry in enumerate(entries, 1):
            label = todo_id(number, index)
            name = spec_filename(number, index)
            spec_index += f'- [{label}：{entry["spec_title"]}]({name})\n'
            spec_doc = f'// {task_token(number, index, 1)}: ■ 仕様：{entry["spec_title"]}\n\n'
            spec_doc += f'// 対象: {entry["file"]}\n// メンバー: {entry["member"]}\n// 実装前に必ず読み、入出力と守る条件を確認してください。\n//\n'
            spec_doc += '\n'.join('// ・ ' + line for line in entry['spec']) + '\n'
            write(lesson/'docs'/name, spec_doc)
        write(lesson/'docs/README.md', spec_index)
        if number == 12:
            protocol = ROOT/'KifuwarabeShogiMaple.Reference/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs'
            if protocol.is_file():
                lines = protocol.read_text(encoding='utf-8-sig').splitlines()
                protocol_options = [line.strip() for line in lines if line.strip().startswith('option name ')]
                assert protocol_options
                protocol_doc = '# Step12：USIのオプション定義（必読）\n\nこのレッスンのusi応答で通知する定義です。名前の大小文字・型・既定値・範囲を表記どおりに扱います。\n\n```text\n' + '\n'.join(protocol_options) + '\n```\n\n'
                protocol_doc += '通常の探索時間の上限は200ms。movetime指定時は通信の余裕を差し引き、残り時間・秒読み・加算時間の指定時も余裕を確保します。infinite/ponderの結果はstop/ponderhitまで公開を保留します。\n'
                write(lesson/'docs/ProtocolOptions.md', protocol_doc)
        hint_index = f'# Step{number:02d}：項目別ヒント一覧\n\n見出しは困っている内容だけです。本文は必要なヒント専用C#ファイルを開くまで表示しません。各ファイルはコメントと折りたたみ用のregionだけで、実行する処理はありません。タスク一覧の項目番号・サブ番号と対応します。\n\n'
        for index, entry in enumerate(entries, 1):
            label = todo_id(number, index)
            hint_index += f'## {label}：{entry["member"]}\n\n'
            for hint_number, (title, body) in enumerate(zip(entry['hint_titles'], entry['hints']), 1):
                name = hint_filename(number, index, hint_number)
                token = hint_task_token(number, index, hint_number)
                hint_index += f'- [{token}：{title}]({name})\n'
                hint_doc = f'// {token}: ・ ヒント：{title}\n\n#region ヒント本文\n// {body}\n#endregion\n'
                write(lesson/'hints/tasks'/name, hint_doc)
            hint_index += '\n'
        write(lesson/'hints/tasks/README.md', hint_index)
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
