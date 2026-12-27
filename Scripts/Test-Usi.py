"""Black-box smoke test for a packaged USI executable. Uses only Python's standard library."""
import pathlib
import queue
import re
import subprocess
import sys
import threading

arguments = sys.argv[1:]
any_name = '--any-name' in arguments
arguments = [arg for arg in arguments if arg != '--any-name']
exe = pathlib.Path(arguments[-1]).resolve()
command = ['dotnet', str(exe)] if arguments[0] == 'dotnet' else [str(exe)]
process = subprocess.Popen(command, cwd=exe.parent, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, encoding="utf-8")
lines = queue.Queue()
def read_output():
    for line in process.stdout:
        lines.put(line.strip())
threading.Thread(target=read_output, daemon=True).start()
def send(command):
    process.stdin.write(command + "\n")
    process.stdin.flush()
def expect(prefix):
    line = lines.get(timeout=15)
    while line.startswith("info ") or (prefix == "usiok" and line.startswith("option ")):
        line = lines.get(timeout=15)
    assert line.startswith(prefix), (prefix, line)
    return line
def bestmove():
    line = expect("bestmove ")
    assert re.fullmatch(r"bestmove (?:[1-9][a-i][1-9][a-i]\+?|[PLNSGBR]\*[1-9][a-i]|resign)", line), line
try:
    send("usi")
    expect("id name " if any_name else "id name Kifuwarabe Shogi Maple v0.1.1")
    expect("id author ")
    expect("usiok")
    send("isready"); expect("readyok")
    send("usinewgame")
    send("position startpos")
    send("go btime 10000 wtime 10000 byoyomi 1000"); bestmove()
    send("position startpos moves 7g7f 3c3d")
    send("go"); bestmove()
    send("position sfen lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL b - 1")
    send("go infinite")
    # An isready reply lets us distinguish deferred bestmove from an engine that is still thinking.
    send("isready"); expect("readyok")
    send("stop"); bestmove()
    send("go ponder")
    send("isready"); expect("readyok")
    send("ponderhit"); bestmove()
    send("go mate 1000"); expect("checkmate notimplemented")
    send("gameover draw")
    send("quit")
    assert process.wait(timeout=10) == 0
    assert process.stderr.read() == ""
    print("PASS: packaged USI handshake, readiness, startpos/moves/SFEN, timed go, stop, ponderhit, mate response, clean exit")
finally:
    if process.poll() is None:
        process.kill()
        process.wait()
