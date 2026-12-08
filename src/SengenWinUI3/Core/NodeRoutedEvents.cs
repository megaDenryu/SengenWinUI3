using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 経路つきの出来事の購読の定義。WinUI の AddHandler へ、処理済みの出来事も受けるかを渡して付ける。false の AddHandler は、ふつうの購読(+=)と同じである。
// ボタンのような子の部品は PointerPressed を処理済みにするので、true にしないと親に届かない。登録の鍵は出来事の名前であり、この引数の値で変わらない。
internal static class NodeRoutedEvents
{
    internal static EventBinding<WinUI.FrameworkElement, WinUI.Input.KeyEventHandler, WinUI.Input.KeyRoutedEventArgs> KeyUp(bool handledEventsToo) => new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(出来事),
        (本物, ハンドラ) => 購読する(本物, WinUI.UIElement.KeyUpEvent, ハンドラ, handledEventsToo));

    internal static EventBinding<WinUI.FrameworkElement, WinUI.Input.PointerEventHandler, WinUI.Input.PointerRoutedEventArgs> PointerPressed(bool handledEventsToo) =>
        ポインターの出来事(WinUI.UIElement.PointerPressedEvent, handledEventsToo);

    internal static EventBinding<WinUI.FrameworkElement, WinUI.Input.PointerEventHandler, WinUI.Input.PointerRoutedEventArgs> PointerReleased(bool handledEventsToo) =>
        ポインターの出来事(WinUI.UIElement.PointerReleasedEvent, handledEventsToo);

    internal static EventBinding<WinUI.FrameworkElement, WinUI.Input.PointerEventHandler, WinUI.Input.PointerRoutedEventArgs> PointerCaptureLost(bool handledEventsToo) =>
        ポインターの出来事(WinUI.UIElement.PointerCaptureLostEvent, handledEventsToo);

    internal static EventBinding<WinUI.FrameworkElement, WinUI.Input.PointerEventHandler, WinUI.Input.PointerRoutedEventArgs> PointerCanceled(bool handledEventsToo) =>
        ポインターの出来事(WinUI.UIElement.PointerCanceledEvent, handledEventsToo);

    private static EventBinding<WinUI.FrameworkElement, WinUI.Input.PointerEventHandler, WinUI.Input.PointerRoutedEventArgs> ポインターの出来事(WinUI.RoutedEvent 経路つきの出来事, bool handledEventsToo) => new(
        static (本物, 出来事を渡す) => (送信元, 出来事) => 出来事を渡す(出来事),
        (本物, ハンドラ) => 購読する(本物, 経路つきの出来事, ハンドラ, handledEventsToo));

    private static CallOnDispose 購読する(WinUI.FrameworkElement 本物, WinUI.RoutedEvent 経路つきの出来事, Delegate ハンドラ, bool handledEventsToo)
    {
        本物.AddHandler(経路つきの出来事, ハンドラ, handledEventsToo);
        return new CallOnDispose(() => 本物.RemoveHandler(経路つきの出来事, ハンドラ));
    }
}
