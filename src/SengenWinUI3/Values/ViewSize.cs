namespace SengenWinUI3;

/// <summary>部品が画面で占める幅と高さ。</summary>
public readonly record struct ViewSize(Px Width, Px Height)
{
    /// <summary>幅と高さの半分の位置。左上を原点にした中心である。</summary>
    public Point Center => new(Width / 2, Height / 2);
}
