namespace SengenWinUI3;

/// <summary>主、2つ目、それ以外の閉じ方と、出せなかった・破棄で閉じた場合を区別する。</summary>
public union ContentDialogResult(ContentDialogPrimaryResult, ContentDialogSecondaryResult, ContentDialogCloseResult, ContentDialogNotShownResult, ContentDialogDestroyedResult);
