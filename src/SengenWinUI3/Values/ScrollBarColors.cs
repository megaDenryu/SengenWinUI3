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
        LightweightResources.Write(本物, "ScrollBarPanningThumbBackground", CollapsedThumb);
        LightweightResources.Write(本物, "ScrollBarThumbBackground", ExpandedThumb);
        LightweightResources.Write(本物, "ScrollBarTrackFillPointerOver", ExpandedTrack);
        LightweightResources.Write(本物, "ScrollBarTrackFillDisabled", DisabledTrack);
        押せない間のつまみを書く(本物);
    }

    // 押せない間のつまみの色は、細いつまみ(ScrollBarPanningThumbBackgroundDisabled)と広げたつまみ(ScrollBarThumbFillDisabled)で別の資源から引かれる。ブラシは1つ作り、2つの資源名で共有する。
    private void 押せない間のつまみを書く(WinUI.FrameworkElement 本物)
    {
        if (DisabledThumb is not { } 指定の塗り)
        {
            return;
        }
        WinUI.Media.Brush 共有する塗り = 指定の塗り.ToWinUI();
        本物.Resources["ScrollBarPanningThumbBackgroundDisabled"] = 共有する塗り;
        本物.Resources["ScrollBarThumbFillDisabled"] = 共有する塗り;
    }
}
