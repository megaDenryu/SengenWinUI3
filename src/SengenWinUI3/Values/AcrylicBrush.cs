using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// 後ろにあるアプリの中身をぼかし、色を重ねて塗る塗り方(アプリ内のアクリル)。
/// ぼかしの量は WinUI の AcrylicBrush に項目が無いので指定できない。
/// 利用者が OS の透明効果を切っているときや、効かない場面では、<paramref name="FallbackColor"/> の単色で塗る。
/// </summary>
/// <param name="TintColor">ぼかした後ろの上に重ねる色合い。</param>
/// <param name="TintOpacity">色合いの濃さ。1 に近いほど後ろが見えなくなる。</param>
/// <param name="FallbackColor">アクリルが効かないときに塗る単色。</param>
public sealed record AcrylicBrush(Color TintColor, Ratio TintOpacity, Color FallbackColor)
{
    internal WinUI.Media.AcrylicBrush ToWinUI() => new()
    {
        TintColor = TintColor.ToWinUI(),
        TintOpacity = TintOpacity.Value,
        FallbackColor = FallbackColor.ToWinUI(),
    };
}
