using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 色を書いてから、読み込み済みの部品へ書いた資源を引き直させる(Button・ToggleButton・ScrollViewer)。
// 読み込まれていなければ、読み込みのときにテンプレートが引くので、書くだけで済む。
// 前提: UI スレッドで呼ぶ。
internal sealed class RefreshAfterLoad : ILightweightAfterLoad
{
    public void Write<TColors>(TColors 色, LightweightResourceTarget 書き先, WinUI.FrameworkElement 本物, Node 部品) where TColors : ILightweightColors
    {
        色.WriteTo(書き先);
        if (!本物.IsLoaded)
        {
            return;
        }
        // テーマを替えて戻す間に画面は描かれないので、見た目は書いた色へ替わるだけである。
        WinUI.ElementTheme 元のテーマ = 本物.RequestedTheme;
        // 今の実際のテーマ(ActualTheme)の逆へ替える。元が Default のとき、濃い色の PC で Dark へ替えても実際のテーマが変わらず、資源が引き直されないため
        本物.RequestedTheme = 本物.ActualTheme == WinUI.ElementTheme.Dark ? WinUI.ElementTheme.Light : WinUI.ElementTheme.Dark;
        本物.RequestedTheme = 元のテーマ;
    }
}
