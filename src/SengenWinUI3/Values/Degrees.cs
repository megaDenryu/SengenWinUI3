namespace SengenWinUI3;

/// <summary>角度(度)。時計回りが正である。回転に使う。<c>90.Degrees</c> と書ける。</summary>
public readonly record struct Degrees(double Value)
{
    /// <summary>2つの角度の和。</summary>
    public static Degrees operator +(Degrees left, Degrees right) => new(left.Value + right.Value);
}
