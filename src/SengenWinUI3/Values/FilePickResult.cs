namespace SengenWinUI3;

/// <summary>ファイルを選ばせた結果。選んだ・取り消した・開けなかったを区別する。</summary>
public union FilePickResult(PickedFile, FilePickCancelled, FilePickFailed);
