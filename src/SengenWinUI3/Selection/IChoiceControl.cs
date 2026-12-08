using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 1つを選ぶ WinUI の部品(Selector の派生と RadioButtons)の、項目のコレクション・選んでいる位置・選択の出来事を同じ形で見せる。
// WinUI の側で Selector と RadioButtons が同じ名前の3つを別々に持つ違いは、この型の実装2つだけが知る。
internal interface IChoiceControl
{
    IList<object> Items { get; }

    int SelectedPosition { get; set; } // WinUI の位置。未選択は -1

    void SubscribeSelectionChanged(WinUI.Controls.SelectionChangedEventHandler handler);

    void UnsubscribeSelectionChanged(WinUI.Controls.SelectionChangedEventHandler handler);
}
