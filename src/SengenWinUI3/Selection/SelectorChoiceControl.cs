using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// ComboBox と ListView の本物(Selector の派生)の選ぶ口。
internal sealed class SelectorChoiceControl(WinUI.Controls.Primitives.Selector 本物) : IChoiceControl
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
