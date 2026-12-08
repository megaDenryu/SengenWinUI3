using Microsoft.UI.Xaml.Markup;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// SVG の道の文字列(<c>M12 5v14M5 12h14</c> のような形)で書いた図形の輪郭。<see cref="Path"/> が形にする。
/// 作る口は <see cref="TryFromString"/> と、図形を持たない <see cref="Empty"/> だけであり、書き方の正しくない文字列の輪郭は作れない。
/// </summary>
public sealed record PathData
{
    private PathData(string value) => Value = value;

    /// <summary>図形を持たない輪郭。何も描かない。</summary>
    public static PathData Empty { get; } = new("");

    /// <summary>道の文字列。<see cref="Empty"/> では空の文字列。</summary>
    public string Value { get; }

    /// <summary>道の文字列を WinUI の図形へ変えられるかを確かめ、輪郭か失敗を返す。空の文字列は <see cref="Empty"/> を返す。WinUI の読み取りを使うので、画面のスレッドで呼ぶ。</summary>
    public static PathDataResult TryFromString(string value)
    {
        if (value.Length == 0) return Empty;
        return 図形に変える(value) is not null ? new PathData(value) : new PathDataError(value);
    }

    // 図形は部品ごとに作る。作るときに変えられることを確かめたので、変えられないことは無い。
    internal WinUI.Media.Geometry ToWinUI() =>
        Value.Length == 0 ? new WinUI.Media.PathGeometry() : 図形に変える(Value) ?? 変えられなかった図形の代わり(Value);

    // 書き方が正しくない文字列で WinUI が投げる例外の型は決まっていないので、どれも変えられなかったとして受ける。
    private static WinUI.Media.Geometry? 図形に変える(string 道の文字列)
    {
        try
        {
            return XamlBindingHelper.ConvertValue(typeof(WinUI.Media.Geometry), 道の文字列) is WinUI.Media.Geometry 形 ? 形 : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static WinUI.Media.PathGeometry 変えられなかった図形の代わり(string 道の文字列)
    {
        System.Diagnostics.Trace.TraceWarning($"作るときに確かめた道の文字列を、図形に変えられなかった。何も描かない: {道の文字列}");
        return new WinUI.Media.PathGeometry();
    }
}
