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
        new StyleGroup<WinUI.Controls.Control>(
            StyleItems.HorizontalContentAlignment | StyleItems.VerticalContentAlignment,
            static (見た目, 本物) =>
            {
                if (見た目.HorizontalContentAlignment is { } 横の寄せ方) 本物.HorizontalContentAlignment = 横の寄せ方.ToWinUI();
                if (見た目.VerticalContentAlignment is { } 縦の寄せ方) 本物.VerticalContentAlignment = 縦の寄せ方.ToWinUI();
            }));
}
