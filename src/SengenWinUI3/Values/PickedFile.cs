namespace SengenWinUI3;

/// <summary>利用者が選んだファイル。</summary>
/// <param name="File">選んだファイルのフルパスを指す情報。</param>
public sealed record PickedFile(FileInfo File);
