namespace SengenWinUI3;

/// <summary>表示中に確認の画面を破棄して閉じた結果。利用者が閉じたのではないので、待っていた側は閉じたときの処理を走らせない。</summary>
public sealed record ContentDialogDestroyedResult;
