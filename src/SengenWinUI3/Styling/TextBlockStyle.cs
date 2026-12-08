using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// TextBlock が持つ項目の当て方。WinUI の TextBlock は Control でないので、文字の項目を自分で持つ。
// 文字の色(Foreground)は本物へ直接書かない。書き手へ当てる項目として持ち、TextBlock の BrushColorTransition へ渡す(色の遷移と置き方を、TextBlock の1か所で決めるため)。
internal static class TextBlockStyle
{
    internal static readonly SelfPaintedStyleTarget<WinUI.Controls.TextBlock> All = new(
        SelfPaintedBrushItem.Foreground,
        FrameworkElementStyle.Layout,
        StyleGroups.Padding<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.FontSize<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.FontSize = 値),
        StyleGroups.FontWeight<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.FontWeight = 値),
        StyleGroups.FontFamily<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.FontFamily = 値),
        StyleGroups.CharacterSpacing<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.CharacterSpacing = 値),
        StyleGroups.TextWrapAndSelection<WinUI.Controls.TextBlock>(
            static (本物, 値) => 本物.TextWrapping = 値,
            static (本物, 値) => 本物.IsTextSelectionEnabled = 値,
            static (本物, 値) => 本物.LineHeight = 値),
        StyleGroups.TextAlignmentAndTrimming<WinUI.Controls.TextBlock>(
            static (本物, 値) => 本物.TextAlignment = 値,
            static (本物, 値) => 本物.TextTrimming = 値));
}
