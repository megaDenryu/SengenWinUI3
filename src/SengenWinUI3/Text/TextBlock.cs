using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>文字を表示する部品。作る関数は <see cref="UI.TextBlock(string, Style?)"/>。</summary>
public sealed class TextBlock : Node, IForegroundTransitionNode
{
    private readonly WinUI.Controls.TextBlock 本物 = new();
    private readonly DisplayedValue<WinUI.Controls.TextBlock, string> 文字;
    private readonly BrushColorTransition 文字の色の遷移;

    internal TextBlock(string text)
    {
        文字 = new(本物, text, static (本物, 見せる文字) => 本物.Text = 見せる文字);
        文字の色の遷移 = new(文字の色 => 本物.Foreground = 文字の色);
        OwnDisposable(new CallOnDispose(文字の色の遷移.Stop));
    }

    internal override WinUI.FrameworkElement Element => 本物;

    /// <summary>表示する文字を替える。最後に設定した文字と等しい場合は本物へ設定しない。</summary>
    public TextBlock SetText(string text)
    {
        ThrowIfDestroyed();
        文字.Set(text);
        return this;
    }

    BrushColorTransition IForegroundTransitionNode.ForegroundColorTransition => 文字の色の遷移;

    internal override void ApplyStyle(Style style)
    {
        TextBlockStyle.All.Apply(style, 本物, this);
        if (style.CachedForeground() is { } 文字の色)
        {
            文字の色の遷移.Put(文字の色);
        }
    }
}
