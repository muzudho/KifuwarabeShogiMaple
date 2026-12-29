"""Generate numbered starter guidance from the reviewed implementation sequence."""
import argparse
import json
from pathlib import Path
import re
from lesson_text import platform_text
from lesson_documentation import annotate_contracts
from lesson_documents import named_document_path, rewrite_document_links
from lesson_guide import render_guide
from study_deployment import verification_instructions
from lesson_numbering import todo_id, task_token, hint_filename, format_number, spec_filename, hint_task_token

ROOT = Path(__file__).resolve().parents[1]
LESSONS = ROOT / 'Lessons000_Basic'
TODO = re.compile(r'(?m)^([ \t]*)// TODO(?:\[[^\]]+\])?(?:-\[[^\]]+\])?:[^\n]*'
                  r'(?:\n[ \t]*// TODO(?:\[[^\]]+\])?(?:-\[[^\]]+\])?:[^\n]*)*'
                  r'(?:\n[ \t]*// (?:補足|実装要件)：[^\n]*)*'
                  r'\n([ \t]*throw new System.NotImplementedException\("Step(\d+): (.+?) を実装してください。"\);)')


def main():
    parser = argparse.ArgumentParser(description='教材の実装順番号と案内を更新します。学習者の作業先は編集しません。')
    parser.add_argument('--check', action='store_true', help='変更せず、生成結果との一致を確認する')
    options = parser.parse_args()
    sequence = json.loads((LESSONS/'implementation-order.json').read_text(encoding='utf-8'))
    changed = []

    def write(path, text):
        original_path = path
        path = named_document_path(path)
        old = path.read_bytes() if path.is_file() else None
        data = platform_text(rewrite_document_links(text.encode('utf-8'), original_path), path)
        if old != data:
            changed.append(path.relative_to(ROOT).as_posix())
            if not options.check:
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_bytes(data)

    for number in range(1, 13):
        lesson, = LESSONS.glob(f'KifuwarabeShogiMaple.Step{number:02d}_*')
        starter = lesson/'starter'
        entries = sequence[str(number)]
        exercises = [(i, e) for i, e in enumerate(entries, 1) if not e.get('prepared', False)]
        prepared = [(i, e) for i, e in enumerate(entries, 1) if e.get('prepared', False)]
        first_id = todo_id(number, exercises[0][0])
        mapping = {(e['file'], e['member']): (i, e)
                   for i, e in exercises}
        assert len(mapping) == len(exercises), ('Duplicate member', number)
        for index, entry in prepared:
            source = starter/'src'/entry['file']
            text = source.read_text(encoding='utf-8-sig')
            assert f'準備済み[{todo_id(number, index)}]' in text, ('Missing prepared implementation', number, entry['member'])
            assert task_token(number, index) not in text, ('Prepared member still has a task', number, entry['member'])
            assert f'NotImplementedException("Step{number:02d}: {entry["member"]} を実装してください。")' not in text
        for entry in entries:
            assert isinstance(entry.get('requirements', []), list) and all(
                isinstance(requirement, str) and requirement.strip() and '\n' not in requirement and '\r' not in requirement
                for requirement in entry.get('requirements', [])), ('Invalid implementation requirements', number, entry['member'])
            assert isinstance(entry.get('notes', []), list) and all(
                isinstance(note, str) and note.strip() and '\n' not in note and '\r' not in note
                for note in entry.get('notes', [])), ('Invalid implementation notes', number, entry['member'])
            assert isinstance(entry.get('references'), list) and entry['references'], ('Missing references', number, entry['member'])
            for reference in entry['references']:
                assert all(isinstance(reference.get(k), str) and reference[k].strip() and '\n' not in reference[k] and '\r' not in reference[k]
                           for k in ['document', 'section', 'title']), ('Invalid reference', reference)
                assert re.fullmatch(r'[A-Za-z0-9-]+\.md', reference['document']), reference
                document = LESSONS/'docs/References'/reference['document']
                assert f'<a id="{reference["section"]}"></a>' in document.read_text(encoding='utf-8'), ('Missing section', reference)
            assert isinstance(entry.get('hints'), list) and entry['hints'], ('Missing hints', number, entry['member'])
            assert all(isinstance(h, str) and h.strip() and '\r' not in h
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
                comments.extend('// 実装要件：' + requirement for requirement in entry.get('requirements', []))
                comments.extend('// 補足：' + note for note in entry.get('notes', []))
                return '\n'.join(match[1] + line for line in comments) + '\n' + match[2]

            updated = TODO.sub(annotate, text)
            updated = annotate_contracts(updated, [(i, e) for i, e in exercises if e['file'] == relative], number)
            write(source, updated)
        assert found == set(mapping), ('Stale order', number, set(mapping)-found)
        spec_index = f'# Step{number:02d}：仕様の参照先一覧（必読）\n\n各項目の参照先を確認し、指定された共通資料の節を読んでから実装してください。ここには課題の答えを抜き出しません。\n\n[共通資料一覧](../../docs/References/README.md)\n\n'
        for index, entry in enumerate(entries, 1):
            label = todo_id(number, index)
            name = spec_filename(number, index)
            if entry.get('prepared', False):
                write(lesson/'docs'/name, f'// {label} は準備済みになりました。実装課題ではありません。\n// {entry["prepared_reason"]}\n// 現在の課題は {named_document_path(starter/"implementation-order.md").name} を参照してください。\n')
                continue
            titles=' / '.join(r['title'] for r in entry['references'])
            spec_index += f'- [{label}：{titles}]({name})\n'
            for reference in entry['references']:
                spec_index += f'  - [{reference["title"]}](../../docs/References/{reference["document"]}#{reference["section"]})\n'
            spec_doc = f'// {task_token(number, index, 1)}: ■ 仕様参照：{titles}（必読）\n\n'
            spec_doc += '// 出典一覧です。ソリューションエクスプローラーの docs/References で資料を開き、指定の節を読んでください。\n// 共通資料には他の動作の定義も含まれます。今回必要な情報を資料から探してください。\n//\n'
            for reference in entry['references']:
                spec_doc += f'// 資料: docs/References/{reference["document"]}\n// 節: {reference["title"]} (#{reference["section"]})\n//\n'
            write(lesson/'docs'/name, spec_doc)
        write(lesson/'docs/README.md', spec_index)
        hint_index = f'# Step{number:02d}：項目別ヒント一覧\n\n見出しは困っている内容だけです。本文は必要なヒント専用C#ファイルを開くまで表示しません。各ファイルはコメントと折りたたみ用のregionだけで、実行する処理はありません。タスク一覧の項目番号・サブ番号と対応します。\n\n'
        for index, entry in enumerate(entries, 1):
            label = todo_id(number, index)
            if entry.get('prepared', False):
                for hint_number in range(1, len(entry['hints']) + 1):
                    write(lesson/'hints/tasks'/hint_filename(number, index, hint_number),
                          f'// {label} は準備済みです。実装課題とヒントのタスク登録は終了しました。\n// {entry["prepared_reason"]}\n')
                continue
            hint_index += f'## {label}：{entry["member"]}\n\n'
            for hint_number, (title, body) in enumerate(zip(entry['hint_titles'], entry['hints']), 1):
                name = hint_filename(number, index, hint_number)
                token = hint_task_token(number, index, hint_number)
                hint_index += f'- [{token}：{title}]({name})\n'
                comment_body = '\n'.join('// ' + line if line else '//' for line in body.splitlines())
                hint_doc = f'// {token}: ・ ヒント：{title}\n\n#region ヒント本文\n{comment_body}\n#endregion\n'
                write(lesson/'hints/tasks'/name, hint_doc)
            hint_index += '\n'
        write(lesson/'hints/tasks/README.md', hint_index)
        write(lesson/f'Step{number:02d}-Guide.md', render_guide(
            number, lesson, entries, verification_instructions(number), source_root=ROOT))
    if options.check and changed:
        print('FAIL: generated guidance differs:\n' + '\n'.join(changed))
        return 1
    print(f'PASS: 12 stages, {sum(not e.get("prepared", False) for es in sequence.values() for e in es)} engine exercises; {len(changed)} files updated.' if not options.check
          else 'PASS: all implementation numbers and guides match the reviewed sequence.')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
