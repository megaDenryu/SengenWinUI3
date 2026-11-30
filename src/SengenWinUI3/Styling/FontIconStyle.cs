using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

internal static class FontIconStyle
{
    internal static readonly StyleTarget<WinUI.Controls.FontIcon> All = new(
        FrameworkElementStyle.Layout,
        IconElementStyle.Foreground,
        StyleGroups.FontSize<WinUI.Controls.FontIcon>(static (本物, 値) => 本物.FontSize = 値),
        StyleGroups.FontWeight<WinUI.Controls.FontIcon>(static (本物, 値) => 本物.FontWeight = 値),
        StyleGroups.FontFamily<WinUI.Controls.FontIcon>(static (本物, 値) => 本物.FontFamily = 値));
}
