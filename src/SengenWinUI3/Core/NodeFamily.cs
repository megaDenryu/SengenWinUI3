namespace SengenWinUI3;

// 部品の親と子の台帳。破棄でたどる経路は、この子List だけである。作ったスレッドの確認は持たない。子List を触る操作は、どれも部品の Lifetime の確かめ(ThrowIfDestroyed か Destroy)を同じ操作の中で通る。
internal sealed class NodeFamily
{
    private List<Node>? 子List;

    private 所属? 今の所属; // 持ち主と、持ち主の本物のどこへ入れたか(置き場)を組で覚える

    internal IChildOwner? Owner => 今の所属?.Owner;

    internal bool HasOwner => 今の所属 is not null;

    // WinUI の部品は親を1つしか持てない。黙って前の親から外すと、どこで付け替えたかがコードから読めなくなるので例外にする。
    internal void ThrowIfOwned(Node 自分)
    {
        if (今の所属 is not null)
        {
            throw new InvalidOperationException($"{自分.GetType().Name} はすでに親を持つ。別の親へ入れるときは、先に Detach を呼ぶ");
        }
    }

    internal void SetOwner(IChildOwner 持ち主, IChildPlacement 置き場) => 今の所属 = new 所属(持ち主, 置き場);

    internal void ForgetOwner() => 今の所属 = null;

    internal void ThrowIfCannotLeave(Node 自分) => 今の所属?.Placement.ThrowIfCannotRemove(自分);

    // 注意: 持ち主の覚えを先に捨ててから本物を外す。本物から外すのが例外を投げても、破棄した子が持ち主の子List に残って2回破棄されないためである。
    internal void LeaveOwner(Node 自分)
    {
        ThrowIfCannotLeave(自分); // 注意: FixedPlacement.RemoveElement は、この行が先に例外を投げることに頼って、本体を持たない
        if (今の所属 is not { } 離れる所属)
        {
            return;
        }
        今の所属 = null;
        離れる所属.Owner.ForgetChild(自分);
        離れる所属.Placement.RemoveElement(自分);
    }

    internal void AddChild(Node 子) => (子List ??= []).Add(子);

    internal void RemoveChild(Node 子) => _ = 子List?.Remove(子);

    internal List<Node>? TakeChildren()
    {
        List<Node>? 持っていた子List = 子List;
        子List = null;
        return 持っていた子List;
    }

    private readonly record struct 所属(IChildOwner Owner, IChildPlacement Placement);
}
