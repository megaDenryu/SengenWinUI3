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
        new StyleGroup<WinUI.Controls.Grid>(
            StyleItems.RowSpacing | StyleItems.ColumnSpacing,
            static (見た目, 本物) =>
            {
                if (見た目.RowSpacing is { } 行の間隔) 本物.RowSpacing = 行の間隔.Value;
                if (見た目.ColumnSpacing is { } 列の間隔) 本物.ColumnSpacing = 列の間隔.Value;
            }));
}
