using Microsoft.UI.Xaml.Media;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Button と ToggleButton の既定のテンプレートは、根の ContentPresenter(名前 "ContentPresenter")に 0.083 秒の背景の色の遷移を持つ。この時間は資源で替えられないので、読み込まれたときに、根の ContentPresenter の遷移を替える。
// 時間を設定した後で読み込まれるたびに当てる(テンプレートは読み込みのたびに作り直されることがある)。読み込み済みなら、設定したときに当てる。
// 前提: UI スレッドで使う。
internal sealed class ButtonBackgroundTransition(WinUI.Controls.Control 本物)
{
    private const string 根の名前 = "ContentPresenter";

    private WinUI.BrushTransition? 遷移;

    internal void Set(WinUI.BrushTransition? 新しい遷移)
    {
        遷移 = 新しい遷移;
        if (本物.IsLoaded)
        {
            当てる();
        }
    }

    internal void ApplyOnLoaded() => 当てる();

    private void 当てる()
    {
        if (遷移 is null)
        {
            return;
        }
        本物.ApplyTemplate();
        if (VisualTreeHelper.GetChildrenCount(本物) > 0 && VisualTreeHelper.GetChild(本物, 0) is WinUI.Controls.ContentPresenter { Name: 根の名前 } 根)
        {
            根.BackgroundTransition = 遷移;
            return;
        }
        // 根が見つからなくても、画面を開けなくしない。遷移は置き換えず、既定の時間のまま進める。
        System.Diagnostics.Trace.TraceWarning($"{本物.GetType().Name} の既定のテンプレートの根に、名前が {根の名前} の ContentPresenter が見つからない。BackgroundTransition の時間を当てられず、既定の時間のままになる");
    }
}
