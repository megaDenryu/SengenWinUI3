using Microsoft.UI.Xaml.Media;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// Button と ToggleButton の既定のテンプレートは、根の ContentPresenter(名前 "ContentPresenter")に 0.083 秒の背景の色の遷移を持つ。この時間は資源で替えられないので、読み込まれたときに、根の ContentPresenter の遷移を替える。
// 時間を設定した後で読み込まれるたびに当てる(テンプレートは読み込みのたびに作り直されることがある)。読み込み済みなら、設定したときに当てる。
// 読み込みのたびに当てる配線は、作るとき(WireTo)にこの型が済ませるので、使う部品は配線を書き忘れられない。
// 前提: UI スレッドで使う。
internal sealed class ButtonBackgroundTransition
{
    private const string 根の名前 = "ContentPresenter";

    private readonly WinUI.Controls.Control 本物;
    private WinUI.BrushTransition? 遷移;

    private ButtonBackgroundTransition(WinUI.Controls.Control 本物) => this.本物 = 本物;

    // 読み込みの出来事へ配線し、解除を持ち主の破棄へ預ける。
    internal static ButtonBackgroundTransition WireTo(ILifetimeOwner 持ち主, WinUI.Controls.Control 本物)
    {
        ButtonBackgroundTransition 背景の遷移 = new(本物);
        持ち主.WireEventOfOwnElement<WinUI.FrameworkElement, WinUI.RoutedEventHandler>(本物, NodeEvents.Loaded, 背景の遷移.当てる);
        return 背景の遷移;
    }

    internal void Set(WinUI.BrushTransition? 新しい遷移)
    {
        遷移 = 新しい遷移;
        if (本物.IsLoaded)
        {
            当てる();
        }
    }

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
