using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Control が持つ項目の当て方。本物が Control の葉(Button・ScrollViewer・後の入力の部品)が、そのまま使う。
internal static class ControlStyle
{
    internal static readonly StyleTarget<WinUI.Controls.Control> All = new(
        FrameworkElementStyle.Layout,
        StyleGroups.Padding<WinUI.Controls.Control>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.Background<WinUI.Controls.Control>(static (本物, 値) => 本物.Background = 値),
        StyleGroups.Foreground<WinUI.Controls.Control>(static (本物, 値) => 本物.Foreground = 値),
        StyleGroups.FontSize<WinUI.Controls.Control>(static (本物, 値) => 本物.FontSize = 値),
        StyleGroups.FontWeight<WinUI.Controls.Control>(static (本物, 値) => 本物.FontWeight = 値),
        StyleGroups.FontFamily<WinUI.Controls.Control>(static (本物, 値) => 本物.FontFamily = 値),
        StyleGroups.CharacterSpacing<WinUI.Controls.Control>(static (本物, 値) => 本物.CharacterSpacing = 値),
        StyleGroups.BorderBrush<WinUI.Controls.Control>(static (本物, 値) => 本物.BorderBrush = 値),
        StyleGroups.BorderThickness<WinUI.Controls.Control>(static (本物, 値) => 本物.BorderThickness = 値),
        StyleGroups.CornerRadius<WinUI.Controls.Control>(static (本物, 値) => 本物.CornerRadius = 値),
        StyleGroups.ContentAlignment<WinUI.Controls.Control>(
            static (本物, 値) => 本物.HorizontalContentAlignment = 値,
            static (本物, 値) => 本物.VerticalContentAlignment = 値));
}
