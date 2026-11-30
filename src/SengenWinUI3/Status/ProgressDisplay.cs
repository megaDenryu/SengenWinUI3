namespace SengenWinUI3;

// ProgressBar と ProgressRing が、ProgressState と本物の IsIndeterminate・Value の対応を同じ判断で使うための置き場。
internal static class ProgressDisplay
{
    // 不確定のときは、動かさないために今の割合を保つ。
    internal static (bool 不確定か, double 割合) Target(ProgressState 状態, double 本物の割合) => 状態 switch
    {
        DeterminateProgress 確定 => (false, 確定.Value.Value),
        IndeterminateProgress _ => (true, 本物の割合),
    };
}
