namespace SengenWinUI3;

/// <summary>WinUI が大きさと位置に使う単位(画面の拡大率で物理の画素へ換算される前の画素)の長さ。<c>12.Px</c> と書ける。</summary>
public readonly record struct Px(double Value)
{
    /// <summary>長さ 0。</summary>
    public static Px Zero => new(0.0);

    /// <summary>2つの長さの和。</summary>
    public static Px operator +(Px left, Px right) => new(left.Value + right.Value);

    /// <summary>2つの長さの差。</summary>
    public static Px operator -(Px left, Px right) => new(left.Value - right.Value);

    /// <summary>符号を反転した長さ。</summary>
    public static Px operator -(Px value) => new(-value.Value);

    /// <summary>長さを数倍にした長さ。</summary>
    public static Px operator *(Px length, double factor) => new(length.Value * factor);

    /// <summary>長さを数倍にした長さ。</summary>
    public static Px operator *(double factor, Px length) => new(factor * length.Value);

    /// <summary>長さを数で割った長さ。</summary>
    public static Px operator /(Px length, double divisor) => new(length.Value / divisor);

    /// <summary>2つの長さの比。単位の無い数になる。</summary>
    public static double operator /(Px dividend, Px divisor) => dividend.Value / divisor.Value;

    /// <summary>左の長さが右より短いか。</summary>
    public static bool operator <(Px left, Px right) => left.Value < right.Value;

    /// <summary>左の長さが右より長いか。</summary>
    public static bool operator >(Px left, Px right) => left.Value > right.Value;

    /// <summary>左の長さが右以下か。</summary>
    public static bool operator <=(Px left, Px right) => left.Value <= right.Value;

    /// <summary>左の長さが右以上か。</summary>
    public static bool operator >=(Px left, Px right) => left.Value >= right.Value;

    /// <summary>2つの長さのうち長いほう。</summary>
    public static Px Max(Px left, Px right) => new(Math.Max(left.Value, right.Value));

    /// <summary>2つの長さのうち短いほう。</summary>
    public static Px Min(Px left, Px right) => new(Math.Min(left.Value, right.Value));
}
