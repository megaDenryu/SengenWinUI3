using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// 部品の見た目。全部の項目が null を許し、null の項目は当てない。<c>static readonly Style</c> の定数に名前を付けて共有し、<see cref="With"/> で派生を作る。
/// 部品が持たない項目を null でなくした Style をその部品へ当てると、例外を投げる。
/// </summary>
public sealed class Style
{
    // 注意: 項目を足すときは、宣言の init で印を付け(他の項目と同じ形)、With にも足す。With に足さないと、派生でその項目が消える。印を付けないと、その項目を持たない部品へ当てても例外にならない
    private readonly StyleResources ブラシとフォント = new();
    private StyleItems 指定した項目;

    /// <summary>幅。</summary>
    public Px? Width { get; init => field = 印を付けて置く(value, StyleItems.Width); }
    /// <summary>高さ。</summary>
    public Px? Height { get; init => field = 印を付けて置く(value, StyleItems.Height); }
    /// <summary>最小の幅。</summary>
    public Px? MinWidth { get; init => field = 印を付けて置く(value, StyleItems.MinWidth); }
    /// <summary>最大の幅。</summary>
    public Px? MaxWidth { get; init => field = 印を付けて置く(value, StyleItems.MaxWidth); }
    /// <summary>最小の高さ。</summary>
    public Px? MinHeight { get; init => field = 印を付けて置く(value, StyleItems.MinHeight); }
    /// <summary>最大の高さ。</summary>
    public Px? MaxHeight { get; init => field = 印を付けて置く(value, StyleItems.MaxHeight); }
    /// <summary>外側の余白。</summary>
    public Thickness? Margin { get; init => field = 印を付けて置く(value, StyleItems.Margin); }
    /// <summary>内側の余白。</summary>
    public Thickness? Padding { get; init => field = 印を付けて置く(value, StyleItems.Padding); }
    /// <summary>親から与えられた幅の中での横の寄せ方。</summary>
    public HorizontalAlignment? HorizontalAlignment { get; init => field = 印を付けて置く(value, StyleItems.HorizontalAlignment); }
    /// <summary>親から与えられた高さの中での縦の寄せ方。</summary>
    public VerticalAlignment? VerticalAlignment { get; init => field = 印を付けて置く(value, StyleItems.VerticalAlignment); }
    /// <summary>子を並べる向き(StackPanel)。</summary>
    public Orientation? Orientation { get; init => field = 印を付けて置く(value, StyleItems.Orientation); }
    /// <summary>子と子の間隔(StackPanel)。</summary>
    public Px? Spacing { get; init => field = 印を付けて置く(value, StyleItems.Spacing); }
    /// <summary>背景の塗り。</summary>
    public Brush? Background { get; init => field = 印を付けて置く(value, StyleItems.Background); }
    /// <summary>文字の塗り。</summary>
    public Brush? Foreground { get; init => field = 印を付けて置く(value, StyleItems.Foreground); }
    /// <summary>枠線の塗り。</summary>
    public Brush? BorderBrush { get; init => field = 印を付けて置く(value, StyleItems.BorderBrush); }
    /// <summary>枠線の太さ。</summary>
    public Thickness? BorderThickness { get; init => field = 印を付けて置く(value, StyleItems.BorderThickness); }
    /// <summary>角の丸み。<c>8.Px</c> と書くと四隅が同じ半径になり、<see cref="PerCornerRadius"/> を渡すと四隅で別々の半径になる。</summary>
    public CornerRadius? CornerRadius { get; init => field = 印を付けて置く(value, StyleItems.CornerRadius); }
    /// <summary>文字の大きさ。</summary>
    public Px? FontSize { get; init => field = 印を付けて置く(value, StyleItems.FontSize); }
    /// <summary>文字の太さ。</summary>
    public FontWeight? FontWeight { get; init => field = 印を付けて置く(value, StyleItems.FontWeight); }
    /// <summary>幅に収まらない文字の折り返し方(TextBlock)。</summary>
    public TextWrapping? TextWrapping { get; init => field = 印を付けて置く(value, StyleItems.TextWrapping); }
    /// <summary>利用者が文字を選んで写せるか(TextBlock)。</summary>
    public bool? IsTextSelectionEnabled { get; init => field = 印を付けて置く(value, StyleItems.IsTextSelectionEnabled); }
    /// <summary>文字の行を幅の中で寄せる位置(TextBlock)。</summary>
    public TextAlignment? TextAlignment { get; init => field = 印を付けて置く(value, StyleItems.TextAlignment); }
    /// <summary>幅に収まらない文字のはみ出しの切り詰め方(TextBlock)。</summary>
    public TextTrimming? TextTrimming { get; init => field = 印を付けて置く(value, StyleItems.TextTrimming); }
    /// <summary>文字の1行の高さ(TextBlock)。</summary>
    public Px? LineHeight { get; init => field = 印を付けて置く(value, StyleItems.LineHeight); }
    /// <summary>文字と文字の間隔。文字の大きさに対する倍率で、負の値は詰める(TextBlock と Control の部品)。</summary>
    public Em? CharacterSpacing { get; init => field = 印を付けて置く(value, StyleItems.CharacterSpacing); }
    /// <summary>不透明度。</summary>
    public Ratio? Opacity { get; init => field = 印を付けて置く(value, StyleItems.Opacity); }
    /// <summary>Grid の行の間隔。</summary>
    public Px? RowSpacing { get; init => field = 印を付けて置く(value, StyleItems.RowSpacing); }
    /// <summary>Grid の列の間隔。</summary>
    public Px? ColumnSpacing { get; init => field = 印を付けて置く(value, StyleItems.ColumnSpacing); }
    /// <summary>Control の中身の横の寄せ方。</summary>
    public HorizontalAlignment? HorizontalContentAlignment { get; init => field = 印を付けて置く(value, StyleItems.HorizontalContentAlignment); }
    /// <summary>Control の中身の縦の寄せ方。</summary>
    public VerticalAlignment? VerticalContentAlignment { get; init => field = 印を付けて置く(value, StyleItems.VerticalContentAlignment); }
    /// <summary>フォント名か、フォントのリソースを指定する文字列。</summary>
    public string? FontFamily { get; init => field = 印を付けて置く(value, StyleItems.FontFamily); }
    /// <summary>図形の内側の塗り。</summary>
    public Brush? Fill { get; init => field = 印を付けて置く(value, StyleItems.Fill); }
    /// <summary>図形の輪郭の塗り。</summary>
    public Brush? Stroke { get; init => field = 印を付けて置く(value, StyleItems.Stroke); }
    /// <summary>図形の輪郭の太さ。</summary>
    public Px? StrokeThickness { get; init => field = 印を付けて置く(value, StyleItems.StrokeThickness); }
    /// <summary>図形の輪郭の線の端の形。始点と終点の両方に当てる。</summary>
    public PenLineCap? StrokeLineCap { get; init => field = 印を付けて置く(value, StyleItems.StrokeLineCap); }
    /// <summary>図形の輪郭の線が折れる角の形。</summary>
    public PenLineJoin? StrokeLineJoin { get; init => field = 印を付けて置く(value, StyleItems.StrokeLineJoin); }

    /// <summary>この Style に、<paramref name="overlay"/> の null でない項目を上書きした新しい Style を返す。</summary>
    public Style With(Style overlay) => new()
    {
        Width = overlay.Width ?? Width,
        Height = overlay.Height ?? Height,
        MinWidth = overlay.MinWidth ?? MinWidth,
        MaxWidth = overlay.MaxWidth ?? MaxWidth,
        MinHeight = overlay.MinHeight ?? MinHeight,
        MaxHeight = overlay.MaxHeight ?? MaxHeight,
        Margin = overlay.Margin ?? Margin,
        Padding = overlay.Padding ?? Padding,
        HorizontalAlignment = overlay.HorizontalAlignment ?? HorizontalAlignment,
        VerticalAlignment = overlay.VerticalAlignment ?? VerticalAlignment,
        Orientation = overlay.Orientation ?? Orientation,
        Spacing = overlay.Spacing ?? Spacing,
        Background = overlay.Background ?? Background,
        Foreground = overlay.Foreground ?? Foreground,
        BorderBrush = overlay.BorderBrush ?? BorderBrush,
        BorderThickness = overlay.BorderThickness ?? BorderThickness,
        CornerRadius = overlay.CornerRadius ?? CornerRadius,
        FontSize = overlay.FontSize ?? FontSize,
        FontWeight = overlay.FontWeight ?? FontWeight,
        TextWrapping = overlay.TextWrapping ?? TextWrapping,
        IsTextSelectionEnabled = overlay.IsTextSelectionEnabled ?? IsTextSelectionEnabled,
        TextAlignment = overlay.TextAlignment ?? TextAlignment,
        TextTrimming = overlay.TextTrimming ?? TextTrimming,
        LineHeight = overlay.LineHeight ?? LineHeight,
        CharacterSpacing = overlay.CharacterSpacing ?? CharacterSpacing,
        Opacity = overlay.Opacity ?? Opacity,
        RowSpacing = overlay.RowSpacing ?? RowSpacing,
        ColumnSpacing = overlay.ColumnSpacing ?? ColumnSpacing,
        HorizontalContentAlignment = overlay.HorizontalContentAlignment ?? HorizontalContentAlignment,
        VerticalContentAlignment = overlay.VerticalContentAlignment ?? VerticalContentAlignment,
        FontFamily = overlay.FontFamily ?? FontFamily,
        Fill = overlay.Fill ?? Fill,
        Stroke = overlay.Stroke ?? Stroke,
        StrokeThickness = overlay.StrokeThickness ?? StrokeThickness,
        StrokeLineCap = overlay.StrokeLineCap ?? StrokeLineCap,
        StrokeLineJoin = overlay.StrokeLineJoin ?? StrokeLineJoin,
    };

    internal WinUI.Media.Brush? CachedBackground() => ブラシとフォント.Background(Background);

    internal WinUI.Media.Brush? CachedForeground() => ブラシとフォント.Foreground(Foreground);

    internal WinUI.Media.Brush? CachedBorderBrush() => ブラシとフォント.BorderBrush(BorderBrush);

    internal WinUI.Media.Brush? CachedFill() => ブラシとフォント.Fill(Fill);

    internal WinUI.Media.Brush? CachedStroke() => ブラシとフォント.Stroke(Stroke);

    internal WinUI.Media.FontFamily? CachedFontFamily() => ブラシとフォント.FontFamily(FontFamily);

    internal void ThrowIfUnsupported(StyleItems 持つ項目, Node 部品)
    {
        StyleItems 持たない項目 = 指定した項目 & ~持つ項目;
        if (持たない項目 != StyleItems.None)
        {
            throw new InvalidOperationException($"{部品.GetType().Name} は Style の {持たない項目} を持たない");
        }
    }

    // 注意: 値を置くときの印は null のときに付けない。With は全部の項目へ null を含めて置くので、null で印を付けると With で作った Style が全部の項目を持つことになり、当てた部品で必ず例外になる。
    private T 印を付けて置く<T>(T 値, StyleItems 項目)
    {
        if (値 is not null) 指定した項目 |= 項目;
        return 値;
    }
}
