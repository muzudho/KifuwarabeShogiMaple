"""Preview or export a standalone starter into a new directory; never overwrite files."""
import argparse
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
LESSONS = ROOT / 'Lessons000_Basic'


class ExportError(Exception):
    pass


@dataclass
class Plan:
    destination: Path
    files: dict
    origins: dict
    project_name: str
    step: int
    reused: int


def exists(path):
    return os.path.lexists(path)


def check_plain_path(path):
    """Do not follow an existing symlink/junction when reading or writing an export."""
    for part in [path, *path.parents]:
        if part.is_symlink() or (hasattr(part, 'is_junction') and part.is_junction()):
            raise ExportError(f'リンクやジャンクションを含むパスは使用できません: {part}')


def destination_path(value):
    path = Path(os.path.abspath(value))
    check_plain_path(path)
    if exists(path):
        raise ExportError(f'コピー先は既に存在します。空のフォルダーも含め、上書きしません: {path}\nまだ存在しない新しいフォルダー名を指定してください。')
    parent = path.parent
    while not parent.exists():
        ancestor = parent.parent
        if ancestor == parent:
            raise ExportError(f'コピー先のドライブまたは親フォルダーが見つかりません: {path}')
        parent = ancestor
    if not parent.is_dir():
        raise ExportError(f'コピー先の親がフォルダーではありません: {parent}')
    if not os.access(parent, os.W_OK):
        raise ExportError(f'コピー先の親へ書き込めません: {parent}')
    return path


def read_source(path):
    check_plain_path(path)
    if not path.is_file():
        raise ExportError(f'コピー元のファイルが見つかりません: {path}')
    return path.read_bytes()


def source_relative(path, lessons):
    if not path.is_relative_to(lessons):
        raise ExportError(f'レッスン外のソースは書き出せません: {path}')
    for ancestor in path.parents:
        if ancestor.name == 'src' and ancestor.parent.name == 'starter':
            return path.relative_to(ancestor)
    raise ExportError(f'starter/src 以外のソースは書き出せません: {path}')


def make_plan(step, destination, previous=(), lessons=None):
    lessons = Path(lessons or LESSONS).resolve()
    target = destination_path(destination)
    projects = sorted(lessons.glob(f'KifuwarabeShogiMaple.Step{step:02d}_*/starter/*.csproj'))
    if len(projects) != 1:
        raise ExportError(f'Step{step:02d}のstarterを１つに特定できません。')
    project = projects[0]
    check_plain_path(project)
    starter = project.parent
    if target.is_relative_to(lessons) or target.is_relative_to(ROOT / 'KifuwarabeShogiMaple.Reference'):
        raise ExportError('レッスンやReferenceの中へは書き出せません。作業用の新しい場所を指定してください。')
    previous_roots = []
    for value in previous:
        path = Path(os.path.abspath(value))
        check_plain_path(path)
        if not (path / 'src').is_dir():
            raise ExportError(f'前の作業フォルダーに src がありません: {path}')
        previous_roots.append(path)

    tree = ET.parse(project)
    for dependency in ['Import', 'ProjectReference', 'PackageReference', 'Reference', 'Target', 'UsingTask']:
        if tree.find(f'.//{dependency}') is not None:
            raise ExportError(f'このstarterには書き出し未対応の指定があります: {dependency}。既存の依存を省略してコピーすることはしません。')
    payload, origins, canonical = {}, {}, {}

    def add(relative, data, origin):
        relative = Path(relative)
        if relative.is_absolute() or '..' in relative.parts:
            raise ExportError(f'不正なコピー先の相対パス: {relative}')
        key = relative.as_posix().casefold()
        if key in canonical:
            raise ExportError(f'コピー先ファイルが重複しています: {relative}')
        canonical[key] = relative
        payload[relative] = data
        origins[relative] = str(origin)

    reused = 0
    for item in tree.findall('.//Compile'):
        include = item.get('Include', '')
        if not include or '$(' in include or ';' in include:
            raise ExportError(f'未対応のCompile指定です: {include}')
        matches = sorted(starter.glob(include))
        if not matches:
            raise ExportError(f'必要なソースが見つかりません: {include}')
        for source in matches:
            check_plain_path(source)
            source = source.resolve()
            relative = source_relative(source, lessons)
            selected, data = source, read_source(source)
            # Only prerequisites can be inherited; this step's Program and new tasks stay new.
            if not source.is_relative_to(starter / 'src'):
                candidates = []
                for folder in previous_roots:
                    candidate = folder / 'src' / relative
                    if exists(candidate):
                        candidates.append((candidate, read_source(candidate)))
                if candidates:
                    if any(content != candidates[0][1] for _, content in candidates[1:]):
                        raise ExportError(f'前の作業フォルダー間で内容が異なります: src/{relative.as_posix()}\n' + '\n'.join(str(path) for path, _ in candidates))
                    selected, data = candidates[0]
                    reused += 1
            add(Path('src') / relative, data, selected)

    # Only known, local project settings are retained; all source links become local files.
    exported = ET.Element('Project', Sdk='Microsoft.NET.Sdk')
    properties = ET.SubElement(exported, 'PropertyGroup')
    for name in ['OutputType', 'AssemblyName', 'RootNamespace', 'TargetFramework',
                 'ImplicitUsings', 'Nullable', 'NoWarn']:
        original = tree.find(f'.//PropertyGroup/{name}')
        if original is not None:
            ET.SubElement(properties, name).text = original.text
    ET.SubElement(properties, 'EnableDefaultCompileItems').text = 'false'
    items = ET.SubElement(exported, 'ItemGroup')
    ET.SubElement(items, 'Compile', Include='src/**/*.cs')
    data_folder = starter / 'ExampleData'
    if data_folder.exists():
        check_plain_path(data_folder)
        for path in sorted(data_folder.rglob('*')):
            check_plain_path(path)
            if path.is_file():
                add(path.relative_to(starter), read_source(path), path)
        ET.SubElement(items, 'None', Update='ExampleData/**/*', CopyToOutputDirectory='PreserveNewest')
    ET.indent(exported, space='  ')
    add(project.name, ET.tostring(exported, encoding='utf-8') + b'\n', '独立した作業用プロジェクトを生成')
    body = f'''# Step{step:02d}：書き出した作業用starter

このフォルダー内だけでビルドできます。元のレッスンやReferenceへのソースリンクはありません。

必要な部品を実体として集めました。前段階の部品も未実装なら、先にその部分を完成させます。`--previous` で渡した作業フォルダーにある前段階の実装を{reused}ファイル引き継いでいます。

## このフォルダーでビルド・実行

```powershell
dotnet build {project.name} -c Release
dotnet run --project {project.name} -c Release --no-build
```

元のリポジトリーの `Scripts/Check-Exercise.py` へ、このフォルダーの `bin/Release/net8.0/{project.stem}.dll` を指定すると、Step{step:02d}の動作確認ができます。

次の課題を書き出すときは、別の新しいコピー先と `--previous "{target.as_posix()}"` を指定すると、この作業の必要な部品を引き継げます。前の作業にない部品は元のstarterから集めるので、未実装部分が残っていないか確認してください。

コピー元の案内: [{starter.parent.name} のstarter]({(starter / 'README.md').as_posix()})

## コピー元

'''
    body += '\n'.join(f'- `{relative.as_posix()}` ← `{origin}`' for relative, origin in origins.items()) + '\n'
    add('README.md', body.encode('utf-8'), '作業用の案内を生成')
    return Plan(target, payload, origins, project.name, step, reused)


def apply_plan(plan):
    # Repeat the destination check immediately before exclusive creation.
    destination_path(plan.destination)
    plan.destination.parent.mkdir(parents=True, exist_ok=True)
    check_plain_path(plan.destination.parent)
    plan.destination.mkdir()  # Fails if another process created the destination meanwhile.
    for relative, data in plan.files.items():
        path = plan.destination / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        check_plain_path(path)
        with path.open('xb') as stream:  # Never replaces a file, even after a race.
            stream.write(data)


def main():
    parser = argparse.ArgumentParser(description='starterを独立した作業用プロジェクトへ安全に書き出します。既定は確認だけです。')
    parser.add_argument('--step', type=int, choices=range(1, 13), required=True)
    parser.add_argument('--destination', type=Path, required=True, help='まだ存在しない新しい作業フォルダー')
    parser.add_argument('--previous', type=Path, action='append', default=[], help='前に完成させた作業フォルダー。複数回指定できます。')
    parser.add_argument('--apply', action='store_true', help='再確認してから実際にコピーする（省略時は確認だけ）')
    args = parser.parse_args()
    plan = None
    try:
        plan = make_plan(args.step, args.destination, args.previous)
        print(f'Step{plan.step:02d} コピー先: {plan.destination}')
        print(f'{len(plan.files)}ファイル。前の作業から引き継ぐ部品: {plan.reused}ファイル。')
        for path, origin in plan.origins.items():
            print(f'  {path.as_posix()} <- {origin}')
        if not args.apply:
            print('確認のみ: ファイルもフォルダーも作成していません。同じ指定へ --apply を追加すると、再確認してコピーします。')
            return 0
        apply_plan(plan)
        print(f'コピー完了: {plan.destination / plan.project_name}')
        print('元のstarter、前の作業フォルダー、既存ファイルは変更していません。')
        return 0
    except (ExportError, OSError, ET.ParseError) as error:
        print(f'コピー中止: {error}', file=sys.stderr)
        if plan is not None and exists(plan.destination) and args.apply:
            print('コピー途中にエラーが起きた場合、作成途中のファイルが残ることがあります。既存ファイルは上書きせず、残った内容も自動削除しません。', file=sys.stderr)
        return 1


if __name__ == '__main__':
    sys.exit(main())
