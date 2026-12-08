using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 3つ目の状態(null)を持たない、WinUI の ToggleButton(CheckBox を含む)の押し込みの値。
// 本物の IsChecked は bool? なので、IsChecked == true で bool へ読む読み方は、IsThreeState を false にしたときだけ正しい。前提の設定と読み方をこの型に1組で持たせ、片方だけを書く部品を作れなくする。
internal sealed class CheckedValue
{
    private static readonly EventBinding<WinUI.Controls.Primitives.ToggleButton, WinUI.RoutedEventHandler, EventArgs> 変更の出来事 = new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(EventArgs.Empty),
        static (本物, ハンドラ) => { 本物.Checked += ハンドラ; 本物.Unchecked += ハンドラ; },
        static (本物, ハンドラ) => { 本物.Checked -= ハンドラ; 本物.Unchecked -= ハンドラ; });

    private readonly WinUI.Controls.Primitives.ToggleButton 本物;
    private readonly InputValue<bool> 入っているか;

    private CheckedValue(WinUI.Controls.Primitives.ToggleButton 本物, InputValue<bool> 入っているか)
    {
        this.本物 = 本物;
        this.入っているか = 入っているか;
    }

    // 3つ目の状態を持たない設定を本物へ書いてから、初期値を本物へ設定する。
    internal static CheckedValue Create(WinUI.Controls.Primitives.ToggleButton 本物, bool 初期値)
    {
        本物.IsThreeState = false;
        InputValue<bool> 入っているか = InputValue.Create(本物, 初期値,
            static 本物 => 本物.IsChecked == true,
            static (本物, 値) => 本物.IsChecked = 値);
        return new CheckedValue(本物, 入っているか);
    }

    internal void Set(bool value) => 入っているか.Set(value);

    // 入っているか切れているかが変わる出来事を配線する。本物から今の値を読み直し、利用者の変更のときだけ知らせる。
    internal void WireChanged(ILifetimeOwner 持ち主, string 出来事の名前, Action<bool> 知らせる先) =>
        持ち主.WireEvent(出来事の名前, 本物, 変更の出来事, () => 入っているか.NotifyIfUserChange(知らせる先));
}
