namespace SengenWinUI3;

// 部品の親と子の台帳。破棄でたどる経路は、この子List だけである。作ったスレッドの確認は持たない。子List を触る操作は、どれも部品の Lifetime の確かめ(ThrowIfDestroyed か Destroy)を同じ操作の中で通る。
internal sealed class NodeFamily
{
    private List<Node>? 子List;

    private 所属の状態 今の所属 = new 持ち主が無い(); // 持ち主と、持ち主の本物のどこへ入れたか(置き場)を組で覚える。外せる子と外せない子は別の場合で持つ

    internal IChildOwner? Owner => 今の所属 switch
    {
        持ち主が無い => null,
        外せる所属 所属 => 所属.Owner,
        外せない所属 所属 => 所属.Owner,
    };

    internal bool HasOwner => Owner is not null;

    // WinUI の部品は親を1つしか持てない。黙って前の親から外すと、どこで付け替えたかがコードから読めなくなるので例外にする。
    internal void ThrowIfOwned(Node 自分)
    {
        if (HasOwner)
        {
            throw new InvalidOperationException($"{自分.GetType().Name} はすでに親を持つ。別の親へ入れるときは、先に Detach を呼ぶ");
        }
    }

    internal void SetOwner(IChildOwner 持ち主, IChildPlacement 置き場) => 今の所属 = new 外せる所属(持ち主, 置き場);

    internal void SetOwner(IChildOwner 持ち主, FixedPlacement 置き場) => 今の所属 = new 外せない所属(持ち主, 置き場);

    internal void ForgetOwner() => 今の所属 = new 持ち主が無い();

    internal void ThrowIfCannotLeave()
    {
        if (今の所属 is 外せない所属 外せない子)
        {
            外せない子.Placement.ThrowCannotRemove();
        }
    }

    // 注意: 持ち主の覚えを先に捨ててから本物を外す。本物から外すのが例外を投げても、破棄した子が持ち主の子List に残って2回破棄されないためである。
    internal void LeaveOwner(Node 自分)
    {
        ThrowIfCannotLeave();
        if (今の所属 is not 外せる所属 離れる所属)
        {
            return; // 親が無い。外せない所属は、上の行が例外を投げている
        }
        今の所属 = new 持ち主が無い();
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

    private sealed record 持ち主が無い;
    private sealed record 外せる所属(IChildOwner Owner, IChildPlacement Placement);
    private sealed record 外せない所属(IChildOwner Owner, FixedPlacement Placement);
    private union 所属の状態(持ち主が無い, 外せる所属, 外せない所属);
}
