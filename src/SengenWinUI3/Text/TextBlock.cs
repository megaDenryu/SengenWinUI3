using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>文字を表示する部品。作る関数は <see cref="UI.TextBlock(string, Style?)"/>。</summary>
public sealed class TextBlock : Node
{
    private static readonly StyleTarget<WinUI.Controls.TextBlock> 当て方 =
        new(FrameworkElementStyle.Layout, TextBlockStyle.Padding, TextBlockStyle.Font, TextBlockStyle.Text, TextBlockStyle.Alignment);

    private readonly WinUI.Controls.TextBlock 本物 = new();
    private readonly DisplayedValue<WinUI.Controls.TextBlock, string> 文字;

    internal TextBlock(string text) => 文字 = new(本物, text, static (本物, 見せる文字) => 本物.Text = 見せる文字);

    internal override WinUI.FrameworkElement Element => 本物;

    /// <summary>表示する文字を替える。最後に設定した文字と等しい場合は本物へ設定しない。</summary>
    public TextBlock SetText(string text)
    {
        ThrowIfDestroyed();
        文字.Set(text);
        return this;
    }

    internal override void ApplyStyle(Style style) => 当て方.Apply(style, 本物, this);
}
