using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// WinUI の lightweight styling(部品ごとの Resources に、既定のテンプレートが引く名前でブラシを置いて色を替える仕組み)の書き込み。
// 注意: テンプレートは ThemeResource の資源を読み込むときに1回引くので、読み込まれた後に書いても、そのままでは効かない。
// 読み込まれた後にも替えられる部品(Button・ToggleButton・ScrollViewer)は、書いた後に RefreshIfLoaded を呼び、部品のテーマを一瞬だけ替えて戻すことで、テンプレートに資源を引き直させる。
// 替えられない部品(TextBox・Slider)は、書き込みの前に ThrowIfLoaded で拒む。
internal static class LightweightResources
{
    internal static void ThrowIfLoaded(WinUI.FrameworkElement 本物, Node 部品)
    {
        if (本物.IsLoaded)
        {
            throw new InvalidOperationException($"{部品.GetType().Name} は読み込まれた後に状態ごとの色を設定された。木へ入れる前に設定する");
        }
    }

    // 読み込み済みの部品へ、書いた資源を引き直させる。テーマを替えて戻す間に画面は描かれないので、見た目は書いた色へ替わるだけである。読み込まれていなければ、読み込みのときにテンプレートが引くので何もしない。
    // 前提: UI スレッドで呼ぶ。
    internal static void RefreshIfLoaded(WinUI.FrameworkElement 本物)
    {
        if (!本物.IsLoaded)
        {
            return;
        }
        WinUI.ElementTheme 元のテーマ = 本物.RequestedTheme;
        // 今の実際のテーマ(ActualTheme)の逆へ替える。元が Default のとき、濃い色の PC で Dark へ替えても実際のテーマが変わらず、資源が引き直されないため
        本物.RequestedTheme = 本物.ActualTheme == WinUI.ElementTheme.Dark ? WinUI.ElementTheme.Light : WinUI.ElementTheme.Dark;
        本物.RequestedTheme = 元のテーマ;
    }

    // 塗りが null の項目は書かない。初めて書くときは既定の色のままになり、書いた後で null を渡しても、前に書いた色は残る。
    internal static void Write(WinUI.FrameworkElement 本物, LightweightResourceKey 鍵, Brush? 塗り) => WriteAll(本物, [鍵], 塗り);

    // 同じ色を、テンプレートが別々に引く複数の資源名へ書く。ブラシは1つ作って共有する。
    // 書いた後に、部品の Resources へ鍵が入ったかを読み直す。入っていなければ Trace の警告にする(例外にしない。色の設定は読み込みや描画のたびに通るので、落とさない)。
    internal static void WriteAll(WinUI.FrameworkElement 本物, LightweightResourceKey[] 鍵List, Brush? 塗り)
    {
        if (塗り is not { } 指定の塗り)
        {
            return;
        }
        WinUI.Media.Brush 共有する塗り = 指定の塗り.ToWinUI();
        foreach (LightweightResourceKey 鍵 in 鍵List)
        {
            本物.Resources[鍵.Name] = 共有する塗り;
            if (!本物.Resources.TryGetValue(鍵.Name, out object? 読み直した値) || !ReferenceEquals(読み直した値, 共有する塗り))
            {
                System.Diagnostics.Trace.TraceWarning($"{本物.GetType().Name} の Resources に資源名 {鍵.Name} が入らなかった。この色は効かない");
            }
        }
    }
}
