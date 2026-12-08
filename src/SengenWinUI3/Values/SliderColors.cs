namespace SengenWinUI3;

/// <summary>Slider の線・値の側の線・つまみの塗り。押せるあいだの3つの状態(ふだん・重ねた・押した)に同じ塗りを置く。null の項目は既定の色のままにする。</summary>
public readonly record struct SliderColors : ILightweightColors
{
    private static readonly string[] 状態の末尾List = [LightweightResourceStates.Normal, LightweightResourceStates.PointerOver, LightweightResourceStates.Pressed];

    /// <summary>全体の線の塗り。</summary>
    public Brush? Track { get; init; }
    /// <summary>つまみより値の側の線の塗り。</summary>
    public Brush? TrackValue { get; init; }
    /// <summary>つまみの塗り。</summary>
    public Brush? Thumb { get; init; }

    void ILightweightColors.WriteTo(LightweightResourceTarget 書き先)
    {
        全ての状態へ書く(書き先, LightweightResourceItems.TrackFill, Track);
        全ての状態へ書く(書き先, LightweightResourceItems.TrackValueFill, TrackValue);
        全ての状態へ書く(書き先, LightweightResourceItems.ThumbBackground, Thumb);
    }

    // ブラシは1つ作り、3つの資源名で共有する。
    private static void 全ての状態へ書く(LightweightResourceTarget 書き先, string 項目, Brush? 塗り) =>
        書き先.PutAll([.. 状態の末尾List.Select(状態の末尾 => new LightweightResourceSlot(項目, 状態の末尾))], 塗り);
}
