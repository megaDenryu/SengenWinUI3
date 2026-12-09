using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 3つ目の状態(null)を持たない、WinUI の ToggleButton(CheckBox を含む)の押し込みの値の作成口。
// 本物の IsChecked は bool? なので、IsChecked == true で bool へ読む読み方は、IsThreeState を false にしたときだけ正しい。前提の設定と読み方をこの作成口に1組で持たせ、片方だけを書く部品を作れなくする。
internal static class CheckedValue
{
    private static readonly EventBinding<WinUI.Controls.Primitives.ToggleButton, WinUI.RoutedEventHandler, EventArgs> 変更の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => { 本物.Checked += ハンドラ; 本物.Unchecked += ハンドラ; },
        static (本物, ハンドラ) => { 本物.Checked -= ハンドラ; 本物.Unchecked -= ハンドラ; });

    // 3つ目の状態を持たない設定を本物へ書いてから、初期値を本物へ設定する。
    internal static WiredInputValue<bool> Create(WinUI.Controls.Primitives.ToggleButton 本物, bool 初期値)
    {
        本物.IsThreeState = false;
        return WiredInputValue.Create(本物, 初期値,
            static 本物 => 本物.IsChecked == true,
            static (本物, 値) => 本物.IsChecked = 値,
            変更の出来事);
    }
}
