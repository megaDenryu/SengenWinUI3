using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// VirtualList が包む ItemsRepeater が持つ項目の当て方。行の間隔は、縦に並べる StackLayout の Spacing に当てる。後から当て直すと間隔が替わる。
internal static class ItemsRepeaterStyle
{
    internal static readonly IStyleGroup<WinUI.Controls.ItemsRepeater> 行の間隔 = new StyleGroup<WinUI.Controls.ItemsRepeater>(
        StyleItems.Spacing,
        static (style, 本物) =>
        {
            if (style.Spacing is { } 間隔 && 本物.Layout is WinUI.Controls.StackLayout 縦に並べる配置)
            {
                縦に並べる配置.Spacing = 間隔.Value;
            }
        });
}
