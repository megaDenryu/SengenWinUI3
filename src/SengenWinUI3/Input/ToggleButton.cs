using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>2つの状態だけを持つ押し込みボタン。</summary>
public sealed class ToggleButton : Node, IControlNode, IBackgroundTransitionNode
{
    private static readonly EventBinding<WinUI.Controls.Primitives.ToggleButton, WinUI.RoutedEventHandler, EventArgs> 変更の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => { 本物.Checked += ハンドラ; 本物.Unchecked += ハンドラ; },
        static (本物, ハンドラ) => { 本物.Checked -= ハンドラ; 本物.Unchecked -= ハンドラ; });

    private readonly WinUI.Controls.Primitives.ToggleButton 本物 = new();
    private readonly InputValue<bool> 押し込まれているか;
    private readonly ButtonBackgroundTransition 背景の遷移;
    private readonly LightweightResourceTarget 状態ごとの色の書き先;

    internal ToggleButton(bool isChecked, string content)
    {
        本物.Content = content;
        本物.IsThreeState = false;
        押し込まれているか = InputValue.Create(本物, isChecked,
            static (本物, 値) => (本物.IsChecked == true).Equals(値),
            static (本物, 値) => 本物.IsChecked = 値);
        背景の遷移 = new(本物);
        状態ごとの色の書き先 = LightweightResourceTarget.FromRefreshAfterLoad(本物, LightweightResourceKind.ToggleButton);
        this.WireEventOfOwnElement<WinUI.FrameworkElement, WinUI.RoutedEventHandler>(本物, NodeEvents.Loaded, 背景の遷移.ApplyOnLoaded);
    }

    internal override WinUI.FrameworkElement Element => 本物;
    WinUI.Controls.Control IControlNode.Control => 本物;

    WinUI.BrushTransition? IBackgroundTransitionNode.BackgroundTransition { set => 背景の遷移.Set(value); }

    /// <summary>プログラムから値を設定する。この操作では変更を通知しない。</summary>
    public ToggleButton SetIsChecked(bool isChecked)
    {
        ThrowIfDestroyed();
        押し込まれているか.Set(isChecked);
        return this;
    }

    /// <summary>切れているときと入っているときの、状態ごとの色を設定する。読み込まれた後に呼んでもよい。null の項目は書かないので、前に書いた色が残る。</summary>
    public ToggleButton SetColors(ToggleButtonColors colors)
    {
        ThrowIfDestroyed();
        状態ごとの色の書き先.Write(colors, this);
        return this;
    }

    /// <summary>利用者の変更を通知する。最後の設定値へ戻した変更も通知する。2回目の登録は例外になる。</summary>
    public ToggleButton OnCheckedChanged(Action<bool> handler) =>
        this.WireEvent(nameof(OnCheckedChanged), 本物, 変更の出来事, () => 利用者の変更を知らせる(handler));

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);

    private void 利用者の変更を知らせる(Action<bool> 呼ぶ)
    {
        bool 今押し込まれているか = 本物.IsChecked == true;
        if (押し込まれているか.IsUserChange(今押し込まれているか)) 呼ぶ(今押し込まれているか);
    }
}
