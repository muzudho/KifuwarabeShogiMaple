// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    /// <summary>次の１手を選ぶ処理へ渡すために、現在の手番側が指せる合法手を列挙します。</summary>
    /// <param name="allowDrops">駒打ちを候補に含めるならtrue。既定値はtrue。</param>
    /// <returns>現在の手番側が指せる合法手の一覧。呼び出し側がこの中から次の１手を選びます。合法手がなければ空です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面は変更しません。
    ///         列挙中に探索期限へ達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private IEnumerable<Move> LegalMoves(bool allowDrops = true)
    {
        // TODO[Step05-22]-[00]: ■ 実装：準備した判定をまとめ、合法手を列挙する。打ち歩詰めの確認では自分自身も呼ぶ。
        throw new System.NotImplementedException("Step05: LegalMoves を実装してください。");
    }

    /// <summary>歩を打つ手が二歩にならないかを調べるために、その筋の自分の歩を探します。</summary>
    /// <param name="file">筋の列番号0～8。９筋側が0。</param>
    /// <returns>指定筋に手番側の成っていない歩があればtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private bool PawnInFile(int file)
    {
        // TODO[Step05-19]-[00]: ■ 実装：同じ筋に自分の歩があるかを調べる。
        throw new System.NotImplementedException("Step05: PawnInFile を実装してください。");
    }

    /// <summary>指し手の先を調べられるように、１手進めた別の局面を作ります。</summary>
    /// <param name="move">現在の局面で合法と確認済みの指し手。</param>
    /// <returns>次の手番の指し手を調べられる、１手後の新しい局面。元の局面とは別に返します。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい盤・持ち駒を作り、元の局面は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private Position Apply(Move move)
    {
        // TODO[Step05-20]-[00]: ■ 実装：１手進めた新しい局面を作る。
        throw new System.NotImplementedException("Step05: Apply を実装してください。");
    }

    /// <summary>玉の安全や詰みを調べるために、指定した側の玉が王手されているかを返します。</summary>
    /// <param name="side">調べる玉の側。先手ならtrue、後手ならfalse。双方の玉が存在する局面を前提とします。</param>
    /// <returns>指定した側の玉が王手されていればtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private bool InCheck(bool side)
    {
        // TODO[Step05-21]-[00]: ■ 実装：玉が相手の駒に狙われているかを調べる。
        throw new System.NotImplementedException("Step05: InCheck を実装してください。");
    }

    /// <summary>合法手を作る途中の判定として、駒の動きと障害物の条件で移動先へ届くかを調べます。</summary>
    /// <param name="piece">移動する駒の種類と先後。</param>
    /// <param name="from">移動元の格納位置0～80。</param>
    /// <param name="to">移動先の格納位置0～80。</param>
    /// <returns>駒の動きと障害物の条件で届くならtrue、届かなければfalse。呼び出し側が、この後に自玉の安全性などを確かめます。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private bool CanReach(Piece piece, int from, int to)
    {
        // TODO[Step05-18]-[00]: ■ 実装：駒の動きとPathClearを使い、移動先に届くかを調べる。
        throw new System.NotImplementedException("Step05: CanReach を実装してください。");
    }

    /// <summary>飛車・角・香などの移動を調べるために、出発マスと到着マスの間に障害物がないかを返します。</summary>
    /// <param name="from">出発マスの格納位置0～80。</param>
    /// <param name="to">到着マスの格納位置0～80。fromとは異なり、同じ直線または斜線上。</param>
    /// <param name="dx">到着列－出発列。</param>
    /// <param name="dy">到着行－出发行。</param>
    /// <returns>出発・到着マスを除いた途中に駒がなければtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private bool PathClear(int from, int to, int dx, int dy)
    {
        // TODO[Step05-17]-[00]: ■ 実装：飛び道具の途中に駒がないかを調べる。
        throw new System.NotImplementedException("Step05: PathClear を実装してください。");
    }

    /// <summary>成れる範囲や行き所を調べるために、手番側から見た段の位置を返します。</summary>
    /// <param name="square">盤の格納位置0～80。現在の手番側から調べます。</param>
    /// <returns>相手陣の最奥を0、自陣の最奥を8とする段の位置。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private int FarRank(int square)
    {
        // TODO[Step05-08]-[00]: ■ 実装：手番側から見た、相手陣側からの段数を求める。
        throw new System.NotImplementedException("Step05: FarRank を実装してください。");
    }

    /// <summary>持ち駒を読み書きするために、先手・後手を配列の側の位置へ変換します。</summary>
    /// <param name="black">先手ならtrue、後手ならfalse。</param>
    /// <returns>呼び出し側が、先手・後手のどちらの持ち駒を使うか選ぶための配列の位置。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static int Side(bool black)
    {
        // TODO[Step05-04]-[00]: ■ 実装：先手・後手を持ち駒配列の添字に変換する。
        throw new System.NotImplementedException("Step05: Side を実装してください。");
    }

    /// <summary>駒を動かす・打つ手を作るときに、その段で行き所がなくなるかを調べます。</summary>
    /// <param name="kind">置く駒の種類。</param>
    /// <param name="distance">手番側から見た相手陣最奥からの段の位置。0～8（FarRankと同じ表し方）。</param>
    /// <returns>その段で行き所がなくなる種類ならtrue、それ以外はfalse。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static bool DeadRank(PieceKind kind, int distance)
    {
        // TODO[Step05-09]-[00]: ■ 実装：そこに置くと動けなくなる駒かを調べる。
        throw new System.NotImplementedException("Step05: DeadRank を実装してください。");
    }

    /// <summary>SFENから盤や持ち駒を作るために、駒文字をプログラム内の駒種へ変換します。</summary>
    /// <param name="symbol">
    ///     <pre>
    ///         SFENの駒文字１つ。
    ///
    ///         例：P、p。
    ///         大小文字は同じ駒種として扱います。
    ///     </pre>
    /// </param>
    /// <returns>対応する成る前の駒の種類。未知の文字はEmpty。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static PieceKind ReadPiece(char symbol)
    {
        // TODO[Step05-05]-[00]: ■ 実装：駒の文字を駒の種類に変換する。
        throw new System.NotImplementedException("Step05: ReadPiece を実装してください。");
    }

    /// <summary>成る手を調べたり反映したりするために、成った後の駒種を返します。</summary>
    /// <param name="kind">成る前の駒の種類。</param>
    /// <returns>成った後の種類。成れない種類はEmpty。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static PieceKind Promoted(PieceKind kind)
    {
        // TODO[Step05-06]-[00]: ■ 実装：成る前の種類から成駒の種類を求める。
        throw new System.NotImplementedException("Step05: Promoted を実装してください。");
    }

    /// <summary>取った駒を持ち駒へ加えるために、成る前の駒種を返します。</summary>
    /// <param name="kind">元へ戻す駒の種類。</param>
    /// <returns>成る前の種類。元から成駒でなければ入力と同じ種類。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static PieceKind Unpromoted(PieceKind kind)
    {
        // TODO[Step05-07]-[00]: ■ 実装：成駒を元の種類に戻す。
        throw new System.NotImplementedException("Step05: Unpromoted を実装してください。");
    }
}
