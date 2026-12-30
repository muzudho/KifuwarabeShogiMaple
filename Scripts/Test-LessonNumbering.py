"""Check stable IDs and text order at each digit-width boundary."""
import unittest
from contextlib import redirect_stdout
import importlib.util
import io
import json
from pathlib import Path
import tempfile
from unittest.mock import patch

from lesson_numbering import format_number, todo_id, task_token, hint_filename, spec_filename, hint_task_token
from lesson_documents import named_document_path


class NumberingTests(unittest.TestCase):
    def test_all_real_tasks_and_hints_have_unique_tokens(self):
        root=Path(__file__).resolve().parents[1]
        lessons=root/'Lessons000_Basic'
        manifest=json.loads((lessons/'implementation-order.json').read_text(encoding='utf-8'))
        tokens=[]
        for stage, entries in manifest.items():
            lesson,=lessons.glob(f'KifuwarabeShogiMaple.Step{int(stage):02d}_*')
            stage_tokens=[]
            for index, entry in enumerate(entries, 1):
                if entry.get('prepared', False):
                    source=(lesson/'starter/src'/entry['file']).read_text(encoding='utf-8-sig')
                    self.assertIn(f'準備済み[{todo_id(int(stage),index)}]', source)
                    self.assertNotIn(task_token(int(stage),index), source)
                    self.assertNotIn(f'NotImplementedException("Step{int(stage):02d}: {entry["member"]} を実装してください。")', source)
                    documents=[lesson/'docs'/spec_filename(int(stage),index)]
                    documents.extend(lesson/'hints/tasks'/hint_filename(int(stage),index,n) for n in range(1,len(entry['hints'])+1))
                    for document in documents:
                        self.assertNotIn('// TODO[',document.read_text(encoding='utf-8'))
                    continue
                self.assertTrue(entry['hints'])
                self.assertEqual(len(entry['hints']),len(entry['hint_titles']))
                source=(lesson/'starter/src'/entry['file']).read_text(encoding='utf-8-sig')
                for subtask,(body,title) in enumerate(zip(entry['hints'],entry['hint_titles']),1):
                    self.assertNotIn(body,source)
                    self.assertNotIn(title,source)
                    hint=(lesson/'hints/tasks'/hint_filename(int(stage),index,subtask)).read_text(encoding='utf-8')
                    self.assertIn(title,hint)
                    comment_body='\n'.join('// '+line if line else '//' for line in body.splitlines())
                    self.assertIn(comment_body,hint)
                    self.assertNotIn(body,named_document_path(lesson/'hints/tasks/README.md').read_text(encoding='utf-8'))
                specification=(lesson/'docs'/spec_filename(int(stage),index)).read_text(encoding='utf-8')
                for reference in entry['references']:
                    self.assertIn(reference['title'], specification)
                    self.assertIn(reference['document'], specification)
                self.assertNotIn('#region', specification)
                self.assertNotIn('resign', specification)
                self.assertNotIn('bestmove', specification)
                self.assertNotIn('戻り値', specification)
                for subtask in range(len(entry['hints'])+2):
                    token=task_token(int(stage),index,subtask)
                    target = source if subtask == 0 else specification if subtask == 1 else (lesson/'hints/tasks'/hint_filename(int(stage),index,subtask-1)).read_text(encoding='utf-8')
                    self.assertEqual(target.count(f'// {token}:'),1)
                    label='■ 実装：' if subtask == 0 else '■ 仕様参照：' if subtask == 1 else '・ ヒント：'
                    self.assertIn(f'// {token}: {label}',target)
                    if subtask >= 2:
                        self.assertEqual(target.count('// TODO['),1)
                        self.assertNotIn(entry['hints'][subtask-2],target.splitlines()[0])
                        self.assertIn('#region ヒント本文',target)
                        self.assertIn('#endregion',target)
                    stage_tokens.append(token)
            self.assertEqual(sorted(stage_tokens),stage_tokens)
            tokens.extend(stage_tokens)
        self.assertEqual(len(set(tokens)),len(tokens))

    def test_generator_handles_a_thousand_tasks(self):
        root = Path(__file__).resolve().parents[1]
        artifacts = root/'artifacts'
        artifacts.mkdir(exist_ok=True)
        spec = importlib.util.spec_from_file_location('implementation_order_test', root/'Scripts/Update-ImplementationOrder.py')
        generator = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(generator)
        with tempfile.TemporaryDirectory(prefix='numbering-', dir=artifacts) as temporary:
            generator.ROOT = Path(temporary)
            generator.LESSONS = generator.ROOT/'Lessons000_Basic'
            references=generator.LESSONS/'docs/References'
            references.mkdir(parents=True)
            (references/'Fixture.md').write_text('<a id="contract"></a>\nRequired behavior.\n',encoding='utf-8')
            sequence = {}
            for stage in range(1, 13):
                lesson = generator.LESSONS/f'KifuwarabeShogiMaple.Step{stage:02d}_Fixture'
                (lesson/'starter/src').mkdir(parents=True)
                (lesson/'exercises').mkdir()
                count = 1001 if stage == 1 else 1
                sequence[str(stage)] = [{'file': 'Tasks.cs', 'member': f'Method{i}', 'goal': 'Test task.',
                                         'hints': ['First secret answer.', 'Second secret answer.'],
                                         'references': [{'document':'Fixture.md','section':'contract','title':'Contract'}],
                                         'hint_titles': ['If the tools are unclear.', 'If the flow is unclear.']}
                                        for i in range(1, count+1)]
                text = ''.join(f'// TODO: stub\nthrow new System.NotImplementedException("Step{stage:02d}: Method{i} を実装してください。");\n'
                               for i in range(1, count+1))
                (lesson/'starter/src/Tasks.cs').write_text(text, encoding='utf-8')
                for p in [lesson/'README.md', lesson/'starter/README.md', lesson/'exercises/README.md']:
                    p = named_document_path(p)
                    p.write_text('# Fixture\n', encoding='utf-8')
            (generator.LESSONS/'implementation-order.json').write_text(json.dumps(sequence), encoding='utf-8')
            with patch('sys.argv', ['Update-ImplementationOrder.py']), redirect_stdout(io.StringIO()):
                self.assertEqual(generator.main(), 0)
            first = generator.LESSONS/'KifuwarabeShogiMaple.Step01_Fixture/starter'
            source = (first/'src/Tasks.cs').read_text(encoding='utf-8')
            guide = named_document_path(first/'implementation-order.md').read_text(encoding='utf-8')
            self.assertNotIn('First secret answer.',source)
            self.assertNotIn('Second secret answer.',source)
            self.assertNotIn('First secret answer.',guide)
            self.assertIn('First secret answer.',(first.parent/'hints/tasks/Step01-HH100-Hint01.cs').read_text(encoding='utf-8'))
            for label in ['Step01-99', 'Step01-HH100', 'Step01-HH999', 'Step01-HHH1000']:
                for subtask in ['00', '01', '02', '03']:
                    target = source if subtask == '00' else (first.parent/'docs'/f'{label}-Spec.cs').read_text(encoding='utf-8') if subtask == '01' else (first.parent/'hints/tasks'/f'{label}-Hint{int(subtask)-1:02d}.cs').read_text(encoding='utf-8')
                    self.assertEqual(target.count(f'TODO[{label}]-[{subtask}]:'), 1)
                self.assertIn(f'**{label}**', guide)
            with patch('sys.argv', ['Update-ImplementationOrder.py', '--check']), redirect_stdout(io.StringIO()):
                self.assertEqual(generator.main(), 0)

    def test_existing_numbers_do_not_change(self):
        self.assertEqual([format_number(n) for n in range(1, 100)],
                         [f'{n:02d}' for n in range(1, 100)])
        self.assertEqual(todo_id(1, 1), 'Step01-01')

    def test_boundary_examples(self):
        numbers = [98, 99, 100, 101, 998, 999, 1000, 1001, 9999, 10000]
        labels = [format_number(n) for n in numbers]
        self.assertEqual(labels, ['98', '99', 'HH100', 'HH101', 'HH998', 'HH999',
                                  'HHH1000', 'HHH1001', 'HHH9999', 'HHHH10000'])
        self.assertEqual(sorted(labels), labels)

    def test_no_collisions_or_order_reversal(self):
        labels = [format_number(n) for n in range(1, 20001)]
        self.assertEqual(len(set(labels)), len(labels))
        self.assertEqual(sorted(labels), labels)

    def test_larger_boundaries(self):
        for digits in range(2, 13):
            with self.subTest(digits=digits):
                labels = [format_number(n) for n in [10**digits-1, 10**digits, 10**digits+1]]
                self.assertEqual(sorted(labels), labels)

    def test_complete_ids_sort_in_stage_then_task_order(self):
        numbers = [1, 9, 10, 98, 99, 100, 101, 999, 1000, 1001]
        ids = [todo_id(stage, task) for stage in numbers for task in numbers]
        self.assertEqual(sorted(ids), ids)
        self.assertEqual(todo_id(1, 100), 'Step01-HH100')

    def test_invalid_numbers_are_rejected(self):
        for value in [0, -1, True, False, 1.5, '100', None]:
            with self.subTest(value=value), self.assertRaises(ValueError):
                format_number(value)

    def test_subtasks_sort_with_their_parent(self):
        pairs = [(item, subtask) for item in [1, 2, 99, 100, 999, 1000]
                 for subtask in [0, 1, 2, 99, 100, 999, 1000]]
        tokens = [task_token(1, item, subtask) for item, subtask in pairs]
        self.assertEqual(sorted(tokens), tokens)
        self.assertEqual(task_token(1, 1), 'TODO[Step01-01]-[00]')
        self.assertEqual(task_token(1, 1, 1), 'TODO[Step01-01]-[01]')
        self.assertEqual(task_token(1, 1, 100), 'TODO[Step01-01]-[HH100]')

    def test_invalid_subtasks_are_rejected(self):
        for value in [-1, True, False, 1.5, '0', None]:
            with self.subTest(value=value), self.assertRaises(ValueError):
                task_token(1, 1, value)

    def test_hint_names_use_the_same_numbering(self):
        self.assertEqual(hint_filename(1,1,1),'Step01-01-Hint01.cs')
        self.assertEqual(hint_filename(1,100,100),'Step01-HH100-HintHH100.cs')
        self.assertEqual(spec_filename(1,100),'Step01-HH100-Spec.cs')
        self.assertEqual(hint_task_token(1,1,1),'TODO[Step01-01]-[02]')
        self.assertEqual(hint_task_token(1,1,99),'TODO[Step01-01]-[HH100]')


if __name__ == '__main__':
    unittest.main()
