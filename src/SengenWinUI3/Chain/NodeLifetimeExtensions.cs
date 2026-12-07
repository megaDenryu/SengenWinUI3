namespace SengenWinUI3;

/// <summary>全部の部品へ後片付けを預けるチェーン。受けた部品をそのままの型で返す。</summary>
public static class NodeLifetimeExtensions
{
    /// <summary>部品の破棄で資源を登録順に Dispose し、その後に OnDestroying と子孫の破棄を行う。利用側でも解く資源は、Dispose を2回呼んでも害の無い形にする。部品が破棄済みなら、資源を預からずにその場で Dispose し、Trace の警告を出す。</summary>
    public static T Own<T>(this T node, IDisposable resource) where T : Node
    {
        node.OwnDisposable(resource);
        return node;
    }

    /// <summary>
    /// 預ける時点で親が無い部品を預ける。その後は同じ寿命の木へ出し入れでき、預け先の破棄時には現在の親から外して破棄する。
    /// すでに親を持つ部品(別の画面の木に入っている部品)は、Trace の警告を出して預からない。預かると、預け先の破棄で、その部品が親の画面から黙って消えるためである。
    /// 預けた部品を単独で破棄すると、預け先から外れる。預け先が破棄済みなら、預けた部品をその場で破棄し、Trace の警告を出す。
    /// </summary>
    public static T Own<T>(this T node, Node detachedNode) where T : Node
    {
        if (detachedNode.HasParent)
        {
            System.Diagnostics.Trace.TraceWarning($"{detachedNode.GetType().Name} はすでに親を持つので、{node.GetType().Name} へ預からない。親の木の破棄で破棄される。預けるのは、親の無い部品だけである");
            return node;
        }
        預けて札を持たせる(node, detachedNode, detachedNode.Destroy);
        return node;
    }

    /// <summary>浮かぶ部品を預け、この部品の破棄で一緒に破棄する。浮かぶ部品を単独で破棄すると、預け先から外れる。預け先が破棄済みなら、浮かぶ部品をその場で破棄し、Trace の警告を出す。</summary>
    public static T Own<T>(this T node, FloatingNode floatingNode) where T : Node
    {
        預けて札を持たせる(node, floatingNode, floatingNode.Destroy);
        return node;
    }

    // 預け先の破棄で預けた部品を破棄し、預けた部品の単独の破棄で預け先の後片付けList から外れるよう、預け先での札を預けた部品の寿命へ持たせる。
    private static void 預けて札を持たせる(Node 預け先, ILifetimeOwner 預ける部品, Action 破棄する) =>
        預ける部品.Lifetime.預け先の札を持つ(預け先.OwnRemovable(new CallOnDispose(破棄する)));

    // 名前ごとに1つだけ持てる資源を預ける。同じ名前でもう一度預けると、前の資源を解いて置き換える(Cursor が使う)。
    internal static void OwnReplacing<T>(this T owner, string 資源の名前, IDisposable resource) where T : ILifetimeOwner =>
        owner.Lifetime.OwnReplacing(資源の名前, resource);
}
