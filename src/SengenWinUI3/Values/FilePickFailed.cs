namespace SengenWinUI3;

/// <summary>ファイルを選ぶ画面を開けなかった結果。</summary>
/// <param name="Reason">開けなかった理由の文。</param>
public sealed record FilePickFailed(string Reason);
