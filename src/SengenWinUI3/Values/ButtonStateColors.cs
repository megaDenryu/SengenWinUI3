namespace SengenWinUI3;

/// <summary>ボタンの1つの状態(ふだん・重ねた・押した・押せない)の背景・文字・枠線の塗り。null の項目は既定の色のままにする。</summary>
public readonly record struct ButtonStateColors
{
    /// <summary>背景の塗り。</summary>
    public Brush? Background { get; init; }
    /// <summary>文字の塗り。</summary>
    public Brush? Foreground { get; init; }
    /// <summary>枠線の塗り。</summary>
    public Brush? BorderBrush { get; init; }

    // 資源名は「部品の種類 + 項目 + 状態の末尾」(ButtonBackgroundPointerOver など)。
    internal void WriteTo(LightweightResourceTarget 書き先, string 状態の末尾)
    {
        書き先.Put(LightweightResourceItems.Background, 状態の末尾, Background);
        書き先.Put(LightweightResourceItems.Foreground, 状態の末尾, Foreground);
        書き先.Put(LightweightResourceItems.BorderBrush, 状態の末尾, BorderBrush);
    }
}
