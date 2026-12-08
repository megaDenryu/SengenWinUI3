namespace SengenWinUI3;

/// <summary>確認の画面の3つのボタン(主・2つ目・閉じる)の表示。3つとも名前を付けて指定するので、順序を取り違えない。</summary>
public sealed class ContentDialogButtons
{
    /// <summary>主の操作のボタン。</summary>
    public required ContentDialogButton Primary { get; init; }

    /// <summary>2つ目の操作のボタン。</summary>
    public required ContentDialogButton Secondary { get; init; }

    /// <summary>閉じるボタン。</summary>
    public required ContentDialogButton Close { get; init; }

    // 3つとも隠すと、利用者がボタンで閉じられない確認の画面になる。ContentDialog が作るときに確かめて警告にする。
    internal bool AllHidden => Primary.IsHidden && Secondary.IsHidden && Close.IsHidden;

    // 隠したボタンを既定にしても、WinUI は黙って無視し、Enter が効かない。ContentDialog が既定を決めるときに確かめて警告にする。None は既定を決めないので、隠したボタンに当たらない。
    internal bool IsHidden(ContentDialogDefaultButton defaultButton) => defaultButton switch
    {
        ContentDialogDefaultButton.None => false,
        ContentDialogDefaultButton.Primary => Primary.IsHidden,
        ContentDialogDefaultButton.Secondary => Secondary.IsHidden,
        ContentDialogDefaultButton.Close => Close.IsHidden,
        _ => throw new ArgumentOutOfRangeException(nameof(defaultButton), defaultButton, null),
    };
}
