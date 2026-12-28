// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    private IEnumerable<Move> LegalMoves(bool allowDrops = true)
    {
        // TODO[Step05-22]-[00]: ■ 実装：準備した判定をまとめ、合法手を列挙する。打ち歩詰めの確認では自分自身も呼ぶ。
        throw new System.NotImplementedException("Step05: LegalMoves を実装してください。");
    }

    private bool PawnInFile(int file)
    {
        // TODO[Step05-19]-[00]: ■ 実装：同じ筋に自分の歩があるかを調べる。
        throw new System.NotImplementedException("Step05: PawnInFile を実装してください。");
    }

    private Position Apply(Move move)
    {
        // TODO[Step05-20]-[00]: ■ 実装：１手進めた新しい局面を作る。
        throw new System.NotImplementedException("Step05: Apply を実装してください。");
    }

    private bool InCheck(bool side)
    {
        // TODO[Step05-21]-[00]: ■ 実装：玉が相手の駒に狙われているかを調べる。
        throw new System.NotImplementedException("Step05: InCheck を実装してください。");
    }

    private bool CanReach(Piece piece, int from, int to)
    {
        // TODO[Step05-18]-[00]: ■ 実装：駒の動きとPathClearを使い、移動先に届くかを調べる。
        throw new System.NotImplementedException("Step05: CanReach を実装してください。");
    }

    private bool PathClear(int from, int to, int dx, int dy)
    {
        // TODO[Step05-17]-[00]: ■ 実装：飛び道具の途中に駒がないかを調べる。
        throw new System.NotImplementedException("Step05: PathClear を実装してください。");
    }

    private int FarRank(int square)
    {
        // TODO[Step05-08]-[00]: ■ 実装：手番側から見た、相手陣側からの段数を求める。
        throw new System.NotImplementedException("Step05: FarRank を実装してください。");
    }

    private static int Side(bool black)
    {
        // TODO[Step05-04]-[00]: ■ 実装：先手・後手を持ち駒配列の添字に変換する。
        throw new System.NotImplementedException("Step05: Side を実装してください。");
    }

    private static bool DeadRank(PieceKind kind, int distance)
    {
        // TODO[Step05-09]-[00]: ■ 実装：そこに置くと動けなくなる駒かを調べる。
        throw new System.NotImplementedException("Step05: DeadRank を実装してください。");
    }

    private static PieceKind ReadPiece(char symbol)
    {
        // TODO[Step05-05]-[00]: ■ 実装：駒の文字を駒の種類に変換する。
        throw new System.NotImplementedException("Step05: ReadPiece を実装してください。");
    }

    private static PieceKind Promoted(PieceKind kind)
    {
        // TODO[Step05-06]-[00]: ■ 実装：成る前の種類から成駒の種類を求める。
        throw new System.NotImplementedException("Step05: Promoted を実装してください。");
    }

    private static PieceKind Unpromoted(PieceKind kind)
    {
        // TODO[Step05-07]-[00]: ■ 実装：成駒を元の種類に戻す。
        throw new System.NotImplementedException("Step05: Unpromoted を実装してください。");
    }
}
