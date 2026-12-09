using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 1つの部品の、状態ごとの色(WinUI の lightweight styling の資源)の書き先。
// 持つものは、書く先の本物・資源名の頭(部品の種類)・読み込まれた後の扱いである。この3つは部品の寿命のあいだ変わらず、部品の種類で決まる。警告の文に使う部品の名前は、本物の型の名前から作る。
// 部品は、状態ごとの色を設定する操作から Write を呼ぶだけにする。色の値の型は、どの項目のどの状態へどの塗りを書くかだけを Put で書く。
// テンプレートは資源を読み込みのときに1回引くので、読み込まれた後に書いただけでは効かない。読み込まれた後の扱いは、部品の種類ごとに、書いてから引き直させるか、書かずに警告するかが決まる。
// 前提: UI スレッドで使う。
internal sealed class LightweightResourceTarget
{
    private static readonly 読み込まれた後の扱い 書いてから引き直させる場合 = new 書いてから引き直させる();
    private static readonly 読み込まれた後の扱い 書かずに警告する場合 = new 書かずに警告する();

    private readonly WinUI.FrameworkElement 本物;
    private readonly LightweightResourceKind 種類;
    private readonly 読み込まれた後の扱い 扱い;

    private LightweightResourceTarget(WinUI.FrameworkElement 本物, LightweightResourceKind 種類, 読み込まれた後の扱い 扱い)
    {
        this.本物 = 本物;
        this.種類 = 種類;
        this.扱い = 扱い;
    }

    // 読み込まれた後に呼ばれたら、書いてから引き直させる部品の書き先。
    internal static LightweightResourceTarget FromRefreshAfterLoad(WinUI.FrameworkElement 本物, LightweightResourceKind 種類) => new(本物, 種類, 書いてから引き直させる場合);

    // 読み込まれた後に呼ばれたら、書かずに警告する部品の書き先。
    internal static LightweightResourceTarget FromWarnAfterLoad(WinUI.FrameworkElement 本物, LightweightResourceKind 種類) => new(本物, 種類, 書かずに警告する場合);

    internal void Write<TColors>(TColors 色) where TColors : ILightweightColors
    {
        if (!本物.IsLoaded)
        {
            色.WriteTo(this);
            return;
        }
        Action 読み込まれた後の処理 = 扱い switch
        {
            書いてから引き直させる => () => 書いてから引き直す(色),
            書かずに警告する => 警告する,
        };
        読み込まれた後の処理();
    }

    private void 書いてから引き直す<TColors>(TColors 色) where TColors : ILightweightColors
    {
        色.WriteTo(this);
        引き直させる();
    }

    // 注意: TextBox・Slider で引き直しが効かない理由は分かっていない。同じテーマの替えで引き直せる見込みはあるが、実機で確かめるまでは書かない。
    private void 警告する() =>
        System.Diagnostics.Trace.TraceWarning($"{本物.GetType().Name} は読み込まれた後に状態ごとの色を設定された。読み込まれた後の色の替えは確かめていないので、書かずに無視する。木へ入れる前に設定する");

    // 書いた資源を、読み込み済みの本物のテンプレートに引き直させる。
    private void 引き直させる()
    {
        // テーマを替えて戻す間に画面は描かれないので、見た目は書いた色へ替わるだけである。
        WinUI.ElementTheme 元のテーマ = 本物.RequestedTheme;
        // 今の実際のテーマ(ActualTheme)の逆へ替える。元が Default のとき、濃い色の PC で Dark へ替えても実際のテーマが変わらず、資源が引き直されないため
        本物.RequestedTheme = 本物.ActualTheme == WinUI.ElementTheme.Dark ? WinUI.ElementTheme.Light : WinUI.ElementTheme.Dark;
        本物.RequestedTheme = 元のテーマ;
    }

    // 塗りが null の項目は書かない。初めて書くときは既定の色のままになり、書いた後で null を渡しても、前に書いた色は残る。
    internal void Put(string 項目, string 状態の末尾, Brush? 塗り) => PutAll([new LightweightResourceSlot(項目, 状態の末尾)], 塗り);

    // 同じ色を、テンプレートが別々に引く複数の資源名へ書く。ブラシは1つ作って共有する。
    // 注意: 資源名が既定のテンプレートの引く実在の名前かは、ここでは確かめない。部品の Resources へ書いた値は必ず読み返せるので、読み直しでは確かめられず、テーマの辞書から名前を引く確かめ方は実機で確かめていない。名前の綴りは LightweightResourceKey.cs の表の1か所に限る。
    internal void PutAll(LightweightResourceSlot[] 置き場List, Brush? 塗り)
    {
        if (塗り is not { } 指定の塗り)
        {
            return;
        }
        WinUI.Media.Brush 共有する塗り = 指定の塗り.ToWinUI();
        foreach (LightweightResourceSlot 置き場 in 置き場List)
        {
            本物.Resources[new LightweightResourceKey(種類, 置き場.Item, 置き場.State).Name] = 共有する塗り;
        }
    }

    private sealed record 書いてから引き直させる;
    private sealed record 書かずに警告する;
    private union 読み込まれた後の扱い(書いてから引き直させる, 書かずに警告する);
}
