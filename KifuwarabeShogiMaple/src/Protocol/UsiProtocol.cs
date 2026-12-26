// USIの受信、コマンドの処理、応答を順に読み進めるための入口です。
internal static class UsiProtocol
{
    public static void Run()
    {
        var position = Position.Start();
        bool randomMove = false;
        BeginnerMoveOptions beginner = default;
        bool avoidPerpetualCheckLoss = false;
        bool scoreQuietFourfoldRepetition = false;
        bool scoreNonPerpetualFourfoldRepetition = false;
        bool reviewBishopExchange = false;
        bool checkForcedMateInThree = false;
        bool checkTwoReplyMateInThree = false;
        bool checkThreeReplyMateInThree = false;
        bool checkFourReplyMateInThree = false;
        bool checkMateInThreeWithHistory = false;
        string[]? positionWords = null;
        bool immediateMateFirstPass = false;
        bool avoidImmediateMateOnTimeout = false;
        string? pending = null;
        string? pendingInfo = null;
        while (Console.ReadLine() is { } line)
        {
            var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                continue;
            switch (words[0])
            {
                case "usi":
                    Console.WriteLine("id name Kifuwarabe Shogi Maple v0.1.1");
                    Console.WriteLine("id author muzudho");
                    Console.WriteLine("option name AvoidPolicyFile type string default <empty>");
                    Console.WriteLine("option name random-move type check default false");
                    Console.WriteLine("option name KeepCornerLances type check default false");
                    Console.WriteLine("option name AdvanceCentralPawns type check default false");
                    Console.WriteLine("option name AvoidImmediateCapture type check default false");
                    Console.WriteLine("option name PreferProtectedPawnExchange type check default false");
                    Console.WriteLine("option name PreferCaptures type spin default 0 min 0 max 2");
                    Console.WriteLine("option name PreferPromotions type check default false");
                    Console.WriteLine("option name ImmediateMateFirstPass type check default false");
                    Console.WriteLine("option name AvoidImmediateMateOnTimeout type check default false");
                    Console.WriteLine("option name AvoidPerpetualCheckLoss type check default false");
                    Console.WriteLine("option name ScoreQuietFourfoldRepetition type check default false");
                    Console.WriteLine("option name ScoreNonPerpetualFourfoldRepetition type check default false");
                    Console.WriteLine("option name ReviewBishopExchange type check default false");
                    Console.WriteLine("option name CheckForcedMateInThree type check default false");
                    Console.WriteLine("option name CheckTwoReplyMateInThree type check default false");
                    Console.WriteLine("option name CheckThreeReplyMateInThree type check default false");
                    Console.WriteLine("option name CheckFourReplyMateInThree type check default false");
                    Console.WriteLine("option name CheckMateInThreeWithHistory type check default false");
                    Console.WriteLine("usiok");
                    break;
                case "isready":
                    Console.WriteLine("readyok");
                    break;
                case "setoption":
                    if (words is ["setoption", "name", "PreferCaptures", "value", var captureValue])
                    {
                        if (int.TryParse(captureValue, out var captureMode) && captureMode is >= 0 and <= 2)
                            beginner = beginner with
                            {
                                PreferCaptures = (CapturePreference)captureMode
                            };
                        else if (bool.TryParse(captureValue, out var captureEnabled))
                            beginner = beginner with
                            {
                                PreferCaptures = captureEnabled ? CapturePreference.Any : CapturePreference.Off
                            };
                        break;
                    }
                    if (words is ["setoption", "name", var beginnerName, "value", var beginnerValue]
                        && bool.TryParse(beginnerValue, out var beginnerEnabled))
                    {
                        if (beginnerName == "KeepCornerLances")
                        {
                            beginner = beginner with
                            {
                                KeepCornerLances = beginnerEnabled
                            };
                            break;
                        }
                        if (beginnerName == "AdvanceCentralPawns")
                        {
                            beginner = beginner with
                            {
                                AdvanceCentralPawns = beginnerEnabled
                            };
                            break;
                        }
                        if (beginnerName == "AvoidImmediateCapture")
                        {
                            beginner = beginner with
                            {
                                AvoidImmediateCapture = beginnerEnabled
                            };
                            break;
                        }
                        if (beginnerName == "PreferProtectedPawnExchange")
                        {
                            beginner = beginner with
                            {
                                PreferProtectedPawnExchange = beginnerEnabled
                            };
                            break;
                        }
                        if (beginnerName == "PreferPromotions")
                        {
                            beginner = beginner with
                            {
                                PreferPromotions = beginnerEnabled
                            };
                            break;
                        }
                    }
                    if (words is ["setoption", "name", "CheckMateInThreeWithHistory", "value", var historyMate]
                        && bool.TryParse(historyMate, out var checkHistoryMate))
                    {
                        if (checkHistoryMate != checkMateInThreeWithHistory && positionWords != null)
                            position = Position.FromCommand(positionWords, checkHistoryMate || avoidPerpetualCheckLoss || scoreQuietFourfoldRepetition || scoreNonPerpetualFourfoldRepetition);
                        checkMateInThreeWithHistory = checkHistoryMate;
                        break;
                    }
                    if (words is ["setoption", "name", "CheckFourReplyMateInThree", "value", var fourReplyMate]
                        && bool.TryParse(fourReplyMate, out var checkFourReplyMate))
                    {
                        checkFourReplyMateInThree = checkFourReplyMate;
                        break;
                    }
                    if (words is ["setoption", "name", "CheckThreeReplyMateInThree", "value", var threeReplyMate]
                        && bool.TryParse(threeReplyMate, out var checkThreeReplyMate))
                    {
                        checkThreeReplyMateInThree = checkThreeReplyMate;
                        break;
                    }
                    if (words is ["setoption", "name", "CheckTwoReplyMateInThree", "value", var twoReplyMate]
                        && bool.TryParse(twoReplyMate, out var checkTwoReplyMate))
                    {
                        checkTwoReplyMateInThree = checkTwoReplyMate;
                        break;
                    }
                    if (words is ["setoption", "name", "CheckForcedMateInThree", "value", var forcedMate]
                        && bool.TryParse(forcedMate, out var checkForcedMate))
                    {
                        checkForcedMateInThree = checkForcedMate;
                        break;
                    }
                    if (words is ["setoption", "name", "ReviewBishopExchange", "value", var exchange]
                        && bool.TryParse(exchange, out var reviewExchange))
                    {
                        reviewBishopExchange = reviewExchange;
                        break;
                    }
                    if (words is ["setoption", "name", "ScoreQuietFourfoldRepetition", "value", var repetition]
                        && bool.TryParse(repetition, out var scoreRepetition))
                    {
                        if (scoreRepetition != scoreQuietFourfoldRepetition && positionWords != null)
                            position = Position.FromCommand(positionWords, scoreRepetition || avoidPerpetualCheckLoss || checkMateInThreeWithHistory || scoreNonPerpetualFourfoldRepetition);
                        scoreQuietFourfoldRepetition = scoreRepetition;
                        break;
                    }
                    if (words is ["setoption", "name", "ScoreNonPerpetualFourfoldRepetition", "value", var ordinaryRepetition]
                        && bool.TryParse(ordinaryRepetition, out var scoreOrdinaryRepetition))
                    {
                        if (scoreOrdinaryRepetition != scoreNonPerpetualFourfoldRepetition && positionWords != null)
                            position = Position.FromCommand(positionWords, scoreOrdinaryRepetition || scoreQuietFourfoldRepetition || avoidPerpetualCheckLoss || checkMateInThreeWithHistory);
                        scoreNonPerpetualFourfoldRepetition = scoreOrdinaryRepetition;
                        break;
                    }
                    if (words is ["setoption", "name", "AvoidPerpetualCheckLoss", "value", var perpetual]
                        && bool.TryParse(perpetual, out var avoid))
                    {
                        if (avoid != avoidPerpetualCheckLoss && positionWords != null)
                            position = Position.FromCommand(positionWords, avoid || scoreQuietFourfoldRepetition || checkMateInThreeWithHistory || scoreNonPerpetualFourfoldRepetition);
                        avoidPerpetualCheckLoss = avoid;
                        break;
                    }
                    if (words is ["setoption", "name", "AvoidImmediateMateOnTimeout", "value", var defenseSetting]
                        && bool.TryParse(defenseSetting, out var defenseEnabled))
                    {
                        avoidImmediateMateOnTimeout = defenseEnabled;
                        break;
                    }
                    if (words is ["setoption", "name", "ImmediateMateFirstPass", "value", var mateSetting]
                        && bool.TryParse(mateSetting, out var mateEnabled))
                    {
                        immediateMateFirstPass = mateEnabled;
                        break;
                    }
                    if (words is ["setoption", "name", "random-move", "value", var setting] && bool.TryParse(setting, out var enabled))
                    {
                        randomMove = enabled;
                        break;
                    }
                    if (words.Length >= 3 && words[1] == "name" && words[2] == "AvoidPolicyFile")
                    {
                        try
                        {
                            string path = words.Length >= 5 && words[3] == "value" ? string.Join(" ", words[4..]) : "";
                            Position.Policy = path is "" or "<empty>" ? null : AvoidPolicy.Load(path);
                        }
                        catch (Exception e) when (e is IOException or FormatException or System.Text.Json.JsonException)
                        {
                            Console.WriteLine("info string policy load failed: " + e.Message);
                        }
                    }
                    break;
                case "usinewgame":
                    position = Position.Start();
                    positionWords = null;
                    pending = null;
                    break;
                case "position":
                    try
                    {
                        var newPositionWords = words[1..];
                        position = Position.FromCommand(newPositionWords, avoidPerpetualCheckLoss || scoreQuietFourfoldRepetition || checkMateInThreeWithHistory || scoreNonPerpetualFourfoldRepetition);
                        positionWords = newPositionWords;
                        pending = null;
                    }
                    catch (FormatException error)
                    {
                        Console.WriteLine("info string " + error.Message);
                    }
                    break;
                case "go":
                    if (words.Length > 1 && words[1] == "mate")
                    {
                        Console.WriteLine("checkmate notimplemented");
                        break;
                    }
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    Move? move;
                    if (randomMove)
                    {
                        var legal = position.PracticeCandidates(position.RootMoves(avoidPerpetualCheckLoss).ToArray(), beginner, immediateMateFirstPass);
                        move = legal.Length == 0 ? null : legal[Random.Shared.Next(legal.Length)];
                        pendingInfo = null;
                    }
                    else
                    {
                        move = position.BestMove(ThinkBudget(words, position.BlackToMove), immediateMateFirstPass, avoidImmediateMateOnTimeout, avoidPerpetualCheckLoss, scoreQuietFourfoldRepetition, reviewBishopExchange, checkForcedMateInThree, checkTwoReplyMateInThree, beginner, checkThreeReplyMateInThree, checkMateInThreeWithHistory, checkFourReplyMateInThree, scoreNonPerpetualFourfoldRepetition);
                        clock.Stop();
                        pendingInfo = $"info depth {position.LastDepth} time {clock.ElapsedMilliseconds} nodes {position.LastNodes} score cp {position.LastScore}";
                    }
                    pending = "bestmove " + (move?.ToUsi() ?? "resign");
                    if (!words.Contains("infinite") && !words.Contains("ponder"))
                        PublishBestMove();
                    break;
                case "ponderhit":
                case "stop":
                    PublishBestMove();
                    break;
                case "gameover":
                    pending = null;
                    break;
                case "quit":
                    return;
            }
            Console.Out.Flush();
        }

        void PublishBestMove()
        {
            if (pending is null)
                return;
            if (pendingInfo is not null)
                Console.WriteLine(pendingInfo);
            Console.WriteLine(pending);
            pendingInfo = null;
            pending = null;
        }

        // 通信・合法退避手の確定にも余裕を残し、短い持時間を固定200msで超えないようにする。
        static int ThinkBudget(string[] words, bool black)
        {
            long? Value(string key)
            {
                int index = Array.IndexOf(words, key);
                return index >= 0 && index + 1 < words.Length && long.TryParse(words[index + 1], out long n) && n >= 0 ? n : null;
            }
            long? explicitTime = Value("movetime");
            if (explicitTime is long ms)
                return (int)Math.Min(200, ms - ms / 10 - (ms > 0 ? 1 : 0));
            long? remaining = Value(black ? "btime" : "wtime");
            long overtime = Value("byoyomi") ?? 0, increment = Value(black ? "binc" : "winc") ?? 0;
            if (remaining is null && overtime == 0 && increment == 0)
                return 200;
            // 上限を先に絞り、巨大なUSI数値を足してオーバーフローしない。
            long share = Math.Min(1000, (remaining ?? 0) / 30) + Math.Min(1000, overtime) + Math.Min(1000, increment);
            return (int)Math.Min(200, Math.Max(0, share - share / 10 - 1));
        }
    }
}
