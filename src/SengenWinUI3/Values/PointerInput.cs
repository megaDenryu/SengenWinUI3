using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// マウス・ペン・指の出来事の中身。X と Y は出来事を受けた部品の左上からの長さである。
/// 出来事のたびに割り当てないよう構造体にした。値は、出来事が起きた時点の値を作るときに1回だけ読む。
/// <see cref="Handled"/> は、出来事の処理が同期で返るまでの間だけ効く。
/// </summary>
public readonly struct PointerInput
{
    private readonly WinUI.UIElement 受けた部品の本物;
    private readonly Point 位置;
    private readonly EventHandledState 処理済みの札;

    private PointerInput(WinUI.Input.PointerRoutedEventArgs 元の出来事, WinUI.UIElement 受けた部品の本物, EventHandledState 処理済みの札)
    {
        this.受けた部品の本物 = 受けた部品の本物;
        this.処理済みの札 = 処理済みの札;
        Pointer = 元の出来事.Pointer;
        Microsoft.UI.Input.PointerPoint 点 = 元の出来事.GetCurrentPoint(受けた部品の本物);
        位置 = Point.FromWinUI(点.Position);
        IsLeftButtonPressed = 点.Properties.IsLeftButtonPressed;
        IsRightButtonPressed = 点.Properties.IsRightButtonPressed;
        IsMiddleButtonPressed = 点.Properties.IsMiddleButtonPressed;
        UpdateKind = 点.Properties.PointerUpdateKind.ToPointerUpdateKind();
        MouseWheelDelta = 点.Properties.MouseWheelDelta;
    }

    internal WinUI.Input.Pointer Pointer { get; }

    /// <summary>部品の左端からの横の位置。</summary>
    public Px X => 位置.X;

    /// <summary>部品の上端からの縦の位置。</summary>
    public Px Y => 位置.Y;

    /// <summary>部品の左上からの位置。<see cref="X"/> と <see cref="Y"/> を1つにまとめた値である。</summary>
    public Point Position => 位置;

    /// <summary>左のボタンが押されているか。</summary>
    public bool IsLeftButtonPressed { get; }

    /// <summary>右のボタンが押されているか。</summary>
    public bool IsRightButtonPressed { get; }

    /// <summary>真ん中のボタンが押されているか。</summary>
    public bool IsMiddleButtonPressed { get; }

    /// <summary>この出来事を起こしたボタンの変化。ボタンの押下と離しの出来事では、どのボタンかが分かる。</summary>
    public PointerUpdateKind UpdateKind { get; }

    /// <summary>ホイールの回転の量。奥へ回すと正、手前へ回すと負になる。ホイールの出来事でなければ 0 になる。</summary>
    public int MouseWheelDelta { get; }

    /// <summary>
    /// true にすると、この出来事を親の部品へ伝えない。出来事の処理が返るまでに書く。await の後に書いても効かず、Trace の警告を出す。
    /// </summary>
    public bool Handled
    {
        get => 処理済みの札.Handled;
        set => 処理済みの札.Set(value, nameof(PointerInput));
    }

    /// <summary>
    /// 出来事が起きたときのポインターの位置を、<paramref name="relativeTo"/> の左上からの長さで返す。<paramref name="relativeTo"/> は、出来事を受けた部品と同じ木に入っている部品にする。
    /// 出来事を受けた部品の位置から求めるので、出来事の処理が返った後に呼んでも、出来事が起きたときの位置を返す。
    /// </summary>
    public Point GetPosition(Node relativeTo)
    {
        relativeTo.ThrowIfDestroyed();
        Windows.Foundation.Point 写した位置 = 受けた部品の本物.TransformToVisual(relativeTo.Element).TransformPoint(位置.ToWinUI());
        return Point.FromWinUI(写した位置);
    }

    // 出来事の処理を呼び、返ったら Handled を引数へ書く。処理が例外を投げても書く。
    internal static void Dispatch(WinUI.Input.PointerRoutedEventArgs 出来事, WinUI.UIElement 受けた部品の本物, Action<PointerInput> handler) =>
        EventHandledState.Lend(new Call(出来事, 受けた部品の本物, handler));

    private readonly struct Call(WinUI.Input.PointerRoutedEventArgs 出来事, WinUI.UIElement 受けた部品の本物, Action<PointerInput> handler) : IHandledDispatch
    {
        public bool Handled
        {
            get => 出来事.Handled;
            set => 出来事.Handled = value;
        }

        public void Invoke(EventHandledState 札) => handler(new PointerInput(出来事, 受けた部品の本物, 札));
    }
}
