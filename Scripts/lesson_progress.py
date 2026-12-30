"""Elapsed-time progress without changing child process input or output."""
from contextlib import contextmanager
import sys
import threading
import time


class Progress:
    def __init__(self, *, interval=1.0, stream=None):
        self.started=time.monotonic()
        self.interval=interval
        self.stream=sys.stdout if stream is None else stream
        self.lock=threading.Lock()

    @property
    def elapsed(self):
        return time.monotonic()-self.started

    def message(self, text):
        with self.lock:
            print(f'[経過 {self.elapsed:.1f}秒] {text}',file=self.stream,flush=True)

    @contextmanager
    def phase(self, label):
        started=time.monotonic()
        stop=threading.Event()
        self.message(label+'：開始')
        def heartbeat():
            while not stop.wait(self.interval):
                self.message(f'{label}中（この処理 {time.monotonic()-started:.1f}秒）')
        thread=threading.Thread(target=heartbeat,daemon=True)
        thread.start()
        failed=False
        try:
            yield
        except BaseException:
            failed=True
            raise
        finally:
            stop.set()
            thread.join()
            status='中断・失敗' if failed else '完了'
            self.message(f'{label}：{status}（所要 {time.monotonic()-started:.1f}秒）')
