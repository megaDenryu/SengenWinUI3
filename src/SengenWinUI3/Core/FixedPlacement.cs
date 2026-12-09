namespace SengenWinUI3;

// 子だけを外す方法が無い置き場。外せる置き場の目印 IChildPlacement は実装せず、外せない理由の例外へ変える操作だけを持つ。Component の根(根の本物は Component の本物そのもの)と、VirtualList の行(行は一覧の破棄まで一覧の子)が使う。
// 外せない理由の文は、投げるときに持ち主の型の名前から組み立てる。部品を作るたびに、使わない文を確保しないためである。
internal sealed class FixedPlacement
{
    private static readonly 外せない子の種類 Componentの根の種類 = new Componentの根();
    private static readonly 外せない子の種類 VirtualListの行の種類 = new VirtualListの行();

    private readonly Node 持ち主;
    private readonly 外せない子の種類 種類;

    private FixedPlacement(Node 持ち主, 外せない子の種類 種類)
    {
        this.持ち主 = 持ち主;
        this.種類 = 種類;
    }

    internal static FixedPlacement FromComponentRoot(Component component) => new(component, Componentの根の種類);

    internal static FixedPlacement FromVirtualListRow(Node virtualList) => new(virtualList, VirtualListの行の種類);

    internal Node Owner => 持ち主;

    internal InvalidOperationException ToCannotRemoveException() => new(外せない理由());

    private string 外せない理由() => 種類 switch
    {
        Componentの根 => $"{持ち主.GetType().Name} の根は外せない。根の本物は {持ち主.GetType().Name} の本物そのものである",
        VirtualListの行 => $"{持ち主.GetType().Name} の行は一覧が持つ。行だけを Detach か Destroy できない",
    };

    private sealed record Componentの根;
    private sealed record VirtualListの行;
    private union 外せない子の種類(Componentの根, VirtualListの行);
}
