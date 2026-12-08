using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>押せるボタン。文字か、中身の部品を見せる。作る関数は <see cref="UI.Button(string, Style?)"/> と <see cref="UI.Button(Node, Style?)"/>。</summary>
public sealed class Button : Node, IClickable, IControlNode, IContentOwner, IBackgroundTransitionNode
{
    private static readonly EventBinding<WinUI.Controls.Button, WinUI.RoutedEventHandler, EventArgs> 押された出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.Click += ハンドラ,
        static (本物, ハンドラ) => 本物.Click -= ハンドラ);

    private readonly WinUI.Controls.Button 本物 = new();
    private readonly ContentSlot 中身置き場;
    private readonly ButtonBackgroundTransition 背景の遷移;
    private readonly LightweightResourceTarget 状態ごとの色の書き先;

    internal Button(string text) : this() => 本物.Content = text;

    internal Button(Node content) : this() => 中身置き場.SetContent(content);

    private Button()
    {
        中身置き場 = new ContentSlot(this, 中身の本物 => 本物.Content = 中身の本物);
        背景の遷移 = new(本物);
        状態ごとの色の書き先 = LightweightResourceTarget.FromRefreshAfterLoad(本物, LightweightResourceKind.Button);
        this.WireEventOfOwnElement<WinUI.FrameworkElement, WinUI.RoutedEventHandler>(本物, NodeEvents.Loaded, 背景の遷移.ApplyOnLoaded);
    }

    internal override WinUI.FrameworkElement Element => 本物;

    WinUI.Controls.Control IControlNode.Control => 本物;

    WinUI.BrushTransition? IBackgroundTransitionNode.BackgroundTransition { set => 背景の遷移.Set(value); }

    /// <summary>中身を部品へ入れ替える。前の中身の部品は破棄する。親を持つ部品を渡すと例外を投げる。</summary>
    public Button SetContent(Node content)
    {
        ThrowIfDestroyed();
        中身置き場.SetContent(content);
        return this;
    }

    /// <summary>ふだん・重ねた・押した・押せないの状態ごとの色を設定する。読み込まれた後に呼んでもよい。null の項目は書かないので、前に書いた色が残る。</summary>
    public Button SetColors(ButtonColors colors)
    {
        ThrowIfDestroyed();
        状態ごとの色の書き先.Write(colors, this);
        return this;
    }

    /// <summary>押されたときに処理を呼ぶ。2回目は例外を投げる。</summary>
    public Button OnClick(Action handler) => this.WireEvent(nameof(OnClick), 本物, 押された出来事, handler);

    void IClickable.AttachFlyout(WinUI.Controls.Primitives.FlyoutBase flyout) => 本物.Flyout = flyout;

    void IClickable.DetachFlyout() => 本物.Flyout = null;

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);

    void IContentOwner.RemoveChildElement(Node child) => 中身置き場.Release(child);
}
