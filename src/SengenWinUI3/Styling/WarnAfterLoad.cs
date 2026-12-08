namespace SengenWinUI3;

// 読み込まれた後なら、書かずに Trace の警告にする(TextBox・Slider)。例外にしない。配色を実行中に替える画面を落とさないため。状態を持たないので、共有の値 Instance を使う。
// 注意: TextBox・Slider で引き直しが効かない理由は分かっていない。同じテーマの替えで引き直せる見込みはあるが、実機で確かめるまでは書かない。
internal sealed class WarnAfterLoad : ILightweightAfterLoad
{
    internal static readonly WarnAfterLoad Instance = new();

    private WarnAfterLoad()
    {
    }

    public void Write<TColors>(TColors 色, LightweightResourceTarget 書き先, Node 部品) where TColors : ILightweightColors
    {
        if (書き先.IsLoaded)
        {
            System.Diagnostics.Trace.TraceWarning($"{部品.GetType().Name} は読み込まれた後に状態ごとの色を設定された。読み込まれた後の色の替えは確かめていないので、書かずに無視する。木へ入れる前に設定する");
            return;
        }
        色.WriteTo(書き先);
    }
}
