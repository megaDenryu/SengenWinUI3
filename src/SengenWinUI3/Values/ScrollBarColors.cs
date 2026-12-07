using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// スクロールバーの、畳んでいる間・広げている間・押せない間の色。<see cref="ScrollViewer.SetColors"/> が使う。
/// WinUI のスクロールバーは、ふだん細いつまみだけを畳んで見せ、ポインターが近づくと帯とつまみを広げる。null の項目は既定の色のままにする。
/// </summary>
public readonly record struct ScrollBarColors
{
    /// <summary>畳んでいる間(細いつまみだけが出ている間)のつまみの塗り。</summary>
    public Brush? CollapsedThumb { get; init; }
    /// <summary>広げている間(ポインターが近くにある間)のつまみの塗り。</summary>
    public Brush? ExpandedThumb { get; init; }
    /// <summary>広げている間の、つまみの後ろの帯の塗り。畳んでいる間は帯が出ない。</summary>
    public Brush? ExpandedTrack { get; init; }
    /// <summary>押せない間のつまみの塗り。</summary>
    public Brush? DisabledThumb { get; init; }
    /// <summary>押せない間の、つまみの後ろの帯の塗り。</summary>
    public Brush? DisabledTrack { get; init; }

    // 注意: 資源名は WinUI の既定のテンプレートが ThemeResource で引くものだけである。StaticResource で引かれる資源は、部品の Resources に置いても効かない。
    internal void WriteTo(WinUI.FrameworkElement 本物)
    {
        LightweightResources.Write(本物, 鍵を作る(LightweightResourceItems.PanningThumbBackground, LightweightResourceStates.Normal), CollapsedThumb);
        LightweightResources.Write(本物, 鍵を作る(LightweightResourceItems.ThumbBackground, LightweightResourceStates.Normal), ExpandedThumb);
        LightweightResources.Write(本物, 鍵を作る(LightweightResourceItems.TrackFill, LightweightResourceStates.PointerOver), ExpandedTrack);
        LightweightResources.Write(本物, 鍵を作る(LightweightResourceItems.TrackFill, LightweightResourceStates.Disabled), DisabledTrack);
        Set押せない間のつまみの色(本物);
    }

    // 押せない間のつまみの色は、細いつまみ(ScrollBarPanningThumbBackgroundDisabled)と広げたつまみ(ScrollBarThumbFillDisabled)で別の資源から引かれる。ブラシは1つ作り、2つの資源名で共有する。
    private void Set押せない間のつまみの色(WinUI.FrameworkElement 本物) =>
        LightweightResources.WriteAll(本物, [鍵を作る(LightweightResourceItems.PanningThumbBackground, LightweightResourceStates.Disabled), 鍵を作る(LightweightResourceItems.ThumbFill, LightweightResourceStates.Disabled)], DisabledThumb);

    private static LightweightResourceKey 鍵を作る(string 項目, string 状態の末尾) => new(LightweightResourceKind.ScrollBar, 項目, 状態の末尾);
}
