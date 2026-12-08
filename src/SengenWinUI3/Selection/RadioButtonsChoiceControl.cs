using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// RadioButtons の本物の選ぶ口。WinUI の RadioButtons は Selector の派生でないので、Selector と同じ名前の3つを自分で持つ。
internal sealed class RadioButtonsChoiceControl(WinUI.Controls.RadioButtons 本物) : IChoiceControl
{
    public IList<object> Items => 本物.Items;

    public int SelectedPosition
    {
        get => 本物.SelectedIndex;
        set => 本物.SelectedIndex = value;
    }

    public void SubscribeSelectionChanged(WinUI.Controls.SelectionChangedEventHandler handler) => 本物.SelectionChanged += handler;

    public void UnsubscribeSelectionChanged(WinUI.Controls.SelectionChangedEventHandler handler) => 本物.SelectionChanged -= handler;
}
