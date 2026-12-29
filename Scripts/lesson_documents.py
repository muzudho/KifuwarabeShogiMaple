"""Content-based names for lesson documents and their local links."""
from pathlib import Path
import posixpath
import re


def guide_component(value):
    path=Path(value)
    if path.name=='implementation-order.md' or re.fullmatch(r'Step\d+-ImplementationOrder\.md',path.name):return 'order'
    if path.name=='README.md' and path.parent.name in ['exercises','starter']:return path.parent.name
    if re.fullmatch(r'Step\d+-Exercise\.md',path.name):return 'exercises'
    if re.fullmatch(r'Step\d+-Starter\.md',path.name):return 'starter'
    return None


def named_document_path(value):
    path=Path(value)
    if path.suffix.lower()!='.md':
        return path
    parts=path.parts
    stage=next((int(m[1]) for part in reversed(parts[:-1])
                if (m:=re.search(r'(?:^Step|\.Step)(\d+)(?:_|$)',part))),None)
    if stage is not None and guide_component(path):
        folder=path.parent.parent if path.parent.name in ['starter','exercises'] else path.parent
        return folder/f'Step{stage:02d}-Guide.md'
    if path.name!='README.md':
        return path
    parent=path.parent.name
    if parent=='References':return path.with_name('References.md')
    if parent=='studies':return path.with_name('Study-Guide.md')
    if parent=='docs' and path.parent.parent.name=='studies':return path.with_name('Specification-Index.md')
    if stage is None:return path
    if re.fullmatch(r'Step\d+',parent) and path.parent.parent.name=='docs':
        return path.with_name(f'Step{stage:02d}-Specifications.md')
    role={'starter':'Starter','exercises':'Exercise','hints':'Hints','docs':'Specifications','solutions':'Solution'}.get(parent,'Guide')
    if parent=='tasks' and path.parent.parent.name=='hints':role='HintIndex'
    return path.with_name(f'Step{stage:02d}-{role}.md')


def rewrite_document_links(data, original_path):
    if Path(original_path).suffix.lower()!='.md':return data
    text=data.decode('utf-8-sig')
    folder=Path(original_path).parent.as_posix()
    new_folder=named_document_path(original_path).parent.as_posix()
    def replace(match):
        target=match[1]
        if target.startswith('#') or '://' in target:
            return match[0]
        path,separator,fragment=target.partition('#')
        default_fragment={'order':'実装する順番','exercises':'実装すること','starter':'タスク一覧を開いて始める'}
        if Path(path).is_absolute():
            if not Path(path).is_relative_to(Path(__file__).resolve().parents[1]):return match[0]
            renamed=named_document_path(path)
            if renamed==Path(path):return match[0]
            suffix=separator+fragment if separator else '#'+default_fragment[guide_component(path)] if guide_component(path) else ''
            return ']('+renamed.as_posix()+suffix+')'
        resolved=posixpath.normpath(posixpath.join(folder,path))
        renamed=named_document_path(resolved).as_posix()
        if renamed==resolved and folder==new_folder:return match[0]
        suffix=separator+fragment if separator else '#'+default_fragment[guide_component(resolved)] if guide_component(resolved) else ''
        return ']('+posixpath.relpath(renamed,new_folder)+suffix+')'
    rewritten=re.sub(r'\]\(([^)]+)\)',replace,text)
    return rewritten.encode('utf-8') if rewritten!=text else data
