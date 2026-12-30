"""Attach compact XML contracts without changing a member's implementation."""
from html import escape
import re
from lesson_numbering import task_token

DECLARATION = re.compile(r'(?m)^([ \t]*)(?:public|private|protected|internal) [^\n]+')


def documentation_element(tag, content, attributes=''):
    opening = f'<{tag}{attributes}>'
    if len(re.sub(r'<[^>]+>', '', content)) <= 60 and '例：' not in content and '\n' not in content:
        return [opening + content + f'</{tag}>']
    lines = [opening, '    <pre>']
    paragraphs = re.split(r'\s*(?=例：)|\n\s*\n', content)
    for index, paragraph in enumerate(paragraphs):
        if index:
            lines.append('')
        lines.extend('        ' + sentence.strip() for sentence in re.split(r'(?<=。)\s*|\n', paragraph) if sentence.strip())
    lines.extend(['    </pre>', f'</{tag}>'])
    return lines


def declaration_for(text, marker):
    position = text.index(marker)
    declarations = list(DECLARATION.finditer(text, 0, position))
    if not declarations:
        raise ValueError(f'Member declaration not found: {marker}')
    declaration = declarations[-1]
    return declaration, text[declaration.start():text.index('{', declaration.start())].strip()


def parameter_names(signature, member):
    start = re.search(re.escape(member) + r'\s*\(', signature)
    if start is None:
        return []
    arguments = signature[start.end():signature.rfind(')')]
    parts, current, depth = [], '', 0
    for char in arguments:
        if char == ',' and depth == 0:
            parts.append(current)
            current = ''
            continue
        current += char
        if char in '<([':
            depth += 1
        elif char in '>)]':
            depth -= 1
    parts.append(current)
    return [part.split('=', 1)[0].strip().split()[-1] for part in parts if part.strip()]


def annotate_contracts(text, entries, stage, *, preserve_existing=False):
    edits = []
    for index, entry in entries:
        contract = entry.get('documentation')
        if not contract:
            continue
        marker = task_token(stage, index) + ':'
        if marker not in text:
            if preserve_existing:
                continue
            raise ValueError(f'Member task not found: {marker}')
        declaration, signature = declaration_for(text, marker)
        names = parameter_names(signature, entry['member'])
        assert names == list(contract['parameters']), (marker, names, list(contract['parameters']))
        indent = declaration[1]
        start = declaration.start()
        while start:
            previous_end = start - 1
            previous_start = text.rfind('\n', 0, previous_end) + 1
            if not text[previous_start:previous_end].lstrip().startswith('///'):
                break
            start = previous_start
        if preserve_existing and start != declaration.start():
            continue
        lines = documentation_element('summary', escape(contract['summary'], quote=False))
        for name, description in contract['parameters'].items():
            lines.extend(documentation_element('param', escape(description, quote=False), f' name="{name}"'))
        if contract.get('returns'):
            lines.extend(documentation_element('returns', escape(contract['returns'], quote=False)))
        if contract.get('value'):
            lines.extend(documentation_element('value', escape(contract['value'], quote=False)))
        if contract.get('example'):
            lines.extend(documentation_element('example', escape(contract['example'], quote=False)))
        document = 'USI.md' if entry['file'].startswith('Protocol/') else 'MapleEngine.md'
        reference = next((r for r in entry['references'] if r['document'] == document), entry['references'][0])
        if document == 'USI.md':
            reference = next((r for r in entry['references'] if r['section'] == 'u3'), reference)
        context = escape(contract['context'], quote=False) + '\n\n' if contract.get('context') else ''
        lines.extend(documentation_element('remarks', context + f'副作用：{escape(contract["effects"], quote=False)}\n\n詳細は <c>docs/References/{escape(reference["document"])}</c>「{escape(reference["title"], quote=False)}」。'))
        content = ''.join(indent + '///' + (' ' + line if line else '') + '\n' for line in lines)
        edits.append((start, declaration.start(), content))
    for start, end, content in sorted(edits, reverse=True):
        text = text[:start] + content + text[end:]
    return text
