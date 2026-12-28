"""Configuration validation shared by deployment and standalone check tools."""
import re


class ExportError(Exception):
    pass


def validate_project_name(name):
    if (not isinstance(name, str) or not re.fullmatch(r'[A-Za-z_][A-Za-z0-9_.-]*', name)
            or name.endswith('.') or name.split('.')[0].upper() in
            {'CON', 'PRN', 'AUX', 'NUL', *[f'COM{i}' for i in range(1, 10)], *[f'LPT{i}' for i in range(1, 10)]}):
        raise ExportError('プロジェクト名は英字か_で始め、英数字・_・-・.だけを使用してください。予約名や末尾の.は使用できません。')
