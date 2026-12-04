"""Replay a saved game into safe, shareable analysis data (not raw protocol logs)."""
import argparse, collections, copy, hashlib, html, json, pathlib, re
p=argparse.ArgumentParser();p.add_argument('record',type=pathlib.Path);p.add_argument('--game-id');p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
raw=a.record.read_bytes(); record=json.loads(raw)
if record.get('format')=='oasisshogi-record':
 assert record.get('gameStartedAt'), 'Only games that reached START can be public analyses'
 c=record;game=record.get('gameId','');sfen=c['initialSfen'];result=c.get('result',{}).get('code')
else:
 c=record['configuration']['content'];c=json.loads(c) if isinstance(c,str) else c
 game=a.game_id or '';sfen=c.get('sfen') or 'lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL b - 1';result=c.get('result')
assert game and result and result not in ('error','interrupted','pairing-rejected'), 'Only identified completed games can be public analyses'
rows,turn,holding,_=sfen.split();board=[]
for row in rows.split('/'):
 cells=[];prom=False
 for ch in row:
  if ch=='+':prom=True
  elif ch.isdigit():cells += ['']*int(ch)
  else: cells.append(('+' if prom else '')+ch);prom=False
 assert len(cells)==9;board+=cells
hands=[collections.Counter(),collections.Counter()]
for n,ch in re.findall(r'(\d*)([PLNSGBRplnsgbr])',holding):hands[0 if ch.isupper() else 1][ch.upper()]+=int(n or 1)
black=turn=='b';frames=[];captures=[]
def snapshot():return dict(board=board.copy(),hands=[dict(h) for h in hands],blackToPlay=black)
def square(s):return (ord(s[1])-97)*9+9-int(s[0])
frames.append(snapshot())
for ply,move in enumerate(c['moves'],1):
 own=0 if black else 1;dst=square(move[2:4]);taken=board[dst]
 if '*' in move:
  piece=move[0];assert not taken and hands[own][piece]>0
  hands[own][piece]-=1;board[dst]=piece if black else piece.lower()
 else:
  src=square(move[:2]);piece=board[src];assert piece and piece[-1].isupper()==black
  if taken:
   assert taken[-1].isupper()!=black and taken[-1].upper()!='K'
   hands[own][taken[-1].upper()]+=1;captures.append(dict(ply=ply,move=move,captured=taken,side='black' if black else 'white'))
  board[src]='';board[dst]=('+'+piece if move.endswith('+') and not piece.startswith('+') else piece)
 black=not black;frames.append(snapshot())
safe=dict(schemaVersion=1,gameId=game,recordSha256=hashlib.sha256(raw).hexdigest(),initialSfen=sfen,moves=c['moves'],blackPlayer=c.get('blackPlayer'),whitePlayer=c.get('whitePlayer'),result=result,frames=frames,captures=captures)
a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(safe,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(gameId=game,plies=len(c['moves']),result=result,captures=captures),ensure_ascii=False))
