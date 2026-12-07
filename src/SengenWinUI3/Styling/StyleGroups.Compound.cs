using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 2つ以上の項目を1つの組で当てる群の作り手。印と読む項目を1か所に置き、部品ごとの Style ファイルには本物へ置く処理だけを渡させる。
internal static partial class StyleGroups
{
    internal static IStyleGroup<TElement> ContentAlignment<TElement>(
        Action<TElement, WinUI.HorizontalAlignment> 横を置く,
        Action<TElement, WinUI.VerticalAlignment> 縦を置く) => new StyleGroup<TElement>(
        StyleItems.HorizontalContentAlignment | StyleItems.VerticalContentAlignment,
        (見た目, 本物) =>
        {
            if (見た目.HorizontalContentAlignment is { } 横の寄せ方) 横を置く(本物, 横の寄せ方.ToWinUI());
            if (見た目.VerticalContentAlignment is { } 縦の寄せ方) 縦を置く(本物, 縦の寄せ方.ToWinUI());
        });

    internal static IStyleGroup<TElement> GridSpacing<TElement>(
        Action<TElement, double> 行の間隔を置く,
        Action<TElement, double> 列の間隔を置く) => new StyleGroup<TElement>(
        StyleItems.RowSpacing | StyleItems.ColumnSpacing,
        (見た目, 本物) =>
        {
            if (見た目.RowSpacing is { } 行の間隔) 行の間隔を置く(本物, 行の間隔.Value);
            if (見た目.ColumnSpacing is { } 列の間隔) 列の間隔を置く(本物, 列の間隔.Value);
        });

    internal static IStyleGroup<TElement> OrientationAndSpacing<TElement>(
        Action<TElement, WinUI.Controls.Orientation> 向きを置く,
        Action<TElement, double> 間隔を置く) => new StyleGroup<TElement>(
        StyleItems.Orientation | StyleItems.Spacing,
        (見た目, 本物) =>
        {
            if (見た目.Orientation is { } 向き) 向きを置く(本物, 向き.ToWinUI());
            if (見た目.Spacing is { } 間隔) 間隔を置く(本物, 間隔.Value);
        });

    internal static IStyleGroup<TElement> TextWrapAndSelection<TElement>(
        Action<TElement, WinUI.TextWrapping> 折り返しを置く,
        Action<TElement, bool> 選べるかを置く,
        Action<TElement, double> 行の高さを置く) => new StyleGroup<TElement>(
        StyleItems.TextWrapping | StyleItems.IsTextSelectionEnabled | StyleItems.LineHeight,
        (見た目, 本物) =>
        {
            if (見た目.TextWrapping is { } 折り返し方) 折り返しを置く(本物, 折り返し方.ToWinUI());
            if (見た目.IsTextSelectionEnabled is { } 選べるか) 選べるかを置く(本物, 選べるか);
            if (見た目.LineHeight is { } 行の高さ) 行の高さを置く(本物, 行の高さ.Value);
        });

    internal static IStyleGroup<TElement> TextAlignmentAndTrimming<TElement>(
        Action<TElement, WinUI.TextAlignment> 寄せ方を置く,
        Action<TElement, WinUI.TextTrimming> 切り詰めを置く) => new StyleGroup<TElement>(
        StyleItems.TextAlignment | StyleItems.TextTrimming,
        (見た目, 本物) =>
        {
            if (見た目.TextAlignment is { } 寄せ方) 寄せ方を置く(本物, 寄せ方.ToWinUI());
            if (見た目.TextTrimming is { } 切り詰め方) 切り詰めを置く(本物, 切り詰め方.ToWinUI());
        });
}
