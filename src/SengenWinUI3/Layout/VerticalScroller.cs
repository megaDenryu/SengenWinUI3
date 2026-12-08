using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// ScrollViewer の見える範囲の縦の位置を、利用する側が選んだ時機(すぐ・次の配置の後・末尾にいる間ずっと)で動かす手。末尾の位置の書き方と、配置をその場でやり直してから動かす注意を1か所に持つ。
// 前提: UI スレッドで使う。破棄した後の操作の拒み方は、持ち主の ScrollViewer が決める。
internal sealed class VerticalScroller(ILifetimeOwner 持ち主, WinUI.Controls.ScrollViewer 本物)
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

    private bool 末尾にいるか = true;
    private IDisposable? 配置の後に末尾へ送る購読; // 次の配置が済むのを待っている間だけ持つ

    // 配置をその場でやり直してから末尾へ動かす。
    internal void JumpToEnd()
    {
        配置をやり直す();
        縦の位置へ動かす(配置が済んだ後の末尾());
    }

    // 次の配置が済んだときに1回だけ末尾へ動かす。配置が済む前に何回呼んでも、動かすのは1回である。
    internal void ScrollToEndAfterLayout()
    {
        if (配置の後に末尾へ送る購読 is not null) return;
        配置の後に末尾へ送る購読 = 持ち主.WireRemovableEvent(本物, 配置が済んだ出来事, 配置が済んだら末尾へ送る);
    }

    internal void JumpToTop()
    {
        配置をやり直す();
        縦の位置へ動かす(0);
    }

    // 子の上端を見える範囲の上端へ合わせる。
    internal void JumpToChild(WinUI.FrameworkElement 子の本物)
    {
        配置をやり直す();
        var 見える範囲の中の位置 = 子の本物.TransformToVisual(本物).TransformPoint(new Windows.Foundation.Point(0, 0));
        縦の位置へ動かす(本物.VerticalOffset + 見える範囲の中の位置.Y);
    }

    // 末尾にいる間に中身が伸びたら末尾へ付いていく。2回目は例外を投げる。2つの購読は1つの機能なので、1つの名前を予約して、両方を購読してから印を付ける。
    // 注意: 2つ目の購読が例外を投げたら、1つ目は持ち主の破棄まで残る。どちらのハンドラも何回呼ばれても結果が同じなので、やり直して二重に購読しても害は無く、解除の札は持たない。
    internal void FollowEnd()
    {
        WiringReservation 予約 = 持ち主.Lifetime.ReserveWiring(nameof(ScrollViewer.StickToEnd));
        持ち主.WireEventOfOwnElement(本物, 位置の出来事, 位置が変わったら末尾にいるかを見直す);
        持ち主.WireEventOfOwnElement(本物, 高さの出来事, 末尾へ付いていく);
        予約.Commit();
    }

    private void 配置をやり直す() => 本物.UpdateLayout(); // 注意: 直前に足した中身や表示した中身の高さと位置を、スクロールできる量と測る位置に入れてから動かす

    private void 縦の位置へ動かす(double 縦の位置) => _ = 本物.ChangeView(null, 縦の位置, null, true);

    // 配置が済んだ後の末尾。
    private double 配置が済んだ後の末尾() => 本物.ScrollableHeight;

    // 中身の高さが変わった通知の時点の末尾。この時点では ScrollableHeight がまだ前の値でありうるので、伸びた後の中身の高さから求める。
    private double 高さが変わった時点の末尾() => 本物.ExtentHeight - 本物.ViewportHeight;

    private void 位置が変わったら末尾にいるかを見直す() => 末尾にいるか = 本物.ScrollableHeight - 本物.VerticalOffset <= 末尾とみなす残り;

    // WinUI は、木の配置を済ませるたびに LayoutUpdated を出す。そのときには直前に足した中身の高さがスクロールできる量に入っている。1回送ったら購読を解く
    private void 配置が済んだら末尾へ送る()
    {
        配置の後に末尾へ送る購読?.Dispose();
        配置の後に末尾へ送る購読 = null;
        縦の位置へ動かす(配置が済んだ後の末尾());
    }

    private void 末尾へ付いていく()
    {
        if (末尾にいるか)
        {
            縦の位置へ動かす(高さが変わった時点の末尾());
        }
    }
}
