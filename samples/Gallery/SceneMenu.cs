using SengenWinUI3;
using static SengenWinUI3.UI;

namespace Gallery;

// 起動の引数で場面を選ばなかったときに見せる、場面の一覧。場面が増えても見られるよう、スクロールする。押した場面は SceneRun が開く。
internal sealed class SceneMenu(SceneRun 場面の進め方) : Component
{
    private static readonly Style 一覧の見た目 = new() { Padding = new Thickness(16.Px), Spacing = 8.Px };

    protected override Node Build() => (
        ScrollViewer(
            StackPanel(一覧の見た目).Children(
                SceneCatalog.SceneTypes.Select(場面の型 => Button(場面の型.Name).OnClick(() => 場面の進め方.Open(場面の型)))))
    );
}
