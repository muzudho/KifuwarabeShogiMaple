"""Encoding policy for generated lesson text; data and binary files stay byte-exact."""
import os
from pathlib import Path

PLATFORM_TEXT_SUFFIXES = {'.cs', '.csproj', '.slnx', '.props', '.targets', '.md', '.py', '.ps1'}


def platform_text(data, path, newline=None):
    if Path(path).suffix.lower() not in PLATFORM_TEXT_SUFFIXES:
        return data
    text = data.decode('utf-8-sig').replace('\r\n', '\n').replace('\r', '\n')
    return text.replace('\n', os.linesep if newline is None else newline).encode('utf-8')
