using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>Slider の線・値の側の線・つまみの塗り。押せるあいだの3つの状態(ふだん・重ねた・押した)に同じ塗りを置く。null の項目は既定の色のままにする。</summary>
public readonly record struct SliderColors
{
    private static readonly string[] 状態の末尾List = [LightweightResourceStates.Normal, LightweightResourceStates.PointerOver, LightweightResourceStates.Pressed];

    /// <summary>全体の線の塗り。</summary>
    public Brush? Track { get; init; }
    /// <summary>つまみより値の側の線の塗り。</summary>
    public Brush? TrackValue { get; init; }
    /// <summary>つまみの塗り。</summary>
    public Brush? Thumb { get; init; }

    internal void WriteTo(WinUI.FrameworkElement 本物)
    {
        全ての状態へ書く(本物, LightweightResourceItems.TrackFill, Track);
        全ての状態へ書く(本物, LightweightResourceItems.TrackValueFill, TrackValue);
        全ての状態へ書く(本物, LightweightResourceItems.ThumbBackground, Thumb);
    }

    // ブラシは1つ作り、3つの資源名で共有する。
    private static void 全ての状態へ書く(WinUI.FrameworkElement 本物, string 項目, Brush? 塗り) =>
        LightweightResources.WriteAll(本物, [.. 状態の末尾List.Select(状態の末尾 => new LightweightResourceKey(LightweightResourceKind.Slider, 項目, 状態の末尾))], 塗り);
}
