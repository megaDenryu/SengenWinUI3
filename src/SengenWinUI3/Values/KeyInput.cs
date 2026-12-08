using Microsoft.UI.Input;
using Windows.System;
using Windows.UI.Core;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// キーが押された出来事の中身。出来事のたびに割り当てないよう構造体にした。押されたキーと修飾キーの状態は、出来事が起きた時点の値を作るときに読む。
/// <see cref="Handled"/> は、出来事の処理が同期で返るまでの間だけ効く。
/// </summary>
public readonly struct KeyInput
{
    private readonly object? 最初に受けた本物;
    private readonly EventHandledState 処理済みの札;

    private KeyInput(WinUI.Input.KeyRoutedEventArgs 元の出来事, EventHandledState 処理済みの札)
    {
        最初に受けた本物 = 元の出来事.OriginalSource;
        this.処理済みの札 = 処理済みの札;
        Key = 元の出来事.Key.ToKey();
        IsShiftKeyDown = 押されているか(VirtualKey.Shift);
        IsControlKeyDown = 押されているか(VirtualKey.Control);
        IsMenuKeyDown = 元の出来事.KeyStatus.IsMenuKeyDown;
    }

    /// <summary>押されたキー。<see cref="SengenWinUI3.Key"/> に無いキーなら null。</summary>
    public Key? Key { get; }

    /// <summary>Shift キーが押されたままか。</summary>
    public bool IsShiftKeyDown { get; }

    /// <summary>Ctrl キーが押されたままか。</summary>
    public bool IsControlKeyDown { get; }

    /// <summary>Alt キーが押されたままか。</summary>
    public bool IsMenuKeyDown { get; }

    /// <summary>
    /// true にすると、この出来事を親の部品へ伝えない。出来事の処理が返るまでに書く。await の後に書いても効かず、Trace の警告を出す。
    /// </summary>
    public bool Handled
    {
        get => 処理済みの札.Handled;
        set => 処理済みの札.Set(value, nameof(KeyInput));
    }

    /// <summary>このキーの出来事を最初に受けたのが <paramref name="node"/> 自身か。<paramref name="node"/> の中の部品が受けた出来事なら false になる。</summary>
    public bool IsOriginalSource(Node node)
    {
        node.ThrowIfDestroyed();
        return ReferenceEquals(最初に受けた本物, node.Element);
    }

    // 出来事の処理を呼び、返ったら Handled を引数へ書く。処理が例外を投げても書く。
    internal static void Dispatch(WinUI.Input.KeyRoutedEventArgs 出来事, Action<KeyInput> handler) => EventHandledState.Lend(new Call(出来事, handler));

    private readonly struct Call(WinUI.Input.KeyRoutedEventArgs 出来事, Action<KeyInput> handler) : IHandledDispatch
    {
        public bool Handled
        {
            get => 出来事.Handled;
            set => 出来事.Handled = value;
        }

        public void Invoke(EventHandledState 札) => handler(new KeyInput(出来事, 札));
    }

    private static bool 押されているか(VirtualKey キー) =>
        (InputKeyboardSource.GetKeyStateForCurrentThread(キー) & CoreVirtualKeyStates.Down) == CoreVirtualKeyStates.Down;
}
