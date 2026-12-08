using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>文字の入力欄。複数行かどうかは AcceptsReturn と TextWrapping で指定する。</summary>
public sealed class TextBox : Node, IControlNode
{
    private static readonly EventBinding<WinUI.Controls.TextBox, WinUI.Controls.TextChangedEventHandler, EventArgs> 変更の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.TextChanged += ハンドラ,
        static (本物, ハンドラ) => 本物.TextChanged -= ハンドラ);

    private static readonly EventBinding<WinUI.Controls.TextBox, Windows.Foundation.TypedEventHandler<WinUI.Controls.TextBox, WinUI.Controls.TextCompositionStartedEventArgs>, EventArgs> 変換の始まりの出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.TextCompositionStarted += ハンドラ,
        static (本物, ハンドラ) => 本物.TextCompositionStarted -= ハンドラ);

    private static readonly EventBinding<WinUI.Controls.TextBox, Windows.Foundation.TypedEventHandler<WinUI.Controls.TextBox, WinUI.Controls.TextCompositionEndedEventArgs>, EventArgs> 変換の終わりの出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.TextCompositionEnded += ハンドラ,
        static (本物, ハンドラ) => 本物.TextCompositionEnded -= ハンドラ);

    private readonly WinUI.Controls.TextBox 本物 = new();
    private readonly InputValue<string> 文字;
    private readonly LightweightResourceTarget 状態ごとの色の書き先;
    private bool 変換の途中か;

    internal TextBox(string text, string placeholderText, bool acceptsReturn, TextWrapping textWrapping)
    {
        本物.PlaceholderText = placeholderText;
        本物.AcceptsReturn = acceptsReturn;
        本物.TextWrapping = textWrapping.ToWinUI();
        文字 = InputValue.Create(本物, text,
            static (本物, 値) => string.Equals(本物.Text, 値, StringComparison.Ordinal),
            static (本物, 値) => 本物.Text = 値);
        状態ごとの色の書き先 = LightweightResourceTarget.FromWarnAfterLoad(本物, LightweightResourceKind.TextControl);
        this.WireEventOfOwnElement(本物, 変換の始まりの出来事, () => 変換の途中か = true);
        this.WireEventOfOwnElement(本物, 変換の終わりの出来事, () => 変換の途中か = false);
        // 注意: 変換の途中でフォーカスを失うか木から外れたとき、変換の終わりの出来事が来る保証が無い。変換はフォーカスを持つ入力欄でしか続かないので、この2つでも false に戻す
        this.WireEventOfOwnElement<WinUI.FrameworkElement, WinUI.RoutedEventHandler>(本物, NodeEvents.LostFocus, () => 変換の途中か = false);
        this.WireEventOfOwnElement<WinUI.FrameworkElement, WinUI.RoutedEventHandler>(本物, NodeEvents.Unloaded, () => 変換の途中か = false);
    }

    internal override WinUI.FrameworkElement Element => 本物;
    WinUI.Controls.Control IControlNode.Control => 本物;

    /// <summary>プログラムから値を設定する。この操作では変更を通知しない。</summary>
    public TextBox SetText(string text)
    {
        ThrowIfDestroyed();
        文字.Set(text);
        return this;
    }

    /// <summary>今の文字を返す。<see cref="OnTextChanged"/> の外で今の文字が要るときは、写しを持たずこのプロパティで読む。</summary>
    public string Text
    {
        get
        {
            ThrowIfDestroyed();
            return 本物.Text;
        }
    }

    /// <summary>今の選択範囲を返す。範囲を選んでいなければ、長さ 0 でカーソルの位置を表す。</summary>
    public TextSelection Selection
    {
        get
        {
            ThrowIfDestroyed();
            return new TextSelection(本物.SelectionStart, 本物.SelectionLength);
        }
    }

    /// <summary>カーソルの位置か選択範囲を設定する。この操作では変更を通知しない。文字の長さを超える分の扱いは WinUI に従う。負の値は例外になる。</summary>
    public TextBox SetSelection(TextSelection selection)
    {
        ThrowIfDestroyed();
        ArgumentOutOfRangeException.ThrowIfNegative(selection.Start);
        ArgumentOutOfRangeException.ThrowIfNegative(selection.Length);
        本物.Select(selection.Start, selection.Length);
        return this;
    }

    /// <summary>日本語入力などの変換の途中なら true。変換を確定する Enter や矢印を横取りしないために、キーを処理する前に読む。フォーカスを失うか木から外れたときは false に戻る。</summary>
    public bool IsComposing
    {
        get
        {
            ThrowIfDestroyed();
            return 変換の途中か;
        }
    }

    /// <summary>ふだん・重ねた・フォーカス・押せないの状態ごとの色を設定する。木へ入れる前に呼ぶ。読み込まれた後に呼ぶと、書かずに Trace の警告を出す。</summary>
    public TextBox SetColors(TextBoxColors colors)
    {
        ThrowIfDestroyed();
        状態ごとの色の書き先.Write(colors, this);
        return this;
    }

    /// <summary>利用者の変更を通知する。最後の設定値へ戻した変更も通知する。2回目の登録は例外になる。</summary>
    public TextBox OnTextChanged(Action<string> handler) =>
        this.WireEvent(nameof(OnTextChanged), 本物, 変更の出来事, () => 利用者の変更を知らせる(handler));

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);

    private void 利用者の変更を知らせる(Action<string> 呼ぶ)
    {
        string 今の文字 = 本物.Text;
        if (文字.IsUserChange(今の文字)) 呼ぶ(今の文字);
    }
}
