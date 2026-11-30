using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>本物が背景の色の遷移(BackgroundTransition)を持つ部品の目印。<see cref="Border"/>・<see cref="Grid"/>・<see cref="StackPanel"/>・<see cref="Canvas"/>・<see cref="LayoutPanel"/> が持つ。SengenWinUI3 の外からは実装できない。</summary>
public interface IBackgroundTransitionNode
{
    internal WinUI.BrushTransition? BackgroundTransition { set; }
}
