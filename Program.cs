using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if(args.FirstOrDefault()=="--budget-research")
{
    BudgetResearch.Run();
    return;
}
if(args.FirstOrDefault()=="--avoid-policy")
{
    try { AvoidPolicy.Run(args); }
    catch(Exception e) when(e is FormatException or System.Text.Json.JsonException or IOException or InvalidOperationException or KeyNotFoundException)
    { Console.Error.WriteLine(e.Message); Environment.ExitCode=1; }
    return;
}
if(args.Contains("--probe-legality"))
{
    int count=0;
    void Verify(string sfen,string[] moves,bool expected)
    {
        bool legal=true;try{Position.FromCommand(("sfen "+sfen+" moves "+string.Join(" ",moves)).Split(' '));}
        catch(FormatException){legal=false;}
        if(legal!=expected)throw new Exception("legality mismatch: "+string.Join(" ",moves));count++;
    }
    Verify("k8/4P4/9/9/9/9/9/9/4K4 b - 1",new[]{"5b5a+"},true);
    Verify("k8/4P4/9/9/9/9/9/9/4K4 b - 1",new[]{"5b5a"},false);
    Verify("k8/9/9/9/4P4/9/9/9/4K4 b P 1",new[]{"P*5d"},false);
    Verify("k8/9/9/9/4P4/9/9/9/4K4 b P 1",new[]{"P*4d"},true);
    Verify("k8/9/9/9/4P4/9/9/9/4K4 b P 1",new[]{"P*4a"},false);
    Verify("k3r4/9/9/9/9/9/9/4G4/4K4 b - 1",new[]{"5h4h"},false);
    Verify("k3r4/9/9/9/9/9/9/4G4/4K4 b - 1",new[]{"5h5g"},true);
    Verify("k3r4/9/9/9/9/9/9/9/4K4 b - 1",new[]{"5i5h"},false);
    Verify("k3r4/9/9/9/9/9/9/9/4K4 b - 1",new[]{"5i4i"},true);
    Verify("k8/9/4p4/4R4/9/9/9/9/4K4 b - 1",new[]{"5d5c","9a8a","P*4d"},true);
    Console.WriteLine("PASS: "+count+" promotion/drop/nifu/king-safety/captured-hand checks");return;
}
if(args.Contains("--probe-budget"))
{
    foreach(int limit in new[]{0,1,200})
    {
        var b=Position.Start(); var timer=System.Diagnostics.Stopwatch.StartNew();
        var m=b.BestMove(limit);timer.Stop();
        if(m is null)throw new Exception("fallback missing");
        Position.FromCommand(new[]{"startpos","moves",m.Value.ToUsi()});
        if(limit==0 && (!b.LastTimedOut || b.LastDepth!=0))throw new Exception("zero budget fallback");
        if(timer.ElapsedMilliseconds>1000)throw new Exception("budget overrun");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new {Limit=limit,Move=m.Value.ToUsi(),b.LastDepth,b.LastTimedOut,Ms=timer.ElapsedMilliseconds}));
    }
    return;
}
var position = Position.Start();
string? pending = null;
string? pendingInfo = null;
while (Console.ReadLine() is { } line)
{
    var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    if (words.Length == 0) continue;
    switch (words[0])
    {
        case "usi":
            Console.WriteLine("id name Kifuwarabe Shogi Maple v0.1.1");
            Console.WriteLine("id author muzudho");
            Console.WriteLine("option name AvoidPolicyFile type string default <empty>");
            Console.WriteLine("usiok");
            break;
        case "isready":
            Console.WriteLine("readyok");
            break;
        case "setoption":
            if(words.Length>=3 && words[1]=="name" && words[2]=="AvoidPolicyFile")
            {
                try
                {
                    string path=words.Length>=5 && words[3]=="value"?string.Join(" ",words[4..]):"";
                    Position.Policy=path is "" or "<empty>"?null:AvoidPolicy.Load(path);
                }
                catch(Exception e) when(e is IOException or FormatException or System.Text.Json.JsonException)
                { Console.WriteLine("info string policy load failed: "+e.Message); }
            }
            break;
        case "usinewgame":
            position = Position.Start();
            pending = null;
            break;
        case "position":
            try
            {
                position = Position.FromCommand(words[1..]);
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
            var move = position.BestMove(ThinkBudget(words, position.BlackToMove));
            clock.Stop();
            pendingInfo = $"info depth {position.LastDepth} time {clock.ElapsedMilliseconds} nodes {position.LastNodes} score cp {position.LastScore}";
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
    if (pending is null) return;
    if (pendingInfo is not null) Console.WriteLine(pendingInfo);
    Console.WriteLine(pending);
    pendingInfo = null;
    pending = null;
}

// 通信・合法退避手の確定にも余裕を残し、短い持時間を固定200msで超えないようにする。
static int ThinkBudget(string[] words, bool black)
{
    long? Value(string key)
    {
        int index=Array.IndexOf(words,key);
        return index>=0 && index+1<words.Length && long.TryParse(words[index+1],out long n) && n>=0 ? n : null;
    }
    long? explicitTime=Value("movetime");
    if(explicitTime is long ms)return (int)Math.Min(200, ms-ms/10-(ms>0?1:0));
    long? remaining=Value(black?"btime":"wtime");
    long overtime=Value("byoyomi")??0, increment=Value(black?"binc":"winc")??0;
    if(remaining is null && overtime==0 && increment==0)return 200;
    // 上限を先に絞り、巨大なUSI数値を足してオーバーフローしない。
    long share=Math.Min(1000,(remaining??0)/30)+Math.Min(1000,overtime)+Math.Min(1000,increment);
    return (int)Math.Min(200,Math.Max(0,share-share/10-1));
}
