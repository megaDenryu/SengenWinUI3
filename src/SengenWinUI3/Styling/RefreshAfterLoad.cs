namespace SengenWinUI3;

// 色を書いてから、読み込み済みの部品へ書いた資源を引き直させる(Button・ToggleButton・ScrollViewer)。
// 読み込まれていなければ、読み込みのときにテンプレートが引くので、書くだけで済む。状態を持たないので、共有の値 Instance を使う。
// 前提: UI スレッドで呼ぶ。
internal sealed class RefreshAfterLoad : ILightweightAfterLoad
{
    internal static readonly RefreshAfterLoad Instance = new();

    private RefreshAfterLoad()
    {
    }

    public void Write<TColors>(TColors 色, LightweightResourceTarget 書き先, Node 部品) where TColors : ILightweightColors
    {
        色.WriteTo(書き先);
        if (書き先.IsLoaded)
        {
            書き先.RefreshResources();
        }
    }
}
