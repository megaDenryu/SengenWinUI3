using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

internal static class IconElementStyle
{
    internal static readonly IStyleGroup<WinUI.Controls.IconElement> Foreground =
        StyleGroups.Foreground<WinUI.Controls.IconElement>(static (本物, 値) => 本物.Foreground = 値);
}
