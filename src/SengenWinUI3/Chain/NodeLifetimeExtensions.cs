namespace SengenWinUI3;

/// <summary>全部の部品へ後片付けを預けるチェーン。受けた部品をそのままの型で返す。</summary>
public static class NodeLifetimeExtensions
{
    /// <summary>部品の破棄で資源を登録順に Dispose し、その後に OnDestroying と子孫の破棄を行う。利用側でも解く資源は、Dispose を2回呼んでも害の無い形にする。</summary>
    public static T Own<T>(this T node, IDisposable resource) where T : Node
    {
        node.OwnDisposable(resource);
        return node;
    }

    /// <summary>
    /// 預ける時点で親が無い部品を預ける。その後は同じ寿命の木へ出し入れでき、預け先の破棄時には現在の親から外して破棄する。
    /// すでに親を持つ部品(別の画面の木に入っている部品)は、Trace の警告を出して預からない。預かると、預け先の破棄で、その部品が親の画面から黙って消えるためである。
    /// </summary>
    public static T Own<T>(this T node, Node detachedNode) where T : Node
    {
        if (detachedNode.HasParent)
        {
            System.Diagnostics.Trace.TraceWarning($"{detachedNode.GetType().Name} はすでに親を持つので、{node.GetType().Name} へ預からない。親の木の破棄で破棄される。預けるのは、親の無い部品だけである");
            return node;
        }
        node.OwnDisposable(new CallOnDispose(detachedNode.Destroy));
        return node;
    }

    /// <summary>浮かぶ部品を預け、この部品の破棄で一緒に破棄する。</summary>
    public static T Own<T>(this T node, FloatingNode floatingNode) where T : Node
    {
        node.OwnDisposable(new CallOnDispose(floatingNode.Destroy));
        return node;
    }

    // 名前ごとに1つだけ持てる資源を預ける。同じ名前でもう一度預けると、前の資源を解いて置き換える(Cursor が使う)。
    internal static void OwnReplacing<T>(this T owner, string 資源の名前, IDisposable resource) where T : ILifetimeOwner =>
        owner.Lifetime.OwnReplacing(資源の名前, resource);
}
