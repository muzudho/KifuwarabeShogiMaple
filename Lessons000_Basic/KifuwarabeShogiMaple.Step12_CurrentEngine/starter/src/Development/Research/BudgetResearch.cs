using System.Diagnostics;
using System.Text.Json;

// 隔離実験。既存のUSI着手選択と実戦系は変更しない。
internal static class BudgetResearch
{
    internal sealed record Result(string? Move, int Score, int Depth, long Nodes, long OrderingInspections, double Milliseconds, string Stop, bool PartialRoot);
    private sealed class BudgetEnd : Exception
    {
    }
    private sealed class Search(int budget, bool improved, int milliseconds)
    {
        private readonly Stopwatch clock = Stopwatch.StartNew();
        internal long Nodes, OrderingInspections;
        private Move? partialMove;
        private int partialScore = int.MinValue;
        internal string Stop = "depth";
        private void Visit()
        {
            if (clock.ElapsedMilliseconds >= milliseconds)
            {
                Stop = "time";
                throw new BudgetEnd();
            }
            if (Nodes >= budget)
            {
                Stop = "nodes";
                throw new BudgetEnd();
            }
            Nodes++;
        }
        private IEnumerable<Move> Order(Position position, Move[] moves, Move? previous = null)
        {
            if (!improved)
                return moves;
            // 子局面の評価はしない。手の属性の検査回数と実時間も別に残す。
            OrderingInspections += moves.Length;
            return moves.OrderByDescending(m => m == previous ? int.MaxValue : position.ResearchOrderScore(m));
        }
        internal (Move? move, int score) Negamax(Position position, int depth, int alpha, int beta, int ply, Move? previous = null)
        {
            Visit();
            // 葉での詰みも認識する。合法手生成内部の盤面検査はノード数には含めない。
            var moves = position.AllLegalMoves().ToArray();
            if (moves.Length == 0)
                return (null, position.ResearchInCheck ? -100000 + ply : 0);
            if (depth == 0)
                return (null, position.ResearchEvaluation);
            int bestScore = int.MinValue;
            Move? best = null;
            foreach (var move in Order(position, moves, previous))
            {
                int score = -Negamax(position.After(move), depth - 1, improved ? -beta : -100001,
                    improved ? -alpha : 100001, ply + 1).score;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = move;
                }
                // 一手目の反復さえ終わらない広い局面では、評価済み候補を退避手にする。
                // 深い反復の途中結果は、完了した浅い反復と混ぜない。
                if (improved && ply == 0 && depth == 1 && score > partialScore)
                {
                    partialMove = move;
                    partialScore = score;
                }
                if (improved)
                {
                    alpha = Math.Max(alpha, score);
                    if (alpha >= beta)
                        break;
                }
            }
            return (best, bestScore);
        }
        internal Result Choose(Position position, int maxDepth)
        {
            // 予算0でも合法退避手を返す。退避手取得は探索ノード外、実時間内。
            Move? best = position.AllLegalMoves().Select(m => (Move?)m).FirstOrDefault();
            int score = position.ResearchEvaluation, completed = 0;
            try
            {
                for (int depth = 1; depth <= maxDepth; depth++)
                {
                    var result = Negamax(position, depth, -100001, 100001, 0, best);
                    best = result.move;
                    score = result.score;
                    completed = depth;
                    if (best is null || Math.Abs(score) > 90000)
                        break;
                }
            }
            catch (BudgetEnd) { }
            bool partial = improved && completed == 0 && partialMove is not null;
            if (partial)
            {
                best = partialMove;
                score = partialScore;
            }
            return new(best?.ToUsi(), score, completed, Nodes, OrderingInspections, clock.Elapsed.TotalMilliseconds, Stop, partial);
        }
    }
    internal static Result Choose(Position position, string algorithm, int nodes, int depth, int milliseconds)
    {
        if (algorithm is not ("plain" or "ordered-ab") || nodes < 0 || depth is < 1 or > 9 || milliseconds is < 1 or > 10000)
            throw new FormatException("Invalid algorithm/budget/depth/time");
        return new Search(nodes, algorithm == "ordered-ab", milliseconds).Choose(position, depth);
    }
    public static void Run()
    {
        // 一行要求・一行応答でプロセス起動/JITの偏りを減らす。
        while (Console.ReadLine() is { } line)
        {
            try
            {
                using var document = JsonDocument.Parse(line);
                var request = document.RootElement;
                var position = Position.FromCommand(request.GetProperty("position").GetString()!.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                string command = request.GetProperty("command").GetString()!;
                if (command == "inspect")
                {
                    Console.WriteLine(JsonSerializer.Serialize(new
                    {
                        key = position.ResearchKey,
                        check = position.ResearchInCheck,
                        legal = position.AllLegalMoves().Select(m => m.ToUsi()).ToArray()
                    }));
                }
                else if (command == "search")
                {
                    Console.WriteLine(JsonSerializer.Serialize(Choose(position, request.GetProperty("algorithm").GetString()!,
                        request.GetProperty("nodes").GetInt32(), request.GetProperty("depth").GetInt32(), request.GetProperty("milliseconds").GetInt32())));
                }
                else
                    throw new FormatException("Unknown research command");
            }
            catch (Exception e) when (e is FormatException or JsonException or KeyNotFoundException or InvalidOperationException)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    error = e.Message
                }));
            }
            Console.Out.Flush();
        }
    }
}
