using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 値の型を持つ、親が読む子の位置1つ。値を WinUI の値へ写す処理を持つ。
internal sealed class TypedAttachedPlacement<TValue> : AttachedPlacement
{
    private readonly Func<TValue, object> WinUIの値へ写す;

    internal TypedAttachedPlacement(PlacementParentKind parentKind, WinUI.DependencyProperty property, Func<TValue, object> toWinUI) : base(parentKind, property)
    {
        WinUIの値へ写す = toWinUI;
    }

    // 位置を書き、親を持つなら、親が読むかを確かめて警告にする。
    internal T Write<T>(T node, TValue value) where T : Node
    {
        node.ThrowIfDestroyed();
        node.Element.SetValue(Property, WinUIの値へ写す(value));
        AttachedPlacementCheck.WarnIfIgnoredByParent(node);
        return node;
    }
}
