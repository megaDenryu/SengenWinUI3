using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 1つの部品の、状態ごとの色(WinUI の lightweight styling の資源)の書き先。
// 持つものは、書く本物・資源名の頭(部品の種類)・読み込まれた後の扱いである。この3つは部品の寿命のあいだ変わらず、部品の種類で決まる。
// 部品は、状態ごとの色を設定する操作から Write を呼ぶだけにする。色の値の型は、どの項目のどの状態へどの塗りを書くかだけを Put で書く。
// 前提: UI スレッドで使う。
internal sealed class LightweightResourceTarget
{
    private readonly WinUI.FrameworkElement 本物;
    private readonly LightweightResourceKind 種類;
    private readonly ILightweightAfterLoad 読み込まれた後の扱い;

    private LightweightResourceTarget(WinUI.FrameworkElement 本物, LightweightResourceKind 種類, ILightweightAfterLoad 読み込まれた後の扱い)
    {
        this.本物 = 本物;
        this.種類 = 種類;
        this.読み込まれた後の扱い = 読み込まれた後の扱い;
    }

    // 読み込まれた後に呼ばれたら、書いてから引き直させる部品の書き先。
    internal static LightweightResourceTarget FromRefreshAfterLoad(WinUI.FrameworkElement 本物, LightweightResourceKind 種類) => new(本物, 種類, RefreshAfterLoad.Instance);

    // 読み込まれた後に呼ばれたら、書かずに警告する部品の書き先。
    internal static LightweightResourceTarget FromWarnAfterLoad(WinUI.FrameworkElement 本物, LightweightResourceKind 種類) => new(本物, 種類, WarnAfterLoad.Instance);

    internal void Write<TColors>(TColors 色, Node 部品) where TColors : ILightweightColors => 読み込まれた後の扱い.Write(色, this, 部品);

    internal bool IsLoaded => 本物.IsLoaded;

    // 書いた資源を、読み込み済みの本物のテンプレートに引き直させる。
    internal void RefreshResources()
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
}
