"""Verify XML contracts attach to declarations and leave implementations intact."""
import json
from pathlib import Path
import re
import unittest
import xml.etree.ElementTree as ET
from lesson_documentation import annotate_contracts, declaration_for, parameter_names
from lesson_numbering import task_token

ROOT = Path(__file__).resolve().parents[1]


def without_documentation(text):
    return re.sub(r'(?m)^[ \t]*///[^\n]*\n', '', text)


class DocumentationTests(unittest.TestCase):
    def test_all_exercise_contracts_are_valid_and_do_not_change_code(self):
        lessons = ROOT/'Lessons000_Basic'
        sequence = json.loads((lessons/'implementation-order.json').read_text(encoding='utf-8'))
        count = 0
        for stage, entries in sequence.items():
            lesson, = lessons.glob(f'KifuwarabeShogiMaple.Step{int(stage):02d}_*')
            for index, entry in enumerate(entries, 1):
                if entry.get('prepared'):
                    continue
                text = (lesson/'starter/src'/entry['file']).read_text(encoding='utf-8-sig')
                declaration, signature = declaration_for(text, task_token(int(stage), index) + ':')
                before = text[:declaration.start()].splitlines()
                lines = []
                while before and before[-1].lstrip().startswith('///'):
                    lines.insert(0, before.pop().lstrip()[3:].lstrip())
                xml = ET.fromstring('<member>' + '\n'.join(lines) + '</member>')
                self.assertIsNotNone(xml.find('summary'))
                self.assertIn('副作用', ''.join(xml.find('remarks').itertext()))
                self.assertEqual([p.get('name') for p in xml.findall('param')], parameter_names(signature, entry['member']))
                raw = without_documentation(text)
                annotated = annotate_contracts(raw, [(index, entry)], int(stage))
                self.assertEqual(without_documentation(annotated), raw)
                self.assertEqual(annotate_contracts(annotated, [(index, entry)], int(stage)), annotated)
                count += 1
        self.assertEqual(count, 57)

    def test_learner_body_and_existing_documentation_are_preserved(self):
        entry = {'member':'Run','file':'Protocol/Run.cs','references':[{'document':'USI.md','section':'u3','title':'Commands'}],
                 'documentation':{'summary':'Input < output & state.','parameters':{'words':'Input words.'},'returns':'Continue flag.','effects':'Output.'}}
        source = 'class Sample\n{\n    public bool Run(string[] words)\n    {\n        // TODO[Step01-01]-[00]: Keep my code.\n        return words.Length > 1;\n    }\n}\n'
        annotated = annotate_contracts(source, [(1,entry)], 1, preserve_existing=True)
        self.assertEqual(without_documentation(annotated),source)
        self.assertIn('&lt;',annotated)
        self.assertIn('&amp;',annotated)
        self.assertEqual(annotate_contracts(annotated,[(1,entry)],1,preserve_existing=True),annotated)


if __name__ == '__main__':
    unittest.main()
