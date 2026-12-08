using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>中身を1つ持ち、収まらない分をスクロールで見せる部品。既定は WinUI 3 と同じく縦にスクロールする。作る関数は <see cref="UI.ScrollViewer(Node, Style?)"/>。</summary>
public sealed class ScrollViewer : Node, IControlNode, IContentOwner
{
    private const double 末尾とみなす残り = 1; // 拡大率による端数で、末尾にいても残りが 0 にならないことがある

    private static readonly EventBinding<WinUI.Controls.ScrollViewer, EventHandler<WinUI.Controls.ScrollViewerViewChangedEventArgs>, EventArgs> 位置の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.ViewChanged += ハンドラ,
        static (本物, ハンドラ) => 本物.ViewChanged -= ハンドラ);

    private static readonly EventBinding<WinUI.Controls.ScrollViewer, WinUI.DependencyPropertyChangedCallback, EventArgs> 高さの出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) =>
        {
            long 札 = 本物.RegisterPropertyChangedCallback(WinUI.Controls.ScrollViewer.ExtentHeightProperty, ハンドラ);
            return new CallOnDispose(() => 本物.UnregisterPropertyChangedCallback(WinUI.Controls.ScrollViewer.ExtentHeightProperty, 札));
        });

    private static readonly EventBinding<WinUI.Controls.ScrollViewer, EventHandler<object>, EventArgs> 配置が済んだ出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => 本物.LayoutUpdated += ハンドラ,
        static (本物, ハンドラ) => 本物.LayoutUpdated -= ハンドラ);

    private readonly WinUI.Controls.ScrollViewer 本物 = new();
    private readonly ContentSlot 中身置き場;
    private readonly LightweightResourceTarget 状態ごとの色の書き先;
    private bool 末尾にいるか = true;
    private IDisposable? 配置の後に末尾へ送る購読; // 次の配置が済むのを待っている間だけ持つ

    internal ScrollViewer(Node content)
    {
        中身置き場 = new ContentSlot(this, 中身の本物 => 本物.Content = 中身の本物);
        中身置き場.SetContent(content);
        状態ごとの色の書き先 = LightweightResourceTarget.FromRefreshAfterLoad(本物, LightweightResourceKind.ScrollBar);
    }

    internal override WinUI.FrameworkElement Element => 本物;

    WinUI.Controls.Control IControlNode.Control => 本物;

    /// <summary>中身を入れ替える。前の中身は破棄する。親を持つ部品を渡すと例外を投げる。</summary>
    public ScrollViewer SetContent(Node content)
    {
        ThrowIfDestroyed();
        中身置き場.SetContent(content);
        return this;
    }

    /// <summary>スクロールバーの、畳んでいる間・広げている間・押せない間の色を設定する。読み込まれた後に呼んでもよい。null の項目は書かないので、前に書いた色が残る。</summary>
    public ScrollViewer SetColors(ScrollBarColors colors)
    {
        ThrowIfDestroyed();
        状態ごとの色の書き先.Write(colors, this);
        return this;
    }

    /// <summary>末尾(一番下)までスクロールする。配置をその場でやり直してから動かす。中身を足すたびに呼ぶ欄では <see cref="ScrollToEndAfterLayout"/> を使う。</summary>
    public void ScrollToEnd()
    {
        ThrowIfDestroyed();
        本物.UpdateLayout(); // 注意: 直前に足した中身の高さを、スクロールできる量に入れてから動かす
        _ = 本物.ChangeView(null, 本物.ScrollableHeight, null, true);
    }

    /// <summary>次の配置が済んだ後に、末尾(一番下)までスクロールする。配置をその場でやり直さないので、中身を足すたびに呼んでよい。配置が済む前に何回呼んでも、スクロールは1回である。</summary>
    public void ScrollToEndAfterLayout()
    {
        ThrowIfDestroyed();
        if (配置の後に末尾へ送る購読 is not null) return;
        配置の後に末尾へ送る購読 = this.WireRemovableEvent(本物, 配置が済んだ出来事, 配置が済んだら末尾へ送る);
    }

    /// <summary>先頭(一番上)までスクロールする。隠していた中身を表示した直後に呼んでよい。</summary>
    public void ScrollToTop()
    {
        ThrowIfDestroyed();
        本物.UpdateLayout(); // 注意: 直前に表示した中身の配置を済ませてから動かす
        _ = 本物.ChangeView(null, 0, null, true);
    }

    /// <summary>中身の中の部品 <paramref name="child"/> の上端が、見える範囲の上端に来るまでスクロールする。隠していた中身を表示した直後に呼んでよい。中身の外の部品を渡すと例外を投げる。</summary>
    public void ScrollToChild(Node child)
    {
        ThrowIfDestroyed();
        本物.UpdateLayout(); // 注意: 直前に表示した中身の配置を済ませてから位置を測る
        var 見える範囲の中の位置 = child.Element.TransformToVisual(本物).TransformPoint(new Windows.Foundation.Point(0, 0));
        _ = 本物.ChangeView(null, 本物.VerticalOffset + 見える範囲の中の位置.Y, null, true);
    }

    /// <summary>末尾にいる間に中身が伸びたら、末尾へ付いていく。利用者が上へスクロールしている間は付いていかない。2回目は例外を投げる。</summary>
    public ScrollViewer StickToEnd()
    {
        this.WireEvent(nameof(StickToEnd), 本物, 位置の出来事, 位置が変わったら末尾にいるかを見直す);
        this.WireEvent(nameof(StickToEnd) + ".ExtentHeight", 本物, 高さの出来事, 末尾へ付いていく);
        return this;
    }

    internal override void ApplyStyle(Style style) => ControlStyle.All.Apply(style, 本物, this);

    void IContentOwner.RemoveChildElement(Node child) => 中身置き場.Release(child);

    private void 位置が変わったら末尾にいるかを見直す() => 末尾にいるか = 本物.ScrollableHeight - 本物.VerticalOffset <= 末尾とみなす残り;

    // WinUI は、木の配置を済ませるたびに LayoutUpdated を出す。そのときには直前に足した中身の高さがスクロールできる量に入っている。1回送ったら購読を解く
    private void 配置が済んだら末尾へ送る()
    {
        配置の後に末尾へ送る購読?.Dispose();
        配置の後に末尾へ送る購読 = null;
        _ = 本物.ChangeView(null, 本物.ScrollableHeight, null, true);
    }

    private void 末尾へ付いていく()
    {
        if (末尾にいるか)
        {
            _ = 本物.ChangeView(null, 本物.ExtentHeight - 本物.ViewportHeight, null, true);
        }
    }
}
