"""Build the configured study and ask MSBuild for its actual output path."""
from pathlib import Path
import subprocess
from lesson_configuration import ExportError
from lesson_workspace import load_workspace
from lesson_progress import Progress


def build_workspace_target(config, step, configuration, environment, *, progress=None):
    progress = progress or Progress()
    settings = load_workspace(config)
    project = (settings['solution_directory'] / settings['project_name'] /
               f'studies/Step{step:02d}/Step{step:02d}.csproj').resolve()
    if not project.is_file():
        raise ExportError(f'Step{step:02d}のプロジェクトがありません: {project}\n設定の作業先と、指定したStepをデプロイ済みか確認してください。')
    print(f'設定ファイル: {Path(config).absolute()}', flush=True)
    print(f'ビルド対象: {project} ({configuration})', flush=True)
    with progress.phase('ビルド'):
        result = subprocess.run(['dotnet', 'build', str(project), '-c', configuration, '--nologo',
                             '-m:1', '-p:UseSharedCompilation=false', '-nodeReuse:false'],
                            cwd=project.parent, env=environment)
        if result.returncode:
            raise ExportError('ビルドに失敗したため、動作判定は行っていません。古いDLLも判定しません。')
    with progress.phase('実行ファイルの場所を確認'):
        result = subprocess.run(['dotnet', 'msbuild', str(project), '-nologo', '-getProperty:TargetPath',
                             f'-property:Configuration={configuration}'],
                            cwd=project.parent, env=environment, capture_output=True,
                            text=True, encoding='utf-8-sig', errors='replace', timeout=60)
        if result.returncode:
            raise ExportError('ビルド出力先を取得できませんでした。\n' + result.stdout + result.stderr)
    value = result.stdout.strip()
    if not value or '\n' in value or '\r' in value:
        raise ExportError('MSBuildから実行ファイルのパスを取得できませんでした。\n' + value)
    target = Path(value)
    if not target.is_absolute():
        target = project.parent / target
    target = target.resolve()
    if not target.is_file() or target.suffix.lower() not in ('.dll', '.exe'):
        raise ExportError(f'ビルドした実行ファイルがありません: {target}')
    return target
