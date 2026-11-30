using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// StackPanel が持つ項目の当て方。WinUI の StackPanel は余白と枠を Panel から受け継がず、自分で持つ。
internal static class StackPanelStyle
{
    internal static readonly StyleTarget<WinUI.Controls.StackPanel> All = new(
        FrameworkElementStyle.Layout,
        PanelStyle.Background,
        StyleGroups.Padding<WinUI.Controls.StackPanel>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.BorderBrush<WinUI.Controls.StackPanel>(static (本物, 値) => 本物.BorderBrush = 値),
        StyleGroups.BorderThickness<WinUI.Controls.StackPanel>(static (本物, 値) => 本物.BorderThickness = 値),
        StyleGroups.CornerRadius<WinUI.Controls.StackPanel>(static (本物, 値) => 本物.CornerRadius = 値),
        new StyleGroup<WinUI.Controls.StackPanel>(
            StyleItems.Orientation | StyleItems.Spacing,
            static (style, 本物) =>
            {
                if (style.Orientation is { } 向き) 本物.Orientation = 向き.ToWinUI();
                if (style.Spacing is { } 間隔) 本物.Spacing = 間隔.Value;
            }));
}
