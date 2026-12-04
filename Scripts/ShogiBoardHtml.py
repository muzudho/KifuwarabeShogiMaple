"""検証済み将棋局面を同じHTML盤図へ変換する。合法性は呼出側で検査する。"""
import html
LABELS={'P':'歩','L':'香','N':'桂','S':'銀','G':'金','B':'角','R':'飛','K':'玉','+P':'と','+L':'杏','+N':'圭','+S':'全','+B':'馬','+R':'竜'}
STYLE='<style>.shogi-static{display:grid;grid-template-columns:repeat(9,minmax(0,1fr));grid-template-rows:repeat(9,minmax(0,1fr));width:min(100%,27rem);aspect-ratio:1;background:#dfb86e;border:2px solid #72562a}.shogi-static>span{display:flex;align-items:center;justify-content:center;border:1px solid #927240;min-width:0;font-size:clamp(13px,4vw,25px)}.shogi-static i{font-style:normal;font-weight:bold}.shogi-static .white{transform:rotate(180deg)}</style>'
def render_board(cells,hands,caption,*,omit_files=(),omit_ranks=(),paths=None,independent_regions=False):
    """Emit all 81 cells so the website can fall back to the full position.

    paths lists every illustrated route in USI coordinates, e.g. ('2b-6f',).
    Set independent_regions only after checking both sides of an interior cut.
    """
    crop = ''
    if (omit_files or omit_ranks) and paths is not None:
        crop = ' data-shogi-partial="true"'
        for name, values in [('omit-files', omit_files), ('omit-ranks', omit_ranks), ('paths', paths)]:
            value = html.escape(' '.join(map(str, values)), quote=True)
            crop += f' data-shogi-{name}="{value}"'
        if independent_regions:
            crop += ' data-shogi-independent-regions="true"' 
    if len(cells)!=81:raise ValueError('81 squares required')
    parts=[]
    for i,p in enumerate(cells):
        label=LABELS[p.upper()] if p else ''
        stone=('<i'+(' class="white"' if p[-1:].islower() else '')+'>'+label+'</i>') if p else ''
        parts.append('<span role="cell" aria-label="'+str(9-i%9)+'筋'+str(i//9+1)+'段 '+(label or '空')+'">'+stone+'</span>')
    holding=' ／ '.join(('先手' if side==0 else '後手')+'の持ち駒：'+(' '.join(LABELS[p]+str(n) for p,n in hand.items() if n) or 'なし') for side,hand in enumerate(hands))
    return '<figure><p class="shogi-coordinates">左から９～１筋、上から一～九段。後手の駒は逆向き。</p><div class="shogi-static" role="table" aria-label="将棋盤"'+crop+'>'+''.join(parts)+'</div><p>'+html.escape(holding)+'</p><figcaption>'+html.escape(caption)+'</figcaption></figure>'
