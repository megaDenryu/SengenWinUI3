namespace SengenWinUI3;

/// <summary><see cref="SecondaryWindow"/> の閉じようとしたときの処理が返す答え。閉じるか、閉じずに残すか。</summary>
public enum WindowClosingDecision
{
    /// <summary>閉じる。根の部品は破棄される。</summary>
    Close,

    /// <summary>閉じるのを取り消し、ウインドウを残す。</summary>
    KeepOpen,
}
