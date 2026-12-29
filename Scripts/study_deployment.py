"""Incremental deployment: one learner src, multiple study views."""
from dataclasses import dataclass, field
import hashlib
import json
import os
from pathlib import Path
import re
import tempfile
import textwrap
import uuid
import xml.etree.ElementTree as ET
from lesson_text import platform_text
from lesson_configuration import ExportError, validate_project_name
from lesson_documents import named_document_path, rewrite_document_links, guide_component
from lesson_guide import render_guide

ROOT = Path(__file__).resolve().parents[1]
LESSONS = ROOT / 'Lessons000_Basic'
STATE = Path('studies/.starter-deployment.json')
LOCK = '.starter-deploy.lock'


@dataclass
class Plan:
    destination: Path
    files: dict
    origins: dict
    expected: dict
    kept: list
    project_name: str
    step: int
    active_step: int
    reused: int
    initial_exists: bool
    allow_existing_root: bool = False
    renames: dict = field(default_factory=dict)
    removals: dict = field(default_factory=dict)
    empty_directories: list = field(default_factory=list)


def digest(data):
    return hashlib.sha256(data).hexdigest()


def exists(path):
    return os.path.lexists(path)


def check_plain_path(path):
    for part in [path, *path.parents]:
        if part.is_symlink() or (hasattr(part, 'is_junction') and part.is_junction()):
            raise ExportError(f'リンクやジャンクションを含むパスは使用できません: {part}')


def destination_path(value):
    path = Path(os.path.abspath(value))
    check_plain_path(path)
    if exists(path) and not path.is_dir():
        raise ExportError(f'コピー先はフォルダーではありません: {path}')
    parent = path if path.exists() else path.parent
    while not parent.exists():
        ancestor = parent.parent
        if ancestor == parent:
            raise ExportError(f'コピー先のドライブまたは親フォルダーが見つかりません: {path}')
        parent = ancestor
    if not parent.is_dir() or not os.access(parent, os.W_OK):
        raise ExportError(f'コピー先へ書き込めません: {parent}')
    return path


def read_source(path):
    check_plain_path(path)
    if not path.is_file():
        raise ExportError(f'必要なファイルが見つかりません: {path}')
    return path.read_bytes()


def validate_hint_source(data):
    """Hint files can contribute task comments, never executable code or directives."""
    depth = 0
    for line in data.decode('utf-8-sig').splitlines():
        value = line.strip()
        if not value or value.startswith('//'):
            continue
        if value == '#region ヒント本文':
            depth += 1
        elif value == '#endregion' and depth:
            depth -= 1
        else:
            raise ExportError('ヒント専用C#にはコメントとヒント本文のregionだけを置けます。')
    if depth:
        raise ExportError('ヒント専用C#のregionが閉じていません。')


def validate_spec_source(data):
    for line in data.decode('utf-8-sig').splitlines():
        value = line.strip()
        if value and not value.startswith('//'):
            raise ExportError('必読の仕様専用C#には、折りたたまないコメントだけを置けます。')


def safe_relative(value):
    path = Path(value)
    if path.is_absolute() or not path.parts or '..' in path.parts or ':' in str(path):
        raise ExportError(f'不正な相対パス: {value}')
    return path


def source_relative(path, lessons):
    if not path.is_relative_to(lessons):
        raise ExportError(f'レッスン外のソースは書き出せません: {path}')
    for parent in path.parents:
        if parent.name == 'src' and parent.parent.name == 'starter':
            return path.relative_to(parent)
    raise ExportError(f'starter/src 以外のソースです: {path}')


def xml_bytes(element):
    ET.indent(element, space='  ')
    return platform_text(ET.tostring(element, encoding='utf-8') + b'\n', 'project.csproj')


def verification_instructions(step, *, directory=None, project=None, target=None, checker='studies/tools/Check-Exercise.py', source_starter=False):
    project = project or f'studies/Step{step:02d}/Step{step:02d}.csproj'
    target = target or f'studies/Step{step:02d}/bin/Release/net8.0/KifuwarabeStudy.Step{step:02d}.dll'
    cd = "Set-Location -LiteralPath '" + ROOT.as_posix().replace("'", "''") + "'\n"
    if source_starter:
        preparation = '2. PowerShellまたはVisual Studioのターミナルで、配布元リポジトリーのルートへ移動します。\n3. ビルドに成功してから、判定コマンドを実行します。'
        commands = f'```powershell\n{cd}dotnet build {project} -c Release\n```\n\n```powershell\npython {checker} --step {step} --target {target}\n```'
    else:
        preparation = '2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。\n3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。'
        commands = f'```powershell\n{cd}python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step {step}\n```\n\n設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。\n\nDLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。'
    return f'''## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
{preparation}

{commands}

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step{step:02d}: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step{step:02d}: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step{step:02d}: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

'''


def make_solution_plan(step, solution_directory, project_name, previous=(), lessons=None, refresh=False):
    """Stage project files and a lossless registration in the solution folder."""
    validate_project_name(project_name)
    root = destination_path(solution_directory)
    check_plain_path(root / LOCK)
    if exists(root / LOCK):
        raise ExportError('ソリューションフォルダーで別のデプロイが実行中です。')
    candidates = sorted(root.glob('*.slnx')) if root.exists() else []
    legacy = list(root.glob('*.sln')) if root.exists() else []
    preferred = root / (project_name + '.slnx')
    if preferred in candidates:
        solution_path = preferred
    elif len(candidates) == 1 and not legacy:
        solution_path = candidates[0]
    elif candidates or legacy:
        raise ExportError('登録先ソリューションを１つに特定できません。.slnxを１つにするか、プロジェクト名と同名の.slnxを用意してください。.sln形式への自動登録は未対応です。')
    else:
        solution_path = preferred
    before = read_source(solution_path) if exists(solution_path) else None
    if before is None:
        solution = ET.Element('Solution')
    else:
        parser = ET.XMLParser(target=ET.TreeBuilder(insert_comments=True, insert_pis=True))
        solution = ET.fromstring(before, parser=parser)
        if solution.tag != 'Solution':
            raise ExportError('登録先はSolutionをルートとする.slnxである必要があります。')
    project = make_plan(step, root / project_name, previous, lessons,
                        project_name=project_name, emit_solution=False, refresh=refresh)
    prefix = Path(project_name)
    files = {prefix / p: data for p, data in project.files.items()}
    expected = {prefix / p: data for p, data in project.expected.items()}
    origins = {prefix / p: text for p, text in project.origins.items()}
    kept = [prefix / p for p in project.kept]
    renames = {prefix / old: prefix / new for old, new in project.renames.items()}
    removals = {prefix / path: reason for path, reason in project.removals.items()}
    empty_directories = [prefix / path for path in project.empty_directories]
    changed = before is None

    def normalized(value):
        return value.replace('\\', '/').casefold().removeprefix('./')

    def register(parent, tag, path):
        nonlocal changed
        path = named_document_path(path).as_posix()
        if any(normalized(e.get('Path', '')) == normalized(path) for e in solution.iter(tag)):
            return
        ET.SubElement(parent, tag, Path=path)
        changed = True

    for parent in solution.iter():
        for entry in list(parent):
            if entry.tag != 'File':continue
            old = entry.get('Path', '').replace('\\', '/')
            if old.startswith(project_name + '/studies/'):
                new = named_document_path(old).as_posix()
                if new != old:
                    if any(e is not entry and normalized(e.get('Path','')) == normalized(new) for e in solution.iter('File')):
                        parent.remove(entry)
                    else:
                        entry.set('Path', new)
                    changed = True
    register(solution, 'Project', f'{project_name}/{project.project_name}')
    # Keep existing projects, configurations, solution items, and comments.
    folder_name = f'/{project_name} studies/'
    folder = next((e for e in solution.findall('Folder') if e.get('Name') == folder_name), None)
    if folder is None:
        folder = ET.SubElement(solution, 'Folder', Name=folder_name)
        changed = True
    register(folder, 'File', f'{project_name}/studies/README.md')
    state = json.loads(project.files.get(STATE, project.expected[STATE]))
    for number in state['steps']:
        register(folder, 'File', f'{project_name}/studies/Step{number:02d}/README.md')
        order_path = f'{project_name}/studies/Step{number:02d}/implementation-order.md'
        if named_document_path(order_path) in expected:
            register(folder, 'File', order_path)
        register(folder, 'Project', f'{project_name}/studies/Step{number:02d}/Step{number:02d}.csproj')
    relative = solution_path.relative_to(root)
    expected[relative] = before
    if changed:
        # Write solution registration after project files and the deployment manifest.
        files[relative] = xml_bytes(solution)
        origins[relative] = '既存の登録を保持して本体と復習用プロジェクトを登録'
    else:
        kept.append(relative)
    return Plan(root, files, origins, expected, kept,
                f'{project_name}/{project.project_name}', step, project.active_step,
                project.reused, root.exists(), allow_existing_root=True, renames=renames,
                removals=removals, empty_directories=empty_directories)


def study_entry(program):
    lines = program.decode('utf-8-sig').splitlines()
    imports = []
    while lines and (not lines[0].strip() or re.fullmatch(r'using\s+[^;]+;', lines[0].strip())):
        line = lines.pop(0)
        if line.strip():
            imports.append(line)
    body = textwrap.indent('\n'.join(lines), '        ')
    return ('\n'.join(imports) + '\n\ninternal static class StudyEntry\n{\n'
            '    public static void Run(string[] args)\n    {\n' + body + '\n    }\n}\n').encode('utf-8')


def make_plan(step, destination, previous=(), lessons=None, project_name='KifuwarabePractice', emit_solution=True, refresh=False):
    validate_project_name(project_name)
    lessons = Path(lessons or LESSONS).resolve()
    target = destination_path(destination)
    if target.is_relative_to(lessons) or target.is_relative_to(ROOT / 'KifuwarabeShogiMaple.Reference'):
        raise ExportError('レッスンやReferenceの中へはデプロイできません。作業用の場所を指定してください。')
    initial_exists = target.exists()
    state_path = target / STATE
    expected, records, steps = {}, {}, []
    if exists(state_path):
        state_data = read_source(state_path)
        try:
            state = json.loads(state_data)
            if type(state['version']) is not int or state['version'] != 1:
                raise ValueError('version')
            records, steps = state['files'], state['steps']
            if state.get('project_name', 'KifuwarabePractice') != project_name:
                raise ExportError('管理情報のプロジェクト名と指定が異なります。')
            if not isinstance(records, dict) or not isinstance(steps, list) or any(type(n) is not int or not 1 <= n <= 12 for n in steps):
                raise ValueError('state')
        except (KeyError, ValueError, TypeError) as error:
            raise ExportError('デプロイ管理ファイルを読めません。内容を確認してください。') from error
        expected[STATE] = state_data
        canonical = set()
        for name, record in records.items():
            relative = safe_relative(name)
            if relative.as_posix().casefold() in canonical or relative == STATE:
                raise ExportError('デプロイ管理ファイルに重複したパスがあります。')
            canonical.add(relative.as_posix().casefold())
            checksum = record.get('sha256') if isinstance(record, dict) else None
            if not isinstance(record, dict) or record.get('mode') not in ('managed', 'preserve') or not isinstance(checksum, str) or not re.fullmatch(r'[0-9a-f]{64}', checksum):
                raise ExportError(f'不正な管理情報です: {name}')
            current = read_source(target / relative)
            expected[relative] = current
            if record['mode'] == 'managed' and digest(current) != record['sha256']:
                raise ExportError(f'ツールの管理ファイルが手で変更されています。上書きせず中止します: {relative}')
    elif initial_exists and any(target.iterdir()):
        raise ExportError('この場所はデプロイ管理下ではありません。既存プロジェクトへ自動で混ぜず中止します。新しい作業先を選び、必要なら --previous で今の src を引き継いでください。')
    if exists(target / LOCK):
        raise ExportError('同じ作業先で別のデプロイが実行中です。ロックが残っている場合は実行状況を確認してください。')
    projects = sorted(lessons.glob(f'KifuwarabeShogiMaple.Step{step:02d}_*/starter/*.csproj'))
    if len(projects) != 1:
        raise ExportError(f'Step{step:02d}のstarterを１つに特定できません。')
    project = projects[0]
    starter = project.parent
    tree = ET.fromstring(read_source(project))
    for dependency in ['Import', 'ProjectReference', 'PackageReference', 'Reference', 'Target', 'UsingTask']:
        if tree.find(f'.//{dependency}') is not None:
            raise ExportError(f'書き出し未対応の指定があります: {dependency}')
    previous_roots = []
    for value in previous:
        folder = Path(os.path.abspath(value))
        check_plain_path(folder)
        if not (folder / 'src').is_dir():
            raise ExportError(f'前の作業フォルダーに src がありません: {folder}')
        previous_roots.append(folder)
    writes, origins, kept, additions = {}, {}, [], set()
    renames, virtual_files = {}, {}
    removals, empty_directories, consolidated_guides, guide_notes = {}, [], set(), {}
    # Migrate only recorded documents. Untracked collisions are never overwritten.
    for old_name in list(records):
        old = Path(old_name)
        if guide_component(old):continue
        new = named_document_path(old)
        current = expected[old]
        rewritten = rewrite_document_links(current, old) if old.suffix.lower() == '.md' else current
        migrated = platform_text(rewritten, new) if rewritten != current else current
        if new == old and migrated == current:
            continue
        if new != old and (any(name.casefold() == new.as_posix().casefold() for name in records) or exists(target / new)):
            raise ExportError(f'文書の変更先が既に存在します。上書きしません: {new}')
        record = records.pop(old_name)
        if digest(current) == record['sha256']:
            record = {**record, 'sha256': digest(migrated)}
        records[new.as_posix()] = record
        if new != old:
            expected[new] = None
            renames[old] = new
        virtual_files[new] = migrated
        if migrated != current:
            writes[new], origins[new] = migrated, '名前変更に合わせて文書リンクを更新'

    for old_name in list(records):
        old = Path(old_name)
        if not guide_component(old):continue
        guide = named_document_path(old)
        if guide != Path(f'studies/Step{step:02d}/Step{step:02d}-Guide.md'):continue
        if guide.as_posix() not in records:
            raise ExportError(f'統合先Guideが管理情報にありません: {guide}')
        if guide not in consolidated_guides:
            original = virtual_files.get(guide, expected.get(guide))
            if original is not None and digest(original) != records[guide.as_posix()]['sha256']:
                guide_notes.setdefault(guide, []).append(('旧Guideの追記を含む内容', original))
        current = expected[old]
        if digest(current) != records[old_name]['sha256']:
            guide_notes.setdefault(guide, []).append((old.name, rewrite_document_links(current, old)))
        removals[old] = '内容をGuideへ統合済み'
        records.pop(old_name)
        consolidated_guides.add(guide)
        if old.parent.name == 'exercises':empty_directories.append(old.parent)

    def add(relative, data, origin, mode='preserve', imported=False):
        relative = safe_relative(relative)
        data = rewrite_document_links(data, relative)
        if relative.suffix == '.slnx':
            solution_xml = ET.fromstring(data)
            for item in solution_xml.iter('File'):
                if item.get('Path'):
                    item.set('Path', named_document_path(item.get('Path')).as_posix())
            data = xml_bytes(solution_xml)
        relative = named_document_path(relative)
        if not imported:
            data = platform_text(data, relative)
        key = relative.as_posix()
        folded = key.casefold()
        if folded in additions:
            raise ExportError(f'コピー先が重複しています: {relative}')
        additions.add(folded)
        actual_key = next((name for name in records if name.casefold() == folded), key)
        if actual_key != key:
            raise ExportError(f'ファイル名の大文字小文字が既存ファイルと異なります: {relative}')
        path = target / relative
        check_plain_path(path)
        current = virtual_files[relative] if relative in virtual_files else (read_source(path) if exists(path) else None)
        expected.setdefault(relative, current)
        old = records.get(key)
        template_data = data
        if relative in guide_notes:
            data += b'\r\n\r\n' if os.linesep == '\r\n' else b'\n\n'
            for title, note in guide_notes[relative]:
                data += platform_text(('\n\n## 引き継いだ記録：'+title+'\n\n').encode('utf-8')+note, relative)
        if old is not None and old['mode'] != mode:
            raise ExportError(f'ファイルの管理区分が異なります: {relative}')
        if old is not None and mode == 'preserve':
            if imported and current != data:
                raise ExportError(f'既存の実装と --previous の内容が異なります。上書きしません: {relative}')
            if relative not in consolidated_guides and (not refresh or digest(current) != old['sha256']):
                kept.append(relative)
                return
        if old is None and current is not None and current != data:
            raise ExportError(f'同じ場所に別の内容のファイルがあります。上書きせず中止します: {relative}')
        if current != data:
            writes[relative], origins[relative] = data, origin
        else:
            kept.append(relative)
        records[key] = {'mode': mode, 'sha256': digest(template_data if relative in guide_notes else data)}

    required = []
    hint_sources = []
    spec_sources = []
    reused = 0
    program = None
    for item in tree.findall('.//Compile'):
        include = item.get('Include', '')
        if not include or '$(' in include or ';' in include:
            raise ExportError(f'未対応のCompile指定: {include}')
        matches = sorted(starter.glob(include))
        if not matches:
            raise ExportError(f'必要なソースが見つかりません: {include}')
        for source in matches:
            check_plain_path(source)
            source = source.resolve()
            is_hint = item.findtext('LessonHint') == 'true'
            is_spec = item.findtext('LessonSpec') == 'true'
            if is_hint and is_spec:
                raise ExportError('同じCompile項目を仕様とヒントの両方にはできません。')
            if is_spec:
                if source.parent != (starter.parent / 'docs').resolve() or source.suffix != '.cs':
                    raise ExportError(f'仕様専用C#の場所が不正です: {source}')
                validate_spec_source(read_source(source))
                spec_sources.append(source)
                continue
            if is_hint:
                if source.parent != (starter.parent / 'hints/tasks').resolve() or source.suffix != '.cs':
                    raise ExportError(f'ヒント専用C#の場所が不正です: {source}')
                validate_hint_source(read_source(source))
                hint_sources.append(source)
                continue
            relative = source_relative(source, lessons)
            if relative == Path('Program.cs'):
                if program is not None:
                    raise ExportError('Program.cs が重複しています。')
                program = read_source(source)
                continue
            data, selected = read_source(source), source
            candidates = [(folder / 'src' / relative) for folder in previous_roots if exists(folder / 'src' / relative)]
            contents = [read_source(path) for path in candidates]
            if contents:
                if any(content != contents[0] for content in contents[1:]):
                    raise ExportError(f'前の作業場所どうしで内容が異なります: src/{relative}')
                data, selected = contents[0], candidates[0]
                reused += 1
            add(Path('src') / relative, data, str(selected), imported=bool(candidates))
            required.append(relative)
    if program is None:
        raise ExportError('この段階の Program.cs がありません。')
    add('src/Program.cs', b'// Shared application entry; each study supplies its own StudyEntry.\nStudyEntry.Run(args);\n', '共通の起動入口', 'managed')
    study = Path(f'studies/Step{step:02d}')
    add(study / 'Entry.cs', study_entry(program), 'この段階の入力・表示の入口')
    study_project = ET.Element('Project', Sdk='Microsoft.NET.Sdk')
    props = ET.SubElement(study_project, 'PropertyGroup')
    for name in ['TargetFramework', 'ImplicitUsings', 'Nullable', 'NoWarn']:
        original = tree.find(f'.//PropertyGroup/{name}')
        if original is not None:
            ET.SubElement(props, name).text = original.text
    ET.SubElement(props, 'OutputType').text = 'Exe'
    ET.SubElement(props, 'AssemblyName').text = f'KifuwarabeStudy.Step{step:02d}'
    ET.SubElement(props, 'EnableDefaultCompileItems').text = 'false'
    items = ET.SubElement(study_project, 'ItemGroup')
    ET.SubElement(items, 'Compile', Include='Entry.cs')
    for relative in [Path('Program.cs'), *required]:
        ET.SubElement(items, 'Compile', Include='../../src/' + relative.as_posix(), Link='src/' + relative.as_posix())
    if hint_sources:
        ET.SubElement(items, 'Compile', Include='hints/tasks/*.cs')
        for source in hint_sources:
            add(study / 'hints/tasks' / source.name, read_source(source), 'コメントだけのヒント専用C#')
    if spec_sources:
        spec_folder = Path(f'studies/docs/Step{step:02d}')
        ET.SubElement(items, 'Compile', Include=f'../docs/Step{step:02d}/*.cs', Link='docs/%(Filename)%(Extension)')
        for source in spec_sources:
            add(spec_folder / source.name, read_source(source), '必読の仕様専用C#')
        for source in sorted((starter.parent / 'docs').glob('*.md')):
            add(spec_folder / source.name, read_source(source), '仕様書の案内・プロトコル定義')
        reference_sources = sorted((lessons / 'docs/References').glob('*.md'))
        for source in reference_sources:
            add(Path('studies/docs/References') / source.name, read_source(source), '課題から独立した共通の参照資料')
        if reference_sources:
            ET.SubElement(items, 'None', Include='../docs/References/*.md', Link='docs/References/%(Filename)%(Extension)')
        spec_steps = sorted({name.split('/')[2] for name in records if name.startswith('studies/docs/Step')})
        spec_index = '# 仕様の参照先一覧（実装前に必ず読む）\n\nタスク一覧のサブ番号[01]は出典一覧です。読む資料と節を確認してから、共通資料を開いてください。\n\n'
        if reference_sources:
            spec_index += '[共通の参照資料](References/README.md)\n\n'
        spec_index += '\n'.join(f'- [{name}]({name}/README.md)' for name in spec_steps) + '\n'
        add('studies/docs/README.md', spec_index.encode('utf-8'), '必読仕様の段階別一覧', 'managed')
    data_folder = starter / 'ExampleData'
    if data_folder.exists():
        for source in sorted(data_folder.rglob('*')):
            check_plain_path(source)
            if source.is_file():
                relative = source.relative_to(starter)
                add(relative, read_source(source), str(source))
                ET.SubElement(items, 'None', Include='../../' + relative.as_posix(), Link=relative.as_posix(), TargetPath=relative.as_posix(), CopyToOutputDirectory='PreserveNewest')
    add(study / f'Step{step:02d}.csproj', xml_bytes(study_project), '必要な共通srcだけをリンクする復習用プロジェクト')
    for section in ['hints']:
        for source in sorted((starter.parent / section).rglob('*.md')):
            text = read_source(source).decode('utf-8-sig')
            def absolute_link(match):
                link = match.group(1)
                if '://' in link or link.startswith('#'):
                    return match.group(0)
                path, marker, fragment = link.partition('#')
                resolved = (source.parent / path).resolve()
                if resolved.is_relative_to(starter.parent / 'docs'):
                    document_target = study / section / source.relative_to(starter.parent / section)
                    deployed_spec = Path(f'studies/docs/Step{step:02d}') / resolved.relative_to(starter.parent / 'docs')
                    return '](' + Path(os.path.relpath(deployed_spec, document_target.parent)).as_posix() + (marker + fragment if marker else '') + ')'
                if any(resolved.is_relative_to(starter.parent / section) for section in ['exercises', 'hints']):
                    return match.group(0)
                return '](' + resolved.as_posix() + (marker + fragment if marker else '') + ')'
            text = re.sub(r'\]\(([^)]+)\)', absolute_link, text)
            add(study / section / source.relative_to(starter.parent / section), text.encode('utf-8'), '問題文・ヒントの手元用コピー')
    for name in ['Check-Exercise.py', 'growth_stage_checks.py', 'Test-Usi.py',
                 'lesson_workspace.py', 'lesson_configuration.py', 'lesson_check_workspace.py']:
        add(Path('studies/tools') / name, read_source(ROOT / 'Scripts' / name), '手元で使う動作確認ツール')
    body = f'''# Step{step:02d}：共通srcで復習する

[問題文](exercises/README.md) ・ [ヒント](hints/README.md) ・ [学習一覧](../README.md)

[実装し終わったら：ビルドして合否を確認する](#実装後の判定)

## タスク一覧から実装箇所へ移動する

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。「実装する順番」に表示されている課題の順に進めてください。

1. Visual Studioの **［表示］→［タスク一覧］** を開きます。標準のショートカットは **Ctrl+\\ を押してから T** です。
2. 表示対象を選ぶ欄があれば **［コメント］** を選び、**［説明］列を昇順**に並べます。
3. タスク一覧の検索欄に **`Step{step:02d}-`** と入力し、この段階のTODOに絞ります。
4. 項目番号は `Step{step:02d}-01` のまま、`[00]` が実装、`[01]` が必読の仕様、`[02]` 以降が任意のヒントです。項目を選んだら、コードを書く前に必ず `[01]` の仕様を開いてください。

本体は **■ 実装：**、出典一覧は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

タスク一覧の仕様参照をダブルクリックすると、読む資料・節の出典一覧が開きます。そこには課題の答えを抜き出しません。ソリューションエクスプローラーの **docs/References** から共通資料を開いて、指定された節を読んでください。[この段階の参照先一覧](../docs/Step{step:02d}/README.md)・[共通資料](../docs/References/README.md)からも開けます。

ヒント行は困り事の見出しだけです。ダブルクリックすると、対応するヒント専用のC#ファイルが開きます。実装ファイルにはヒント本文を置きません。本文は `#region ヒント本文` の中にあり、折りたたまれている場合は必要なときに展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](hints/tasks/README.md) からも開けます。

「現在のプロジェクト」だけでは、リンクされた前段階のTODOも含まれるため、段階番号で絞ります。検索欄が見当たらない場合も、説明列を番号順に並べて `Step{step:02d}-` のまとまりから進められます。番号ごとの作業内容は「実装する順番」で確認できます。

番号は `01`～`99`、`HH100`～`HH999`、`HHH1000`～`HHH9999` と続けます。３桁以上では数字の桁数より１個少ないHを付け、Hと数字の間は区切りません。既存の番号を振り直さず、文字コード順でもこの順番になります。これは本教材での約束です。VS2026の説明列が使う比較方式は実画面では未確認です。

TODOを残しておけば、実装して行が増えてもタスク一覧から移動できます。完了した項目を一覧から外したい場合は、同じ項目番号の本体・ヒントのコメントの先頭の `TODO` を `完了` などへ変更します。コードの実装内容は変える必要がありません。

**タスク一覧に表示されないときは、ソースを保存し、取り組んでいるレッスンのプロジェクトを一度ビルドしてください。** ビルド後に少し待ってから、タスク一覧を確認します。それでも見つからない場合は、検索欄の段階番号や表示範囲、［コメント］の選択を確認してください。

[タスク一覧の公式説明](https://learn.microsoft.com/en-us/visualstudio/ide/using-the-task-list)（検索欄とその表示位置は、このPCのVS2026では未確認です）。拡張機能や移動スクリプトは不要です。

## ソースと復習用プロジェクト

実装の実体はプロジェクト直下の `src/` にあります。このフォルダーの `Step{step:02d}.csproj` は、その段階に必要なsrcだけをリンクしています。`Entry.cs` はこの段階の入力と結果表示の入口です。リンクから編集した内容は共通srcにも反映されます。

実装が終わったら、[実装後の判定](#実装後の判定)でビルドと自動チェックを行います。

過去のコードの保存ではなく、今のsrcをこの段階の部品だけで動かす仕組みです。コピー内の資料リンクや事前準備コマンドは配布元リポジトリーを参照します。次の段階も同じ作業用ルートへデプロイしてください。

## この段階で使う共通ソース

'''
    sequence_path = lessons/'implementation-order.json'
    content_path = lessons/'lesson-content.json'
    if sequence_path.is_file() and content_path.is_file():
        entries = json.loads(read_source(sequence_path))[str(step)]
        body = render_guide(step, starter.parent, entries, verification_instructions(step),
                            deployed=True, source_root=ROOT)
    else:
        guide_source = named_document_path(starter.parent/'README.md')
        if guide_source.is_file():
            body = read_source(guide_source).decode('utf-8-sig')
            body = body.replace('](starter/src/', '](../../src/').replace('](src/', '](../../src/')
            body = body.replace('](docs/', f'](../docs/Step{step:02d}/')
    body += '\n'.join(f'- [{p.as_posix()}](../../src/{p.as_posix()})' for p in required) + '\n'
    add(study / 'README.md', body.encode('utf-8'), '復習用の案内')
    steps = sorted(set(steps + [step]))
    active = max(steps)
    active_props = ET.Element('Project')
    ET.SubElement(ET.SubElement(active_props, 'PropertyGroup'), 'StudyEntryPath').text = f'studies/Step{active:02d}/Entry.cs'
    add('studies/Active.props', xml_bytes(active_props), '通常起動する最新の段階', 'managed')
    root_project = ET.Element('Project', Sdk='Microsoft.NET.Sdk')
    ET.SubElement(root_project, 'Import', Project='studies/Active.props')
    props = ET.SubElement(root_project, 'PropertyGroup')
    for name, value in [('OutputType', 'Exe'), ('AssemblyName', project_name), ('TargetFramework', 'net8.0'), ('ImplicitUsings', 'enable'), ('Nullable', 'enable'), ('EnableDefaultCompileItems', 'false'), ('NoWarn', '$(NoWarn);CS0169;CS0414;CS0649')]:
        ET.SubElement(props, name).text = value
    items = ET.SubElement(root_project, 'ItemGroup')
    ET.SubElement(items, 'Compile', Include='src/**/*.cs')
    ET.SubElement(items, 'Compile', Include='$(StudyEntryPath)')
    ET.SubElement(items, 'Compile', Include='studies/Step*/hints/tasks/*.cs')
    ET.SubElement(items, 'Compile', Include='studies/docs/Step*/*.cs')
    ET.SubElement(items, 'None', Update='studies/docs/References/*.md', Link='docs/References/%(Filename)%(Extension)')
    ET.SubElement(items, 'None', Update='ExampleData/**/*', CopyToOutputDirectory='PreserveNewest')
    project_file = project_name + '.csproj'
    add(project_file, xml_bytes(root_project), '１つのsrcをビルドする本体プロジェクト', 'managed')
    solution = ET.Element('Solution')
    ET.SubElement(solution, 'Project', Path=project_file)
    ET.SubElement(ET.SubElement(solution, 'Folder', Name='/studies/'), 'File', Path='studies/README.md')
    for number in steps:
        folder = ET.SubElement(solution, 'Folder', Name=f'/studies/Step{number:02d}/')
        ET.SubElement(folder, 'File', Path=f'studies/Step{number:02d}/README.md')
        if named_document_path(f'studies/Step{number:02d}/implementation-order.md').as_posix() in records:
            ET.SubElement(folder, 'File', Path=f'studies/Step{number:02d}/implementation-order.md')
        ET.SubElement(folder, 'Project', Path=f'studies/Step{number:02d}/Step{number:02d}.csproj')
    if emit_solution:
        add(project_name + '.slnx', xml_bytes(solution), '本体と復習用の入口をまとめるソリューション', 'managed')
    index = '# 学習用の入口\n\n実装は共通の `../src/`、復習の入口は各Stepです。本体は最も大きい段階番号で起動します。\n\n'
    index += '\n'.join(f'- [Step{n:02d}](Step{n:02d}/README.md)' for n in steps) + '\n'
    add('studies/README.md', index.encode('utf-8'), 'デプロイ済み段階の一覧', 'managed')
    readme = '''# 自分で作るきふわらべ

実装の実体は `src/` の１箇所です。[studiesの案内](studies/README.md)から、問題文・ヒント・段階ごとの復習用プロジェクトを開けます。`KifuwarabePractice.slnx` に本体と各段階の入口をまとめています。

実装後のビルドと判定は、上の「自動判定」の案内で、デプロイと同じ設定ファイルを指定して実行します。プロジェクトやDLLのパスを手で組み立てる必要はありません。

本体はデプロイ済みの最も大きい段階で起動します。次の課題も配布元の `Scripts/Deploy-Starter.py` で同じ作業用ルートへデプロイします。自作srcは保持され、新しい部品と復習用の入口が増えます。未実装箇所は自分で埋めてください。

`src/Program.cs` は全段階共用の短い起動入口です。段階ごとの起動処理は `studies/StepNN/Entry.cs` にあります。`studies/Active.props`、ソリューション、デプロイ管理JSONなどはツールが更新します。手で変更されていれば、上書きせず止まります。

以前の独立した作業フォルダーから移す場合は、新しい作業先へ `--previous` で必要なsrcを引き継げます。元のProgram.csは起動構成が異なるため取り込みません。元のフォルダーやファイルは変更しません。
'''
    readme = readme.replace('KifuwarabePractice', project_name)
    readme = readme.replace('# 自分で作るきふわらべ\n', f'# 自分で作るきふわらべ\n\n[実装し終わったら：Step{active:02d}の自動判定](studies/Step{active:02d}/README.md#実装後の判定)\n')
    if not emit_solution:
        readme = readme.replace(f'`{project_name}.slnx`', '１つ上のフォルダーのソリューション')
    add('README.md', readme.encode('utf-8'), '作業用の案内')
    state = {'version': 1, 'steps': steps, 'files': records, 'project_name': project_name}
    state_bytes = (json.dumps(state, ensure_ascii=False, indent=2, sort_keys=True) + '\n').encode('utf-8')
    expected.setdefault(STATE, None)
    if expected[STATE] != state_bytes:
        writes[STATE], origins[STATE] = state_bytes, 'デプロイ状態を記録'
    # Every retired document must have been merged into a newly written Guide.
    for guide in consolidated_guides:
        if guide.as_posix().casefold() not in additions:
            raise ExportError(f'統合先Guideを更新できません: {guide}。該当Stepを先に更新してください。')
    return Plan(target, writes, origins, expected, kept, project_file, step, active, reused, initial_exists,
                renames=renames, removals=removals, empty_directories=empty_directories)


def verify_plan(plan):
    destination_path(plan.destination)
    if plan.destination.exists() != plan.initial_exists:
        raise ExportError('確認後にコピー先の有無が変わりました。再確認してください。')
    if plan.initial_exists and not plan.allow_existing_root and plan.expected.get(STATE) is None and any(plan.destination.iterdir()):
        raise ExportError('確認後に空のコピー先へファイルが追加されました。上書きせず中止します。')
    for relative, expected in plan.expected.items():
        path = plan.destination / relative
        check_plain_path(path)
        current = read_source(path) if exists(path) else None
        if current != expected:
            raise ExportError(f'確認後にファイルが変更されました。上書きせず中止します: {relative}')


def apply_plan(plan):
    verify_plan(plan)
    if not plan.files and not plan.renames and not plan.removals:
        return
    plan.destination.parent.mkdir(parents=True, exist_ok=True)
    check_plain_path(plan.destination.parent)
    if not plan.initial_exists:
        plan.destination.mkdir()
    token = uuid.uuid4().hex.encode('ascii')
    lock = plan.destination / LOCK
    with lock.open('xb') as stream:
        stream.write(token)
    try:
        for relative, expected in plan.expected.items():
            path = plan.destination / relative
            current = read_source(path) if exists(path) else None
            if current != expected:
                raise ExportError(f'デプロイ直前に変更されました: {relative}')
        moved_expected = {}
        for old, new in plan.renames.items():
            source, destination = plan.destination / old, plan.destination / new
            check_plain_path(source)
            check_plain_path(destination)
            destination.parent.mkdir(parents=True, exist_ok=True)
            if read_source(source) != plan.expected[old]:
                raise ExportError(f'名前変更の直前に文書が変更されました: {old}')
            # Windows rename is atomic and refuses to replace an existing file.
            if os.name == 'nt':
                source.rename(destination)
            else:
                # POSIX rename would replace a concurrent new file, so use an
                # exclusive hard link before removing the original name.
                os.link(source, destination)
                source.unlink()
            moved_expected[new] = plan.expected[old]
        def write_file(relative, data):
            path = plan.destination / relative
            path.parent.mkdir(parents=True, exist_ok=True)
            check_plain_path(path)
            expected = moved_expected.get(relative, plan.expected[relative])
            if expected is None:
                with path.open('xb') as stream:
                    stream.write(data)
            else:
                temporary = None
                try:
                    with tempfile.NamedTemporaryFile(dir=path.parent, prefix='.deploy-', delete=False) as stream:
                        temporary = Path(stream.name)
                        stream.write(data)
                    if read_source(path) != expected:
                        raise ExportError(f'管理ファイルが直前に変更されました: {relative}')
                    os.replace(temporary, path)
                finally:
                    if temporary is not None and temporary.exists():
                        temporary.unlink()
        for relative, data in plan.files.items():
            if relative.name != STATE.name:
                write_file(relative, data)
        for relative in plan.removals:
            safe_relative(relative)
            path = plan.destination / relative
            check_plain_path(path)
            if not path.resolve().is_relative_to(plan.destination.resolve()):
                raise ExportError(f'削除対象が作業先の外です: {relative}')
            if read_source(path) != plan.expected[relative]:
                raise ExportError(f'削除直前に文書が変更されました: {relative}')
            path.unlink()
        for relative in plan.empty_directories:
            safe_relative(relative)
            path = plan.destination / relative
            check_plain_path(path)
            if not path.resolve().is_relative_to(plan.destination.resolve()):
                raise ExportError(f'整理対象が作業先の外です: {relative}')
            if path.is_dir() and not any(path.iterdir()):
                path.rmdir()
        for relative, data in plan.files.items():
            if relative.name == STATE.name:
                write_file(relative, data)
    finally:
        if lock.is_file() and lock.read_bytes() == token:
            lock.unlink()
