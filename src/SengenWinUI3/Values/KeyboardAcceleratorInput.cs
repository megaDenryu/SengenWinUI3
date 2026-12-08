using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>キーの組み合わせが押された出来事の中身。出来事のたびに割り当てないよう構造体にした。<see cref="Handled"/> は、出来事の処理が同期で返るまでの間だけ効く。</summary>
public readonly struct KeyboardAcceleratorInput
{
    private readonly EventHandledState 処理済みの札;

    private KeyboardAcceleratorInput(EventHandledState 処理済みの札) => this.処理済みの札 = 処理済みの札;

    /// <summary>
    /// true にすると、この出来事をほかの処理へ伝えない。出来事の処理が返るまでに書く。await の後に書いても効かず、Trace の警告を出す。
    /// </summary>
    public bool Handled
    {
        get => 処理済みの札.Handled;
        set => 処理済みの札.Set(value, nameof(KeyboardAcceleratorInput));
    }

    // 出来事の処理を呼び、返ったら Handled を引数へ書く。処理が例外を投げても書く。
    internal static void Dispatch(WinUI.Input.KeyboardAcceleratorInvokedEventArgs 出来事, Action<KeyboardAcceleratorInput> handler) => EventHandledState.Lend(new Call(出来事, handler));

    private readonly struct Call(WinUI.Input.KeyboardAcceleratorInvokedEventArgs 出来事, Action<KeyboardAcceleratorInput> handler) : IHandledDispatch
    {
        public bool Handled
        {
            get => 出来事.Handled;
            set => 出来事.Handled = value;
        }

        public void Invoke(EventHandledState 札) => handler(new KeyboardAcceleratorInput(札));
    }
}
