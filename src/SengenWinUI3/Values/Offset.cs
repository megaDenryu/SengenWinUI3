using System.Numerics;

namespace SengenWinUI3;

/// <summary>ある位置から別の位置への差。横は右、縦は下が正である。Popup の基準からのずれ・Translation のずれ・影のずれに使う。</summary>
public readonly record struct Offset(Px X, Px Y)
{
    /// <summary>ずれが無いこと。</summary>
    public static Offset Zero => new(Px.Zero, Px.Zero);

    /// <summary>2つのずれの和。</summary>
    public static Offset operator +(Offset left, Offset right) => new(left.X + right.X, left.Y + right.Y);

    /// <summary>2つのずれの差。</summary>
    public static Offset operator -(Offset left, Offset right) => new(left.X - right.X, left.Y - right.Y);

    /// <summary>向きを反転したずれ。</summary>
    public static Offset operator -(Offset value) => new(-value.X, -value.Y);

    /// <summary>ずれを数倍にしたずれ。</summary>
    public static Offset operator *(Offset offset, double factor) => new(offset.X * factor, offset.Y * factor);

    // 奥行きの成分 z は、ずれが持たないので呼び手が決める。
    internal Vector3 ToVector3(float z) => new(float.CreateChecked(X.Value), float.CreateChecked(Y.Value), z);
}
