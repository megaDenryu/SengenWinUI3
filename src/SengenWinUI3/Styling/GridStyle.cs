using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Grid が持つ項目の当て方。背景は PanelStyle.Background を使い、余白と枠は Grid が自分で持つ。
internal static class GridStyle
{
    internal static readonly StyleTarget<WinUI.Controls.Grid> All = new(
        FrameworkElementStyle.Layout,
        PanelStyle.Background,
        StyleGroups.Padding<WinUI.Controls.Grid>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.BorderBrush<WinUI.Controls.Grid>(static (本物, 値) => 本物.BorderBrush = 値),
        StyleGroups.BorderThickness<WinUI.Controls.Grid>(static (本物, 値) => 本物.BorderThickness = 値),
        StyleGroups.CornerRadius<WinUI.Controls.Grid>(static (本物, 値) => 本物.CornerRadius = 値),
        StyleGroups.GridSpacing<WinUI.Controls.Grid>(
            static (本物, 値) => 本物.RowSpacing = 値,
            static (本物, 値) => 本物.ColumnSpacing = 値));
}
