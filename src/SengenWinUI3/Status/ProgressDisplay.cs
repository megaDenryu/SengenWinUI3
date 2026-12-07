using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// ProgressBar と ProgressRing が、ProgressState と本物の IsIndeterminate・Value の対応を同じ判断で使うための置き場。
internal static class ProgressDisplay
{
    // 確定の進みを 0〜1 で表すので、本物の範囲を作るときにこの値にする。
    internal const double 最小 = 0;
    internal const double 最大 = 1;

    internal static void Show(ProgressState 状態, WinUI.Controls.ProgressBar 本物)
    {
        (bool 不確定か, double 割合) = Target(状態, 本物.Value);
        本物.Value = 割合;
        本物.IsIndeterminate = 不確定か;
    }

    internal static void Show(ProgressState 状態, WinUI.Controls.ProgressRing 本物)
    {
        (bool 不確定か, double 割合) = Target(状態, 本物.Value);
        本物.Value = 割合;
        本物.IsIndeterminate = 不確定か;
    }

    // 不確定のときは、動かさないために今の割合を保つ。
    private static (bool 不確定か, double 割合) Target(ProgressState 状態, double 本物の割合) => 状態 switch
    {
        DeterminateProgress 確定 => (false, 確定.Value.Value),
        IndeterminateProgress _ => (true, 本物の割合),
    };
}
