"""Stable lesson numbers whose ordinal text order follows their numeric order."""


def format_number(number):
    """01..99, HH100..HH999, HHH1000..HHH9999, and so on."""
    if type(number) is not int or number < 1:
        raise ValueError('Lesson numbers must be positive integers.')
    digits = str(number)
    if number < 100:
        return digits.zfill(2)
    return 'H' * (len(digits) - 1) + digits


def todo_id(stage, task):
    return f'Step{format_number(stage)}-{format_number(task)}'


def task_token(stage, task, subtask=0):
    """Keep item IDs stable; 00 is implementation, 01 is spec, 02 onward are hints."""
    if type(subtask) is not int or subtask < 0:
        raise ValueError('Subtask numbers must be nonnegative integers.')
    suffix = '00' if subtask == 0 else format_number(subtask)
    return f'TODO[{todo_id(stage, task)}]-[{suffix}]'


def hint_filename(stage, task, hint):
    return f'{todo_id(stage, task)}-Hint{format_number(hint)}.cs'


def spec_filename(stage, task):
    return f'{todo_id(stage, task)}-Spec.cs'


def hint_task_token(stage, task, hint):
    format_number(hint)  # Hint numbers start at 1; sub-number 01 is reserved for specs.
    return task_token(stage, task, hint + 1)
