using Microsoft.UI.Xaml.Media;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// VirtualList の置き方の検査。ScrollViewer の外に置く、または ScrollViewer を高さの決まらない親(縦の StackPanel など)の中へ入れると、行の使い回しが効かず件数ぶんの行を作る。エラーは出ないので、読み込まれた後に警告を出す。
// 読み込みのときに例外を投げない。画面を壊さずに、置き方の誤りだけを知らせるためである。
internal static class VirtualListPlacement
{
    // 読み込み直後はレイアウトが終わっていないので、低い優先度で後から調べる。
    internal static void WarnIfMisplaced(WinUI.FrameworkElement 一覧の本物, Func<bool> 破棄済みか)
    {
        _ = 一覧の本物.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (破棄済みか()) return;
            string? 警告 = 置き方の誤りを探す(一覧の本物);
            if (警告 is not null) System.Diagnostics.Trace.TraceWarning(警告);
        });
    }

    private static string? 置き方の誤りを探す(WinUI.FrameworkElement 一覧の本物)
    {
        WinUI.Controls.ScrollViewer? 外側 = 外側のスクロール領域を探す(一覧の本物);
        if (外側 is null)
        {
            return "VirtualList の外側に ScrollViewer が無い。見えている範囲が決まらず、件数ぶんの行を全部作る";
        }
        double? 窓の高さ = 一覧の本物.XamlRoot?.Size.Height;
        if (窓の高さ is { } 高さ && 外側.ViewportHeight > 高さ + 1)
        {
            return "VirtualList を入れた ScrollViewer が、窓より高く伸びている。親の高さが決まらないので行の使い回しが効かず、件数ぶんの行を全部作る";
        }
        return null;
    }

    private static WinUI.Controls.ScrollViewer? 外側のスクロール領域を探す(WinUI.DependencyObject 起点)
    {
        for (WinUI.DependencyObject? 親 = VisualTreeHelper.GetParent(起点); 親 is not null; 親 = VisualTreeHelper.GetParent(親))
        {
            if (親 is WinUI.Controls.ScrollViewer 見つけた) return 見つけた;
        }
        return null;
    }
}
