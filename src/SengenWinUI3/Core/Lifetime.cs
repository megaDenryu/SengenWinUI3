namespace SengenWinUI3;

// 部品か浮かぶ部品1つの寿命。破棄したか・破棄で解く後片付け(名前ごとに置き換えられるものを含む)・1回だけの配線の印を持ち、破棄した後の操作を拒む。Node と FloatingNode が1つずつ持つ。
internal sealed class Lifetime(string 持ち主の型の名前)
{
    private readonly CleanupList 後片付けList = new();
    private readonly EventWiringMarks 配線済みの出来事 = new();
    private readonly 作ったスレッドの確認 スレッドの確認 = new(持ち主の型の名前);
    private Dictionary<string, IDisposable>? 置き換えられる資源の札Map;
    private List<IDisposable>? 預け先から外れる札List; // 自分を Own で預けた先での札。自分だけを先に破棄したときに解き、預け先の後片付けList から外れる

    internal bool IsDestroyed { get; private set; }

    internal void ThrowIfDestroyed()
    {
        スレッドの確認.今のスレッドを確かめる();
        if (IsDestroyed)
        {
            throw new InvalidOperationException($"{持ち主の型の名前} は破棄した後に操作された");
        }
    }

    internal void OwnDisposable(IDisposable resource)
    {
        if (破棄済みならその場で解く(resource)) return;
        後片付けList.Add(resource);
    }

    // 返した値を Dispose すると先に解ける。Dispose しなくても破棄で解ける。
    internal IDisposable OwnRemovable(IDisposable resource)
    {
        if (破棄済みならその場で解く(resource)) return 解いた後の札;
        return 後片付けList.AddRemovable(resource);
    }

    // 自分を預け先へ預けたときの札を持つ。自分だけを先に破棄したら札を解き、預け先が破棄済みの自分を最後まで持ち続けないようにする。
    internal void 預け先の札を持つ(IDisposable 預け先での札)
    {
        スレッドの確認.今のスレッドを確かめる();
        if (IsDestroyed)
        {
            預け先での札.Dispose();
            return;
        }
        (預け先から外れる札List ??= []).Add(預け先での札);
    }

    // 破棄済みなら、預けられた資源を預からずにその場で Dispose し、Trace の警告にする。例外にすると、預けようとした資源(await の後に預ける購読など)が誰にも解かれずに残るためである。
    private bool 破棄済みならその場で解く(IDisposable resource)
    {
        スレッドの確認.今のスレッドを確かめる();
        if (!IsDestroyed) return false;
        System.Diagnostics.Trace.TraceWarning($"{持ち主の型の名前} は破棄済みなので、預けられた資源を預からず、その場で解いた");
        resource.Dispose();
        return true;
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

    // 1回だけの配線を外したとき(付けた Flyout だけを破棄したとき)に印を戻し、また配線できるようにする。破棄の途中からも呼ばれる。
    internal void UnmarkWired(string eventName) => 配線済みの出来事.Unmark(eventName);

    // 注意: 破棄の印を付けてから後片付けを解く。後片付けの中から持ち主の Destroy が再び呼ばれても、2回目として何もしないためである。
    internal void Destroy(CollectedExceptions 集めた例外)
    {
        スレッドの確認.今のスレッドを確かめる();
        IsDestroyed = true;
        後片付けList.DisposeAll(集めた例外);
        List<IDisposable>? 解く札List = 預け先から外れる札List;
        預け先から外れる札List = null;
        foreach (IDisposable 預け先での札 in 解く札List ?? [])
        {
            集めた例外.Run(預け先での札.Dispose);
        }
    }

    private static readonly IDisposable 解いた後の札 = new CallOnDispose(static () => { });
}
