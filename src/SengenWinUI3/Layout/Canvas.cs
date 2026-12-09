using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>子を指定した位置へ配置する部品。位置は子の CanvasLeft・CanvasTop で指定する。</summary>
public sealed class Canvas : Node, IHasChildren, IBackgroundTransitionNode, IPlacementParent
{
    private static readonly StyleTarget<WinUI.Controls.Canvas> 当て方 =
        new(FrameworkElementStyle.Layout, PanelStyle.Background);

    private readonly WinUI.Controls.Canvas 本物 = new();
    private readonly PanelChildren 子の置き場;

    internal Canvas() => 子の置き場 = new(本物.Children);

    internal override WinUI.FrameworkElement Element => 本物;

    WinUI.BrushTransition? IBackgroundTransitionNode.BackgroundTransition { set => 本物.BackgroundTransition = value; }

    PanelChildren IHasChildren.ChildElements => 子の置き場;

    PlacementParentKind IPlacementParent.ReadsPlacement => PlacementParentKind.Canvas;

    // Canvas の位置には、定義の数のような外がない。
    void IPlacementParent.WarnIfOutside(WinUI.FrameworkElement 子の本物)
    {
    }

    internal override void ApplyStyle(Style style) => 当て方.Apply(style, 本物, this);
}
