namespace SengenWinUI3;

/// <summary>数の入力欄に入っている数。</summary>
public sealed record EnteredNumber
{
    /// <summary>有限でない値(NaN と無限大)を渡すと例外を投げる。空の欄は <see cref="EmptyNumber"/> で表す。</summary>
    public EnteredNumber(double number)
    {
        if (!double.IsFinite(number))
        {
            throw new ArgumentOutOfRangeException(nameof(number), number, "入力欄に入っている数は有限の数である");
        }
        Number = number;
    }

    /// <summary>入っている数。</summary>
    public double Number { get; }
}
