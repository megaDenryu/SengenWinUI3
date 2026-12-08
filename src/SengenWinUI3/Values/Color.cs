namespace SengenWinUI3;

/// <summary>不透明度と赤・緑・青の4つの成分(0〜255)で表す色。</summary>
public readonly record struct Color(byte A, byte R, byte G, byte B)
{
    /// <summary>完全な透明(不透明度 0)。</summary>
    public static Color Transparent => new(0, 0, 0, 0);

    internal Windows.UI.Color ToWinUI() => Windows.UI.Color.FromArgb(A, R, G, B);

    internal static Color FromWinUI(Windows.UI.Color 値) => new(値.A, 値.R, 値.G, 値.B);
}
