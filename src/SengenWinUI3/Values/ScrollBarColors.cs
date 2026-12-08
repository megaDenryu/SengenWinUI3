namespace SengenWinUI3;

/// <summary>
/// スクロールバーの、畳んでいる間・広げている間・押せない間の色。<see cref="ScrollViewer.SetColors"/> が使う。
/// WinUI のスクロールバーは、ふだん細いつまみだけを畳んで見せ、ポインターが近づくと帯とつまみを広げる。null の項目は既定の色のままにする。
/// </summary>
public readonly record struct ScrollBarColors : ILightweightColors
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
    void ILightweightColors.WriteTo(LightweightResourceTarget 書き先)
    {
        書き先.Put(LightweightResourceItems.PanningThumbBackground, LightweightResourceStates.Normal, CollapsedThumb);
        書き先.Put(LightweightResourceItems.ThumbBackground, LightweightResourceStates.Normal, ExpandedThumb);
        書き先.Put(LightweightResourceItems.TrackFill, LightweightResourceStates.PointerOver, ExpandedTrack);
        書き先.Put(LightweightResourceItems.TrackFill, LightweightResourceStates.Disabled, DisabledTrack);
        Set押せない間のつまみの色(書き先);
    }

    // 押せない間のつまみの色は、細いつまみ(ScrollBarPanningThumbBackgroundDisabled)と広げたつまみ(ScrollBarThumbFillDisabled)で別の資源から引かれる。ブラシは1つ作り、2つの資源名で共有する。
    private void Set押せない間のつまみの色(LightweightResourceTarget 書き先) =>
        書き先.PutAll([new LightweightResourceSlot(LightweightResourceItems.PanningThumbBackground, LightweightResourceStates.Disabled), new LightweightResourceSlot(LightweightResourceItems.ThumbFill, LightweightResourceStates.Disabled)], DisabledThumb);
}
