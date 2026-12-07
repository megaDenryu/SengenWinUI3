using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// <see cref="NonVirtualizingLayout"/> が子を測り、置くための入り口。子は追加した順の番号で指す。
/// 配置の呼び出し(<c>MeasureOverride</c> と <c>ArrangeOverride</c>)の間だけ使える。呼び出しごとに新しい入り口を渡し、呼び出しが終わると閉じるので、持ち出して後で使うと Trace の警告を出し、子には何もしない。
/// </summary>
public sealed class NonVirtualizingLayoutContext
{
    // 閉じた後は null。呼び出しが終わったかを、別の旗で持たずに、子を持つパネルがあるかどうかで表す。
    private WinUI.Controls.Panel? 本物;

    internal NonVirtualizingLayoutContext(WinUI.Controls.Panel 本物) => this.本物 = 本物;

    /// <summary>子の数。入り口が閉じた後は 0。</summary>
    public int ChildCount => 開いている本物(nameof(ChildCount))?.Children.Count ?? 0;

    /// <summary>子を <paramref name="availableSize"/> の中で測り、子が望む大きさを返す。長さを限らないときは <c>new Px(double.PositiveInfinity)</c> を渡す。入り口が閉じた後は何も測らず、大きさ 0 を返す。</summary>
    public ViewSize Measure(int index, ViewSize availableSize)
    {
        if (開いている本物(nameof(Measure)) is not { } パネル)
        {
            return 大きさ0;
        }
        WinUI.UIElement 子 = パネル.Children[index];
        子.Measure(new Windows.Foundation.Size(availableSize.Width.Value, availableSize.Height.Value));
        return 望む大きさ(子);
    }

    /// <summary>子を測った結果の、子が望む大きさ。入り口が閉じた後は大きさ 0 を返す。</summary>
    public ViewSize DesiredSize(int index) =>
        開いている本物(nameof(DesiredSize)) is { } パネル ? 望む大きさ(パネル.Children[index]) : 大きさ0;

    /// <summary>子を <paramref name="bounds"/> の場所に置く。入り口が閉じた後は何も置かない。</summary>
    public void Arrange(int index, Rect bounds) =>
        開いている本物(nameof(Arrange))?.Children[index].Arrange(bounds.ToWinUI());

    // 配置の呼び出しが終わったときに、パネルが呼ぶ。
    internal void Close() => 本物 = null;

    private static ViewSize 大きさ0 => new(new Px(0), new Px(0));

    private static ViewSize 望む大きさ(WinUI.UIElement 子)
    {
        Windows.Foundation.Size 大きさ = 子.DesiredSize;
        return new ViewSize(new Px(大きさ.Width), new Px(大きさ.Height));
    }

    // 閉じた後なら、警告を出して null を返す。
    private WinUI.Controls.Panel? 開いている本物(string 操作の名前)
    {
        if (本物 is { } パネル)
        {
            return パネル;
        }
        System.Diagnostics.Trace.TraceWarning($"{nameof(NonVirtualizingLayoutContext)} の {操作の名前} が、配置の呼び出しが終わった後に呼ばれた。何もしない");
        return null;
    }
}
