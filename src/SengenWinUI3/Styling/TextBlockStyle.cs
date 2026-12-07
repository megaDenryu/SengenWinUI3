using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// TextBlock が持つ項目の当て方。WinUI の TextBlock は Control でないので、文字の項目を自分で持つ。
// 文字の色(Foreground)は本物へ直接書かない。持つ項目の印だけを持ち、TextBlock が BrushColorTransition へ渡して当てる(色の遷移と置き方を、TextBlock の1か所で決めるため)。
internal static class TextBlockStyle
{
    internal static readonly StyleTarget<WinUI.Controls.TextBlock> All = new(
        StyleItems.Foreground, // Foreground は TextBlock が BrushColorTransition へ渡して当てる
        FrameworkElementStyle.Layout,
        StyleGroups.Padding<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.Padding = 値),
        StyleGroups.FontSize<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.FontSize = 値),
        StyleGroups.FontWeight<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.FontWeight = 値),
        StyleGroups.FontFamily<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.FontFamily = 値),
        StyleGroups.CharacterSpacing<WinUI.Controls.TextBlock>(static (本物, 値) => 本物.CharacterSpacing = 値),
        new StyleGroup<WinUI.Controls.TextBlock>(
            StyleItems.TextWrapping | StyleItems.IsTextSelectionEnabled | StyleItems.LineHeight,
            static (見た目, 本物) =>
            {
                if (見た目.TextWrapping is { } 折り返し方) 本物.TextWrapping = 折り返し方.ToWinUI();
                if (見た目.IsTextSelectionEnabled is { } 選べるか) 本物.IsTextSelectionEnabled = 選べるか;
                if (見た目.LineHeight is { } 行の高さ) 本物.LineHeight = 行の高さ.Value;
            }),
        new StyleGroup<WinUI.Controls.TextBlock>(
            StyleItems.TextAlignment | StyleItems.TextTrimming,
            static (見た目, 本物) =>
            {
                if (見た目.TextAlignment is { } 寄せ方) 本物.TextAlignment = 寄せ方.ToWinUI();
                if (見た目.TextTrimming is { } 切り詰め方) 本物.TextTrimming = 切り詰め方.ToWinUI();
            }));
}
