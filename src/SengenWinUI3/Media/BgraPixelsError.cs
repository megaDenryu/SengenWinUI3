namespace SengenWinUI3;

/// <summary>幅か高さが1より小さいか、バイト列の長さ <see cref="ByteLength"/> が幅 × 高さ × 4 と合わない画素を、画像の元として指定した失敗。</summary>
public sealed record BgraPixelsError(int Width, int Height, int ByteLength);
