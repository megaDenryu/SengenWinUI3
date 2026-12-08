using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>子を1列に並べる部品。既定は WinUI 3 と同じく縦に並べ、向きと間隔は Style の Orientation と Spacing で決める。作る関数は <see cref="UI.StackPanel(Style?)"/>。</summary>
public sealed class StackPanel : Node, IHasChildren, IBackgroundTransitionNode
{
    private readonly WinUI.Controls.StackPanel 本物 = new();
    private readonly PanelChildren 子の置き場;

    internal StackPanel() => 子の置き場 = new(本物.Children);

    internal override WinUI.FrameworkElement Element => 本物;

    WinUI.BrushTransition? IBackgroundTransitionNode.BackgroundTransition { set => 本物.BackgroundTransition = value; }

    PanelChildren IHasChildren.ChildElements => 子の置き場;

    internal override void ApplyStyle(Style style) => StackPanelStyle.All.Apply(style, 本物, this);
}
