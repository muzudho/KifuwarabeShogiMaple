// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    private IEnumerable<Move> LegalMoves(bool allowDrops = true)
    {
        // TODO[Step05-22]-[00]: ■ 実装：準備した判定をまとめ、合法手を列挙する。打ち歩詰めの確認では自分自身も呼ぶ。
        // TODO[Step05-22]-[01]: ・ ヒント：盤上の移動候補と持ち駒を打つ候補を分け、Apply後にInCheckを確認する。
        // TODO[Step05-22]-[02]: ・ ヒント：成り・行き所のない駒・二歩・打ち歩詰めを確認。yield returnで１手ずつ返せる。
        throw new System.NotImplementedException("Step05: LegalMoves を実装してください。");
    }

    private bool PawnInFile(int file)
    {
        // TODO[Step05-19]-[00]: ■ 実装：同じ筋に自分の歩があるかを調べる。
        // TODO[Step05-19]-[01]: ・ ヒント：指定した筋を、添字を９ずつ増やしてたどれる。
        // TODO[Step05-19]-[02]: ・ ヒント：同じ側のPieceKind.Pawnだけを数える。と金は二歩の対象にしない。
        throw new System.NotImplementedException("Step05: PawnInFile を実装してください。");
    }

    private Position Apply(Move move)
    {
        // TODO[Step05-20]-[00]: ■ 実装：１手進めた新しい局面を作る。
        // TODO[Step05-20]-[01]: ・ ヒント：boardとhandsをCloneして、元の局面を変更しないようにする。
        // TODO[Step05-20]-[02]: ・ ヒント：移動・駒打ち・捕獲・成りを処理し、持ち駒と手番、GamePlyを更新した新しいPositionを返す。
        throw new System.NotImplementedException("Step05: Apply を実装してください。");
    }

    private bool InCheck(bool side)
    {
        // TODO[Step05-21]-[00]: ■ 実装：玉が相手の駒に狙われているかを調べる。
        // TODO[Step05-21]-[01]: ・ ヒント：Array.IndexOfで指定側の玉の位置を探せる。
        // TODO[Step05-21]-[02]: ・ ヒント：相手の駒についてCanReachを調べ、玉に届く駒があるかを判定する。
        throw new System.NotImplementedException("Step05: InCheck を実装してください。");
    }

    private bool CanReach(Piece piece, int from, int to)
    {
        // TODO[Step05-18]-[00]: ■ 実装：駒の動きとPathClearを使い、移動先に届くかを調べる。
        // TODO[Step05-18]-[01]: ・ ヒント：fromとtoの列・行の差を取り、先手と後手で前方向をそろえる。
        // TODO[Step05-18]-[02]: ・ ヒント：駒の種類で動きを分け、飛・角・香などの長い移動ではPathClearも確認する。
        throw new System.NotImplementedException("Step05: CanReach を実装してください。");
    }

    private bool PathClear(int from, int to, int dx, int dy)
    {
        // TODO[Step05-17]-[00]: ■ 実装：飛び道具の途中に駒がないかを調べる。
        // TODO[Step05-17]-[01]: ・ ヒント：Math.Sign(dx)とMath.Sign(dy)で、１マス進む方向を作れる。
        // TODO[Step05-17]-[02]: ・ ヒント：出発マスの次から到着マスの手前までを調べる。到着マスの駒は途中の障害物に数えない。
        throw new System.NotImplementedException("Step05: PathClear を実装してください。");
    }

    private int FarRank(int square)
    {
        // TODO[Step05-08]-[00]: ■ 実装：手番側から見た、相手陣側からの段数を求める。
        // TODO[Step05-08]-[01]: ・ ヒント：square / 9で盤の上からの段が求められる。
        // TODO[Step05-08]-[02]: ・ ヒント：手番が後手なら上下を反転して、相手陣からの距離にそろえる。
        throw new System.NotImplementedException("Step05: FarRank を実装してください。");
    }

    private static int Side(bool black)
    {
        // TODO[Step05-04]-[00]: ■ 実装：先手・後手を持ち駒配列の添字に変換する。
        // TODO[Step05-04]-[01]: ・ ヒント：先手・後手を表すboolから、配列で使う整数を１つ返す。
        // TODO[Step05-04]-[02]: ・ ヒント：この局面の持ち駒配列では、先手が添字0、後手が添字1。
        throw new System.NotImplementedException("Step05: Side を実装してください。");
    }

    private static bool DeadRank(PieceKind kind, int distance)
    {
        // TODO[Step05-09]-[00]: ■ 実装：そこに置くと動けなくなる駒かを調べる。
        // TODO[Step05-09]-[01]: ・ ヒント：歩と香は一番奥の段、桂は奥から２段を区別する。
        // TODO[Step05-09]-[02]: ・ ヒント：distanceはFarRankの結果。成駒や、それ以外の駒まで禁止しない。
        throw new System.NotImplementedException("Step05: DeadRank を実装してください。");
    }

    private static PieceKind ReadPiece(char symbol)
    {
        // TODO[Step05-05]-[00]: ■ 実装：駒の文字を駒の種類に変換する。
        // TODO[Step05-05]-[01]: ・ ヒント：Symbolsは駒の文字を並べた定数。IndexOfで文字の位置を探せる。
        // TODO[Step05-05]-[02]: ・ ヒント：char.ToUpperInvariantで色による大小文字の違いをなくしてから種類を調べる。
        throw new System.NotImplementedException("Step05: ReadPiece を実装してください。");
    }

    private static PieceKind Promoted(PieceKind kind)
    {
        // TODO[Step05-06]-[00]: ■ 実装：成る前の種類から成駒の種類を求める。
        // TODO[Step05-06]-[01]: ・ ヒント：switch式でPieceKindごとの対応を書ける。
        // TODO[Step05-06]-[02]: ・ ヒント：成れない種類はPieceKind.Emptyを返す。すでに成っている種類の扱いも確認する。
        throw new System.NotImplementedException("Step05: Promoted を実装してください。");
    }

    private static PieceKind Unpromoted(PieceKind kind)
    {
        // TODO[Step05-07]-[00]: ■ 実装：成駒を元の種類に戻す。
        // TODO[Step05-07]-[01]: ・ ヒント：Promotedとは逆向きの対応をswitch式で考える。
        // TODO[Step05-07]-[02]: ・ ヒント：成駒以外を受け取った場合は、その種類を変えずに返す。
        throw new System.NotImplementedException("Step05: Unpromoted を実装してください。");
    }
}
