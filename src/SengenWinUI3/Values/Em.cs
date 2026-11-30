namespace SengenWinUI3;

/// <summary>文字の大きさを 1 とする長さ(タイポグラフィの単位 em)。文字と文字の間隔に使う。<c>new Em(0.04)</c> は CSS の <c>0.04em</c> と同じで、字を詰めるときは負の値を渡す。</summary>
public readonly record struct Em
{
    /// <summary>有限でない値(NaN と無限大)を渡すと例外を投げる。負の値は許す。</summary>
    public Em(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "em の値は有限の数である");
        }
        Value = value;
    }

    /// <summary>文字の大きさに対する倍率。</summary>
    public double Value { get; }

    // WinUI の CharacterSpacing は、文字の大きさの 1000 分の 1 を 1 とする整数である。
    internal int ToCharacterSpacing() => int.CreateSaturating(Math.Round(Value * 1000.0));
}
