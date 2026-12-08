using System.Numerics;

namespace SengenWinUI3;

/// <summary>横と縦の2つの長さで表す位置。横は右、縦は下が正である。Line の端・CenterPoint・PointerInput.GetPosition の戻り値に使う。位置どうしは足せないので、位置の差は <see cref="Offset"/> で表す。</summary>
public readonly record struct Point(Px X, Px Y)
{
    /// <summary>左の位置から右の位置へのずれ。</summary>
    public static Offset operator -(Point left, Point right) => new(left.X - right.X, left.Y - right.Y);

    /// <summary>位置をずれの分だけ動かした位置。</summary>
    public static Point operator +(Point point, Offset offset) => new(point.X + offset.X, point.Y + offset.Y);

    /// <summary>位置をずれの分だけ逆へ動かした位置。</summary>
    public static Point operator -(Point point, Offset offset) => new(point.X - offset.X, point.Y - offset.Y);

    internal Windows.Foundation.Point ToWinUI() => new(X.Value, Y.Value);

    internal static Point FromWinUI(Windows.Foundation.Point 位置) => new(new Px(位置.X), new Px(位置.Y));

    // 奥行きの成分 z は、位置が持たないので呼び手が決める。
    internal Vector3 ToVector3(float z) => new(float.CreateChecked(X.Value), float.CreateChecked(Y.Value), z);
}
