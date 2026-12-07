using Microsoft.UI.Composition;
using Microsoft.UI.Xaml.Hosting;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>部品の不透明度を、Composition の動きで繰り返し上下させるチェーン。</summary>
public static class PulseExtensions
{
    private const string 不透明度の名前 = "Opacity";
    private const string 点滅の後片付けの名前 = "PulseOpacity"; // 部品の破棄で点滅を止める処理を、置き換えられる資源として預ける名前

    /// <summary>
    /// 不透明度を、今の不透明度から <paramref name="lowest"/> まで下げて戻す動きを、<paramref name="period"/> を1周期として止めるまで繰り返す。
    /// 周期は 1 ミリ秒以上にする。繰り返し呼ぶと、前の動きを新しい動きで置き換える。動かしている間に Style の Opacity を当てると、その不透明度を高い側にして動きを始め直す。
    /// 部品の Composition の見た目を動かすので、OpacityTransition などの暗黙の動きと一緒には使えない。暗黙の動きを付けた部品に呼ぶと、点滅させずに Trace の警告を出す(付ける順が逆のときは、暗黙の動きの側が同じ警告を出す)。
    /// 部品の破棄で点滅を止める。
    /// </summary>
    public static T PulseOpacity<T>(this T node, Ratio lowest, TimeSpan period) where T : Node
    {
        node.ThrowIfDestroyed();
        if (暗黙の動きを持つか(node.Element))
        {
            System.Diagnostics.Trace.TraceWarning($"{node.GetType().Name} は暗黙の動き(OpacityTransition・TranslationTransition・ScaleTransition・RotationTransition)を持つので、PulseOpacity で点滅させない。WinUI は、暗黙の動きを持つ部品の Composition の見た目を動かさせない");
            return node;
        }
        node.OwnReplacing(点滅の後片付けの名前, new CallOnDispose(() => 止める(node)));
        点滅を始める(node, new PulseSetting(lowest, period));
        return node;
    }

    // 暗黙の動きのチェーンが、付ける前に呼ぶ。点滅している部品なら警告を出して true を返し、呼び手は動きを付けない。
    internal static bool 点滅中なら警告する(Node node, string 動きの名前)
    {
        if (node.Pulse is null) return false;
        System.Diagnostics.Trace.TraceWarning($"{node.GetType().Name} は PulseOpacity で点滅しているので、{動きの名前} を付けない。暗黙の動きを付けると、WinUI は点滅を止めるときに Composition の見た目を取らせない。先に StopPulse を呼ぶ");
        return true;
    }

    /// <summary>
    /// <see cref="PulseOpacity{T}"/> の動きを止め、不透明度を部品の Opacity に戻す。動かしていなければ何もしない(OpacityTransition の動きを妨げない)。
    /// </summary>
    public static T StopPulse<T>(this T node) where T : Node
    {
        node.ThrowIfDestroyed();
        止める(node);
        return node;
    }

    // 点滅している部品へ Style の Opacity を当てた後に呼ぶ。動きは始めたときの不透明度を覚えているので、今の Opacity で始め直す。点滅していなければ何もしない。
    internal static void RestartIfPulsing(Node node)
    {
        if (node.Pulse is { } 設定)
        {
            点滅を始める(node, 設定);
        }
    }

    // StopPulse と部品の破棄が呼ぶ。点滅していなければ何もしない。
    private static void 止める(Node node)
    {
        if (node.Pulse is null) return;
        WinUI.FrameworkElement 本物 = node.Element;
        Visual 見た目 = ElementCompositionPreview.GetElementVisual(本物);
        見た目.StopAnimation(不透明度の名前);
        見た目.Opacity = float.CreateChecked(本物.Opacity);
        node.Pulse = null;
    }

    private static bool 暗黙の動きを持つか(WinUI.FrameworkElement 本物) =>
        本物.OpacityTransition is not null || 本物.TranslationTransition is not null || 本物.ScaleTransition is not null || 本物.RotationTransition is not null;

    private static void 点滅を始める(Node node, PulseSetting 設定)
    {
        WinUI.FrameworkElement 本物 = node.Element;
        Visual 見た目 = ElementCompositionPreview.GetElementVisual(本物);
        float 高い不透明度 = float.CreateChecked(本物.Opacity);
        ScalarKeyFrameAnimation 動き = 見た目.Compositor.CreateScalarKeyFrameAnimation();
        動き.InsertKeyFrame(0f, 高い不透明度);
        動き.InsertKeyFrame(0.5f, float.CreateChecked(設定.Lowest.Value));
        動き.InsertKeyFrame(1f, 高い不透明度);
        動き.Duration = 設定.Period;
        動き.IterationBehavior = AnimationIterationBehavior.Forever;
        見た目.StartAnimation(不透明度の名前, 動き);
        node.Pulse = 設定;
    }
}
