namespace SengenWinUI3;

public static partial class UI
{
    /// <summary>単位を持たない数の入力欄であるため、数は double で受ける。空の欄から始めるときは value に <see cref="EmptyNumber"/> を渡す。Minimum・Maximum は double で受ける。 見た目は Style で指定する。</summary>
    public static NumberBox NumberBox(NumberBoxValue value, double minimum = double.MinValue, double maximum = double.MaxValue, Style? style = null) =>
        StyleIfGiven(new NumberBox(value, minimum, maximum), style);
}
