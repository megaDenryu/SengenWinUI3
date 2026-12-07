namespace SengenWinUI3;

// 部品か浮かぶ部品1つの寿命。破棄したか・破棄で解く後片付け(名前ごとに置き換えられるものを含む)・1回だけの配線の印を持ち、破棄した後の操作を拒む。Node と FloatingNode が1つずつ持つ。
internal sealed class Lifetime(string 持ち主の型の名前)
{
    private readonly CleanupList 後片付けList = new();
    private readonly EventWiringMarks 配線済みの出来事 = new();
    private Dictionary<string, IDisposable>? 置き換えられる資源の札Map;

    internal bool IsDestroyed { get; private set; }

    internal void ThrowIfDestroyed()
    {
        if (IsDestroyed)
        {
            throw new InvalidOperationException($"{持ち主の型の名前} は破棄した後に操作された");
        }
    }

    internal void OwnDisposable(IDisposable resource)
    {
        ThrowIfDestroyed();
        後片付けList.Add(resource);
    }

    // 返した値を Dispose すると先に解ける。Dispose しなくても破棄で解ける。
    internal IDisposable OwnRemovable(IDisposable resource)
    {
        ThrowIfDestroyed();
        return 後片付けList.AddRemovable(resource);
    }

    // 名前ごとに1つだけ持てる資源。同じ名前でもう一度渡すと、前の資源を Dispose して置き換える。破棄では、最後に渡した資源だけが解かれる。
    internal void OwnReplacing(string 資源の名前, IDisposable resource)
    {
        ThrowIfDestroyed();
        置き換えられる資源の札Map ??= new();
        if (置き換えられる資源の札Map.Remove(資源の名前, out IDisposable? 前の札))
        {
            前の札.Dispose();
        }
        置き換えられる資源の札Map[資源の名前] = 後片付けList.AddRemovable(resource);
    }

    // 配線が成功するまで印を付けないための分け方。先に ThrowIfWired で2回目を止め、購読が成功してから MarkWired で印を付ける。購読が例外を投げたときに印が残ると、次の登録が「既に登録した」という誤った例外になる。
    internal void ThrowIfWired(string eventName)
    {
        ThrowIfDestroyed();
        配線済みの出来事.ThrowIfMarked(eventName, 持ち主の型の名前);
    }

    internal void MarkWired(string eventName) => 配線済みの出来事.Mark(eventName);

    // 1回だけの配線のうち、配線の途中で失敗しない付け方(Flyout など)。
    internal void MarkWiredOnce(string eventName)
    {
        ThrowIfWired(eventName);
        MarkWired(eventName);
    }

    // 1回だけの配線を外したとき(付けた Flyout だけを破棄したとき)に印を戻し、また配線できるようにする。破棄の途中からも呼ばれる。
    internal void UnmarkWired(string eventName) => 配線済みの出来事.Unmark(eventName);

    // 注意: 破棄の印を付けてから後片付けを解く。後片付けの中から持ち主の Destroy が再び呼ばれても、2回目として何もしないためである。
    internal void Destroy(CollectedExceptions 集めた例外)
    {
        IsDestroyed = true;
        後片付けList.DisposeAll(集めた例外);
    }
}
