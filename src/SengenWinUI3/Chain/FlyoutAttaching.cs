using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 本物が FlyoutBase の浮かぶ部品(Flyout・MenuFlyout)を部品に付ける手順。押したら開く付け方(Flyout チェーン)と右クリックで開く付け方(ContextFlyout チェーン)は、本物を置く先と印の名前だけが違う。
// 印の名前は付け方ごとにここの定数が1つだけ持つ。チェーンが自分で名前を渡すと、同じ場所へ付ける別の道が違う名前を渡したときに2つ目を止められず、後の方が前を黙って上書きするためである。
internal static class FlyoutAttaching
{
    private const string 押して開く場所の印 = nameof(FlyoutExtensions.Flyout);
    private const string 右クリックで開く場所の印 = nameof(MenuFlyoutExtensions.ContextFlyout);

    // 押したら開く場所(Flyout チェーン)へ付ける。この場所へ付けた別の浮かぶ部品がある部品には付けられない。
    internal static void AttachAsPressFlyout<TFlyout, TNode>(this TFlyout 浮かぶ部品, TNode node)
        where TFlyout : FloatingNode, IFlyoutNode where TNode : Node, IClickable =>
        浮かぶ部品.AttachFlyoutTo(node, 押して開く場所の印, node.AttachFlyout, node.DetachFlyout);

    // 右クリックで開く場所(ContextFlyout チェーン)へ付ける。
    internal static void AttachAsContextFlyout<TFlyout>(this TFlyout 浮かぶ部品, Node node)
        where TFlyout : FloatingNode, IFlyoutNode =>
        浮かぶ部品.AttachFlyoutTo(node, 右クリックで開く場所の印, 本物 => node.Element.ContextFlyout = 本物, () => node.Element.ContextFlyout = null);

    // 同じ印の名前の2回目と、別の部品に付けた浮かぶ部品は例外にする。浮かぶ部品だけを破棄すると、本物を置く先から外し、印を戻す。
    // 印は本物を置けてから付ける。置くのが例外を投げたときに印が残ると、同じ場所へもう一度付けられなくなるためである。
    private static void AttachFlyoutTo<TFlyout>(this TFlyout 浮かぶ部品, Node node, string 印の名前,
        Action<WinUI.Controls.Primitives.FlyoutBase> 本物を置く, Action 本物を外す) where TFlyout : FloatingNode, IFlyoutNode
    {
        浮かぶ部品.ThrowIfAttached();
        ILifetimeOwner 持ち主 = node;
        WiringReservation 予約 = 持ち主.Lifetime.ReserveWiring(印の名前);
        本物を置く(浮かぶ部品.FlyoutElement);
        IDisposable 印を戻す札 = 予約.CommitUndoable();
        浮かぶ部品.AttachTo(node, () =>
        {
            本物を外す();
            印を戻す札.Dispose();
        });
    }
}
