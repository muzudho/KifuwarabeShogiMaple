"""Keep one engine and stable source anchors while its implementation evolves."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET

ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/'KifuwarabeShogiMaple/src'
table=(ROOT/'docs/EngineNodes.md').read_text(encoding='utf-8')
entries={}
for line in table.splitlines():
    match=re.fullmatch(r'\| `NODE\[(\d+)\]` \| (.+?) \| \[[^\]]+\]\(([^)]+)\) \|',line)
    if not match: continue
    no=int(match[1]);assert no not in entries,('Duplicate catalog entry',no)
    path=(ROOT/'docs'/match[3]).resolve()
    assert path.is_relative_to(SOURCE.resolve()) and path.is_file(),path
    entries[no]=path
assert entries,'Missing NODE catalog'
markers={}
for path in SOURCE.rglob('*.cs'):
    relative=path.relative_to(SOURCE).as_posix()
    assert not re.search(r'(?:^|/)(?:Step\d+_|No\d+(?:\.|/))',relative),('Learning order in source path',relative)
    raw=path.read_bytes()
    assert not raw.startswith(b'\xef\xbb\xbf') and b'\n' not in raw.replace(b'\r\n',b''),('C# encoding',relative)
    for match in re.finditer(r'(?m)^\s*// NODE\[([1-9]\d*)\]:',raw.decode('utf-8')):
        no=int(match[1]);assert no not in markers,('Duplicate NODE definition',no)
        markers[no]=path.resolve()
assert markers==entries,('Catalog and live source anchors disagree',set(markers)^set(entries))
policy=(SOURCE/'Engine/MovePolicy.cs').read_text(encoding='utf-8')
base=re.search(r'internal class ResignPolicy\s*\{(.*?)\n\}',policy,re.S)
assert base and not re.search(r'\b(?:Move|Position|RandomMovePolicy|MaterialGainPolicy)\b',base[1]), 'Resignation base acquired later-feature dependencies'
solution=ET.parse(ROOT/'KifuwarabeShogiMaple.slnx')
assert [entry.get('Path') for entry in solution.iter('Project')]==['KifuwarabeShogiMaple/KifuwarabeShogiMaple.csproj']
assert not (SOURCE/'ReferenceApplication.cs').exists()
assert not (SOURCE/'Development/Examples').exists()
print(f'PASS: one engine project, {len(entries)} unique fixed NODE anchors, role-based paths and valid source links/encoding.')
