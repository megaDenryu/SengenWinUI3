namespace SengenWinUI3;

/// <summary>Style の文字の色が替わるときの色の遷移を持つ部品の目印。<see cref="TextBlock"/> が持つ。SengenWinUI3 の外からは実装できない。</summary>
public interface IForegroundTransitionNode
{
    internal BrushColorTransition ForegroundColorTransition { get; }
}
