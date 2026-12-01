namespace SengenWinUI3;

/// <summary>数の入力欄が空か、数が入っているかを区別する。</summary>
public union NumberBoxValue(EmptyNumber, EnteredNumber)
{
    // WinUI は、空の欄の Value を NaN で表す。
    internal double ToWinUI() => this switch
    {
        EmptyNumber _ => double.NaN,
        EnteredNumber 入力 => 入力.Number,
    };

    // 無限大も、数として渡さず空として扱う。EnteredNumber は無限大を拒むので、変更の知らせの中で例外にしないためである。
    internal static NumberBoxValue FromWinUI(double value) =>
        double.IsFinite(value) ? new EnteredNumber(value) : new EmptyNumber();

    // 範囲の外の数は、WinUI が収める値と同じ範囲へ収める。空の欄は範囲の影響を受けない。
    internal NumberBoxValue ClampedTo(double minimum, double maximum) => this switch
    {
        EmptyNumber 空 => 空,
        EnteredNumber 入力 => new EnteredNumber(Math.Clamp(入力.Number, minimum, maximum)),
    };
}
