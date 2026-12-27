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
    dll = ROOT / 'Lessons000_Basic' / name / 'bin/Release/net8.0' / (assembly + '.dll')
    result = subprocess.run(['dotnet', str(dll), *args], input=input,
                            capture_output=True, text=True, encoding='utf-8', timeout=15)
    assert (result.returncode == 0) == ok, (stage, result.stderr)
    return result.stdout


from growth_stage_checks import check_stage

for number in range(1, 12):
    name = next(key for key, project in PROJECTS.items() if f".Step{number:02d}_" in project)
    check_stage(number, lambda *args, **kwargs: run(name, *args, **kwargs))

current = run('', input='usi\nisready\nquit\n')
assert 'usiok\n' in current and 'readyok\n' in current, current


# A runnable step must not compile sources from a later growth stage.
solution = ET.parse(ROOT / 'KifuwarabeShogiMaple.slnx')
reference = solution.find('Project')
assert reference is not None and reference.attrib['Path'] == 'KifuwarabeShogiMaple.Reference/KifuwarabeShogiMaple.Reference.csproj'
folder = solution.find('Folder')
assert folder is not None and folder.attrib['Name'] == '/Lessons000_Basic/'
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
