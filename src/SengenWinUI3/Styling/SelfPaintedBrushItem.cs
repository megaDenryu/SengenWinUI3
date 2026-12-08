using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 部品の中の書き手(IBrushWriter)へ当てる色の項目。項目の印と、その項目を Style から読む処理を組にする。
// 本物へ直接書かない理由は、書き手が色の遷移や塗りの土台を、部品の1か所で決めるためである。
internal sealed class SelfPaintedBrushItem
{
    internal static readonly SelfPaintedBrushItem BorderBrush = new(StyleItems.BorderBrush, static 見た目 => 見た目.CachedBorderBrush());
    internal static readonly SelfPaintedBrushItem Foreground = new(StyleItems.Foreground, static 見た目 => 見た目.CachedForeground());
    internal static readonly SelfPaintedBrushItem Fill = new(StyleItems.Fill, static 見た目 => 見た目.CachedFill());

    private readonly Func<Style, WinUI.Media.Brush?> 見た目から読む;

    private SelfPaintedBrushItem(StyleItems items, Func<Style, WinUI.Media.Brush?> 見た目から読む)
    {
        Items = items;
        this.見た目から読む = 見た目から読む;
    }

    internal StyleItems Items { get; } // この項目の印

    // 指定があれば書き手へ渡す。指定が無い(null の)項目は当てない。
    internal void Apply(Style style, IBrushWriter 書き手)
    {
        if (見た目から読む(style) is { } ブラシ)
        {
            書き手.Put(ブラシ);
        }
    }
}
