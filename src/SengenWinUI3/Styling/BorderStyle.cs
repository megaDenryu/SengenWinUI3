using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Border は Control でも Panel でもないので、自分が持つ見た目をここで当てる。
// 枠線の色(BorderBrush)は本物へ直接書かない。持つ項目の印だけを持ち、Border が BrushColorTransition へ渡して当てる(色の遷移と置き方を、Border の1か所で決めるため)。
internal static class BorderStyle
{
    internal static readonly StyleTarget<WinUI.Controls.Border> All = new(
        StyleItems.BorderBrush, // BorderBrush は Border が BrushColorTransition へ渡して当てる
        FrameworkElementStyle.Layout,
        StyleGroups.Padding<WinUI.Controls.Border>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.Background<WinUI.Controls.Border>(static (本物, 値) => 本物.Background = 値),
        StyleGroups.BorderThickness<WinUI.Controls.Border>(static (本物, 値) => 本物.BorderThickness = 値),
        StyleGroups.CornerRadius<WinUI.Controls.Border>(static (本物, 値) => 本物.CornerRadius = 値));
}
