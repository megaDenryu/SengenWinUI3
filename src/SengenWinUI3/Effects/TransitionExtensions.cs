using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>部品の根で、値の変更にかかる時間を WinUI の暗黙の動きへ渡すチェーン。</summary>
public static class TransitionExtensions
{
    /// <summary>不透明度の変更にかかる時間を設定する。再設定でき、不透明度そのものは Style で変える。<see cref="PulseExtensions.PulseOpacity{T}"/> で点滅している部品には付けず、Trace の警告を出す。</summary>
    public static T OpacityTransition<T>(this T node, TimeSpan duration) where T : Node
    {
        node.ThrowIfDestroyed();
        if (PulseExtensions.点滅中なら警告する(node, nameof(OpacityTransition))) return node;
        node.Element.OpacityTransition = new WinUI.ScalarTransition { Duration = duration };
        return node;
    }

    /// <summary>背景の色の変更にかかる時間を設定する。再設定でき、背景そのものは Style で変える。色が動くのは単色から単色へ替わるときだけで、グラデーションとアクリルへ替わるときと、それらから替わるときはすぐ替わる。使い回す行(<see cref="VirtualList{TItem, TRow}"/> の行)に付けると、行へ入れる項目を入れ替えるたびに色が動く。<see cref="Button"/> と <see cref="ToggleButton"/> は、既定の 0.083 秒を置き換える時間になり、重ねた・押した・押せないの状態の色が替わるときに使われる。木へ読み込まれたときに当たる。</summary>
    public static T BackgroundTransition<T>(this T node, TimeSpan duration) where T : Node, IBackgroundTransitionNode
    {
        node.ThrowIfDestroyed();
        node.BackgroundTransition = new WinUI.BrushTransition { Duration = duration };
        return node;
    }

    /// <summary>Style の枠線の色が替わるときにかかる時間を設定する。再設定でき、枠線の色そのものは Style で変える。色が動くのは単色から単色へ替わるときだけで、最初に当てる色と、グラデーションとアクリルへ替わるときと、それらから替わるときはすぐ替わる。WinUI に枠線の色の暗黙の動きは無いので、部品専用のブラシの色を動かして表す。</summary>
    public static T BorderBrushTransition<T>(this T node, TimeSpan duration) where T : Node, IBorderBrushTransitionNode
    {
        node.ThrowIfDestroyed();
        node.BorderBrushColorTransition.SetDuration(duration);
        return node;
    }

    /// <summary>Style の文字の色が替わるときにかかる時間を設定する。再設定でき、文字の色そのものは Style で変える。色が動くのは単色から単色へ替わるときだけで、最初に当てる色と、グラデーションとアクリルへ替わるときと、それらから替わるときはすぐ替わる。WinUI に文字の色の暗黙の動きは無いので、部品専用のブラシの色を動かして表す。</summary>
    public static T ForegroundTransition<T>(this T node, TimeSpan duration) where T : Node, IForegroundTransitionNode
    {
        node.ThrowIfDestroyed();
        node.ForegroundColorTransition.SetDuration(duration);
        return node;
    }

    /// <summary>横縦と奥行きの位置変更にかかる時間を設定する。再設定できる。<see cref="PulseExtensions.PulseOpacity{T}"/> で点滅している部品には付けず、Trace の警告を出す。</summary>
    public static T TranslationTransition<T>(this T node, TimeSpan duration) where T : Node
    {
        node.ThrowIfDestroyed();
        if (PulseExtensions.点滅中なら警告する(node, nameof(TranslationTransition))) return node;
        node.Element.TranslationTransition = new WinUI.Vector3Transition { Duration = duration };
        return node;
    }

    /// <summary>拡大率の変更にかかる時間を設定する。再設定できる。<see cref="PulseExtensions.PulseOpacity{T}"/> で点滅している部品には付けず、Trace の警告を出す。</summary>
    public static T ScaleTransition<T>(this T node, TimeSpan duration) where T : Node
    {
        node.ThrowIfDestroyed();
        if (PulseExtensions.点滅中なら警告する(node, nameof(ScaleTransition))) return node;
        node.Element.ScaleTransition = new WinUI.Vector3Transition { Duration = duration };
        return node;
    }

    /// <summary>回転の角度の変更にかかる時間を設定する。再設定できる。<see cref="PulseExtensions.PulseOpacity{T}"/> で点滅している部品には付けず、Trace の警告を出す。</summary>
    public static T RotationTransition<T>(this T node, TimeSpan duration) where T : Node
    {
        node.ThrowIfDestroyed();
        if (PulseExtensions.点滅中なら警告する(node, nameof(RotationTransition))) return node;
        node.Element.RotationTransition = new WinUI.ScalarTransition { Duration = duration };
        return node;
    }
}
