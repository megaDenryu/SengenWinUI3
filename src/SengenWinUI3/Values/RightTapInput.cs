using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>部品が右で押された(RightTapped)出来事の中身。出来事のたびに割り当てないよう構造体にした。<see cref="Handled"/> は、出来事の処理が同期で返るまでの間だけ効く。</summary>
public readonly struct RightTapInput
{
    private readonly EventHandledState 処理済みの札;

    private RightTapInput(EventHandledState 処理済みの札) => this.処理済みの札 = 処理済みの札;

    /// <summary>
    /// true にすると、この出来事を親の部品へ伝えない。出来事の処理が返るまでに書く。await の後に書いても効かず、Trace の警告を出す。
    /// </summary>
    public bool Handled
    {
        get => 処理済みの札.Handled;
        set => 処理済みの札.Set(value, nameof(RightTapInput));
    }

    // 出来事の処理を呼び、返ったら Handled を引数へ書く。処理が例外を投げても書く。
    internal static void Dispatch(WinUI.Input.RightTappedRoutedEventArgs 出来事, Action<RightTapInput> handler)
    {
        EventHandledState 札 = new(出来事.Handled);
        try
        {
            handler(new RightTapInput(札));
        }
        finally
        {
            出来事.Handled = 札.Complete();
        }
    }
}
