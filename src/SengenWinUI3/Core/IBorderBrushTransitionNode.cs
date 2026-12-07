namespace SengenWinUI3;

/// <summary>Style の枠線の色が替わるときの色の遷移を持つ部品の目印。<see cref="Border"/> が持つ。SengenWinUI3 の外からは実装できない。</summary>
public interface IBorderBrushTransitionNode
{
    internal BrushColorTransition BorderBrushColorTransition { get; }
}
