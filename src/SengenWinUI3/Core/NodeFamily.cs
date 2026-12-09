namespace SengenWinUI3;

// 部品の親と子の台帳。破棄でたどる経路は、この子List だけである。作ったスレッドの確認は持たない。子List を触る操作は、どれも部品の Lifetime の確かめ(ThrowIfDestroyed か Destroy)を同じ操作の中で通る。
internal sealed class NodeFamily
{
    private static readonly 持ち主が無い 親が無い = new();

    private List<Node>? 子List;

    private 所属の状態 今の所属 = 親が無い; // 外せる子は持ち主と置き場の組で、外せない子は持ち主を持つ FixedPlacement 自身で覚える

    internal IChildOwner? Owner => 今の所属 switch
    {
        持ち主が無い => null,
        外せる所属 所属 => 所属.Owner,
        FixedPlacement 外せない置き場 => 外せない置き場.Owner,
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

    internal void SetOwner(FixedPlacement 置き場) => 今の所属 = 置き場;

    internal void ForgetOwner() => 今の所属 = 親が無い;

    // 外せない子なら、状態を変える前に例外を投げる。
    internal void ThrowIfCannotLeave() => _ = 外せる所属を得る();

    // 注意: 持ち主の覚えを先に捨ててから本物を外す。本物から外すのが例外を投げても、破棄した子が持ち主の子List に残って2回破棄されないためである。
    internal void LeaveOwner(Node 自分)
    {
        if (外せる所属を得る() is not { } 離れる所属)
        {
            return;
        }
        今の所属 = 親が無い;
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

    // 親が無ければ null。外せない子は、外せない理由の例外を投げる。
    private 外せる所属? 外せる所属を得る() => 今の所属 switch
    {
        持ち主が無い => null,
        外せる所属 所属 => 所属,
        FixedPlacement 外せない置き場 => throw 外せない置き場.ToCannotRemoveException(),
    };

    private sealed record 持ち主が無い;
    private sealed record 外せる所属(IChildOwner Owner, IChildPlacement Placement);
    private union 所属の状態(持ち主が無い, 外せる所属, FixedPlacement);
}
