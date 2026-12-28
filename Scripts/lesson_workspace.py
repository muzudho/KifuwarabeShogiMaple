"""Shared location settings for lesson tools; relative paths use the config directory."""
import json
from pathlib import Path

from lesson_configuration import ExportError, validate_project_name


def load_workspace(path):
    path = Path(path).absolute()

    def unique_object(pairs):
        result = {}
        for key, value in pairs:
            if key in result:
                raise ExportError(f'設定キーが重複しています: {key}')
            result[key] = value
        return result

    try:
        data = json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_object)
    except (OSError, UnicodeError, ValueError) as error:
        raise ExportError(f'設定ファイルを読めません: {path}: {error}') from error
    allowed = {'version', 'solution_directory', 'project_name', 'previous'}
    if not isinstance(data, dict) or set(data) - allowed:
        raise ExportError('設定はJSONオブジェクトで、version・solution_directory・project_name・previousだけを指定してください。')
    if type(data.get('version')) is not int or data['version'] != 1:
        raise ExportError('設定のversionには整数の1を指定してください。')
    for key in ['solution_directory', 'project_name']:
        if not isinstance(data.get(key), str) or not data[key].strip():
            raise ExportError(f'設定の{key}には空でない文字列が必要です。')
    validate_project_name(data['project_name'])
    previous = data.get('previous', [])
    if not isinstance(previous, list) or any(not isinstance(p, str) or not p.strip() for p in previous):
        raise ExportError('設定のpreviousにはパス文字列の配列を指定してください。')

    def anchored(value):
        p = Path(value)
        return p if p.is_absolute() else path.parent / p

    return {'solution_directory': anchored(data['solution_directory']),
            'project_name': data['project_name'], 'previous': [anchored(p) for p in previous]}
