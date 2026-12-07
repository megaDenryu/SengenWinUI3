using Windows.Graphics;
using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>アプリの主ウインドウとは別に出す、OS のウインドウ。根の部品を1つ持ち、ウインドウが閉じたときに根を破棄する。</summary>
public sealed class SecondaryWindow
{
    private readonly WinUI.Window 本物 = new();
    private readonly WindowHost 根の持ち主; // 根の破棄は、ウインドウの Closed を購読するこの型だけが行う。閉じる操作もこの型を通す
    private readonly Func<WindowClosingDecision> 閉じようとしたときに呼ぶ処理;

    /// <summary>ウインドウを作る。まだ表示しない。表示は <see cref="Show"/> で行う。親を持つ部品は <paramref name="content"/> に渡せない。<paramref name="onClosing"/> は、利用者や OS がウインドウを閉じようとしたときの処理で、閉じるか残すかを戻り値で返す。<see cref="Destroy"/> による閉じ方では呼ばれない。作る途中で例外が起きたら、作りかけの OS のウインドウを閉じてから例外を投げ直す。</summary>
    public SecondaryWindow(string title, ViewSize initialSize, Node content, Func<WindowClosingDecision> onClosing)
    {
        閉じようとしたときに呼ぶ処理 = onClosing;
        try
        {
            本物.Title = title;
            本物.AppWindow.Resize(new SizeInt32(Convert.ToInt32(initialSize.Width.Value), Convert.ToInt32(initialSize.Height.Value)));
            根の持ち主 = new WindowHost(本物);
            根の持ち主.SetRoot(content);
            本物.AppWindow.Closing += On閉じようとした;
        }
        catch
        {
            本物.Close(); // 注意: 本物はコンストラクタの前に作られるので、閉じないと、呼び手が持たない隠れたウインドウが残る
            throw;
        }
    }

    /// <summary>閉じたか、<see cref="Destroy"/> を呼んで閉じている途中か。<see cref="Destroy"/> が例外を投げてウインドウが残ったときは false に戻る。</summary>
    public bool IsDestroyed => !根の持ち主.IsOpen;

    /// <summary>ウインドウの題名を替える。破棄した後には呼べない。</summary>
    public SecondaryWindow SetTitle(string title)
    {
        破棄済みなら例外を投げる();
        本物.Title = title;
        return this;
    }

    /// <summary>ウインドウを表示して手前へ出す。隠していたウインドウも出す。破棄した後には呼べない。</summary>
    public SecondaryWindow Show()
    {
        破棄済みなら例外を投げる();
        本物.AppWindow.Show();
        本物.Activate();
        return this;
    }

    /// <summary>ウインドウを隠す。根と購読は残る。破棄した後には呼べない。</summary>
    public SecondaryWindow Hide()
    {
        破棄済みなら例外を投げる();
        本物.AppWindow.Hide();
        return this;
    }

    /// <summary>ウインドウを閉じて根を破棄する。2回目は何もしない。</summary>
    public void Destroy() => 根の持ち主.Close();

    private void On閉じようとした(Microsoft.UI.Windowing.AppWindow 閉じるウインドウ, Microsoft.UI.Windowing.AppWindowClosingEventArgs 出来事)
    {
        if (IsDestroyed) return;
        // 閉じるかを戻り値で受けるので、処理が返った後(await の後)に取り消そうとして黙って効かない形を作れない
        出来事.Cancel = 閉じようとしたときに呼ぶ処理() switch
        {
            WindowClosingDecision.Close => false,
            WindowClosingDecision.KeepOpen => true,
            _ => 知らない答えを閉じる扱いにする(),
        };
    }

    private static bool 知らない答えを閉じる扱いにする()
    {
        System.Diagnostics.Trace.TraceWarning("SecondaryWindow の onClosing が WindowClosingDecision に無い値を返した。閉じる扱いにする");
        return false;
    }

    private void 破棄済みなら例外を投げる()
    {
        if (IsDestroyed) throw new InvalidOperationException("SecondaryWindow は破棄した後に操作された");
    }
}
