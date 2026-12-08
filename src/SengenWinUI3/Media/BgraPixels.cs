namespace SengenWinUI3;

/// <summary>
/// 画素から作る画像の元。1画素を青・緑・赤・不透明度の順に1バイトずつ持ち、左上から行ごとに続ける。色には不透明度を掛けてある。
/// 作る口は <see cref="TryFrom"/> だけであり、幅と高さが1以上で、バイト列の長さが幅 × 高さ × 4 と合うものだけを作る。
/// </summary>
public sealed record BgraPixels
{
    private BgraPixels(int width, int height, ReadOnlyMemory<byte> premultipliedBytes)
    {
        Width = width;
        Height = height;
        PremultipliedBytes = premultipliedBytes;
    }

    /// <summary>横の画素の数。1以上。</summary>
    public int Width { get; }

    /// <summary>縦の画素の数。1以上。</summary>
    public int Height { get; }

    /// <summary>不透明度を掛けた BGRA のバイト列。長さは幅 × 高さ × 4。</summary>
    public ReadOnlyMemory<byte> PremultipliedBytes { get; }

    /// <summary>幅と高さが1以上で、バイト列の長さが幅 × 高さ × 4 と合うかを確かめ、画像の元か失敗を返す。バイト列は写さずに持つ。</summary>
    public static BgraPixelsResult TryFrom(int width, int height, ReadOnlyMemory<byte> premultipliedBytes)
    {
        bool 合うか = width >= 1 && height >= 1 && premultipliedBytes.Length == 4L * width * height;
        return 合うか ? new BgraPixels(width, height, premultipliedBytes) : new BgraPixelsError(width, height, premultipliedBytes.Length);
    }
}
