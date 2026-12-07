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
        StyleGroups.OrientationAndSpacing<WinUI.Controls.StackPanel>(
            static (本物, 値) => 本物.Orientation = 値,
            static (本物, 値) => 本物.Spacing = 値));
}
