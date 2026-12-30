"""Check that partial SFEN exercises do not require later piece support."""
import unittest
from pathlib import Path
import importlib.util
path=Path(__file__).resolve().parents[1]/'Advanced/SfenParser/tools/growth_stage_checks.py'
spec=importlib.util.spec_from_file_location('advanced_parser_checks',path)
checks=importlib.util.module_from_spec(spec);spec.loader.exec_module(checks)
check_sfen_exercise=checks.check_sfen_exercise


def runner(level, *, accept_bad=False):
    def run(*args, ok=True):
        board=[]
        try:
            if args[0]=='--lesson-exercise':
                if args[1]=='1':
                    if args[2] not in '123456789':raise ValueError()
                    if not ok:raise AssertionError('Invalid digit accepted')
                    return args[2]+'\n'
                if level<2:raise AssertionError('Rank reader is unfinished')
                placement='9/9/9/9/'+args[2]+'/9/9/9/9'
            else:
                if level<3:raise AssertionError('Full reader is unfinished')
                placement=args[0]
            rows=placement.split('/')
            if len(rows)!=9:raise ValueError()
            for row in rows:
                cells=[];offset=0
                while offset<len(row):
                    ch=row[offset];offset+=1
                    if ch in '123456789':cells+=['.']*int(ch)
                    elif ch in 'Kk':cells.append(ch)
                    elif ch=='+':
                        if level<5:raise AssertionError('Later exercise was called')
                        if offset==len(row) or row[offset] not in 'PLNSBRplnsbr':raise ValueError()
                        cells.append('+'+row[offset]);offset+=1
                    elif ch in 'PLNSGBRplnsgbr':
                        if level<4:raise AssertionError('Later exercise was called')
                        cells.append(ch)
                    else:raise ValueError()
                if len(cells)!=9:raise ValueError()
                board.append(cells)
        except ValueError:
            if accept_bad:raise AssertionError('Invalid input accepted with a successful exit')
            if ok:raise AssertionError('Valid input rejected')
            return ''
        if not ok:raise AssertionError('Invalid input accepted')
        return '9 8 7 6 5 4 3 2 1\n'+'\n'.join(chr(97+i)+' '+' '.join(row) for i,row in enumerate(board))
    return run


class SfenExercises(unittest.TestCase):
    def test_each_question_allows_later_questions_to_be_unfinished(self):
        for level in [1,2,3,4,5]:
            with self.subTest(level=level):check_sfen_exercise(level,runner(level))

    def test_invalid_input_must_be_rejected(self):
        with self.assertRaises(AssertionError):check_sfen_exercise(1,runner(1,accept_bad=True))

    def test_all_pieces_cannot_pass_with_only_kings(self):
        with self.assertRaises(AssertionError):check_sfen_exercise(4,runner(3))

    def test_promoted_pieces_cannot_pass_without_promotion(self):
        with self.assertRaises(AssertionError):check_sfen_exercise(5,runner(4))


if __name__=='__main__':unittest.main()
