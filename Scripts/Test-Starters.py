"""Check starter wiring without checking or overwriting a learner's method bodies."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET
from study_deployment import validate_hint_source, validate_spec_source
from lesson_documents import named_document_path

ROOT = Path(__file__).resolve().parents[1]
LESSONS = ROOT / 'Lessons000_Basic'
REFERENCE = ROOT / 'KifuwarabeShogiMaple.Reference/src'
projects = sorted(LESSONS.glob('*/*.csproj'))
assert len(projects) == 12


def compiled_files(project):
    files = []
    for item in ET.parse(project).findall('.//Compile'):
        matches = list(project.parent.glob(item.attrib['Include']))
        assert matches, (project, item.attrib)
        files.extend(path.resolve() for path in matches)
    assert len(files) == len(set(files)), ('Duplicate sources', project)
    return files


owners = {}
expected = {}
for project in projects:
    number = int(re.search(r'\.Step(\d+)_', project.stem)[1])
    expected[number] = []
    for source in compiled_files(project):
        if source.is_relative_to(REFERENCE):
            relative = source.relative_to(REFERENCE)
            owners.setdefault(relative, project.parent)
            expected[number].append(relative)

starter_projects = []
for project in projects:
    number = int(re.search(r'\.Step(\d+)_', project.stem)[1])
    starter = project.parent / 'starter'
    learner_project = starter / (project.stem + '.Starter.csproj')
    starter_projects.append(learner_project.resolve())
    actual = set(compiled_files(learner_project))
    wanted = {owners[relative] / 'starter/src' / relative for relative in expected[number]}
    wanted.add(starter / 'src/Program.cs')
    hint_files = set((project.parent / 'hints/tasks').glob('*.cs'))
    spec_files = set((project.parent / 'docs').glob('*.cs'))
    wanted.update(hint_files)
    wanted.update(spec_files)
    assert actual == {source.resolve() for source in wanted}, learner_project
    assert all(not source.is_relative_to(REFERENCE) for source in actual), learner_project
    assert all(source.is_relative_to(LESSONS) and ('starter' in source.parts or source in hint_files or source in spec_files) for source in actual)
    for source in hint_files:
        validate_hint_source(source.read_bytes())
    for source in spec_files:
        validate_spec_source(source.read_bytes())
    for document in [starter / 'README.md', project.parent / 'exercises/README.md']:
        document = named_document_path(document)
        text = document.read_text(encoding='utf-8')
        for target in re.findall(r'\]\(([^)]+)\)', text):
            if '://' in target or target.startswith('#'):
                continue
            assert (document.parent / target.partition('#')[0]).exists(), (document, target)
    if (project.parent / 'ExampleData').exists():
        assert (starter / 'ExampleData/sample-policy.json').is_file()

solution = ET.parse(ROOT / 'KifuwarabeShogiMaple.slnx')
folder = next(item for item in solution.findall('Folder')
              if item.get('Name') == '/Lessons000_Basic/Starters/')
listed = {(ROOT / entry.get('Path')).resolve() for entry in folder.findall('Project')}
assert listed == set(starter_projects)
print('PASS: 12 starters, exact source boundaries, shared learner prerequisites, no Reference source links, models and document links.')
