using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Border は Control でも Panel でもないので、自分が持つ見た目をここで当てる。
internal static class BorderStyle
{
    internal static readonly StyleTarget<WinUI.Controls.Border> All = new(
        FrameworkElementStyle.Layout,
        StyleGroups.Padding<WinUI.Controls.Border>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.Background<WinUI.Controls.Border>(static (本物, 値) => 本物.Background = 値),
        StyleGroups.BorderBrush<WinUI.Controls.Border>(static (本物, 値) => 本物.BorderBrush = 値),
        StyleGroups.BorderThickness<WinUI.Controls.Border>(static (本物, 値) => 本物.BorderThickness = 値),
        StyleGroups.CornerRadius<WinUI.Controls.Border>(static (本物, 値) => 本物.CornerRadius = 値));
}
