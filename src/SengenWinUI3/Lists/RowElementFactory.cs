using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// ItemsRepeater へ渡す行の作り手。ItemsRepeater は見えている範囲の行だけをこれに求め、範囲から外れた行をこれへ返す。
// 注意: WinRT のインターフェースを実装する型は、CsWinRT がその型の WinRT の包みを生成するので partial にする。型引数を持たせないのも同じ理由である。
// 注意: GetElement と RecycleElement は WinRT が呼び戻す入口であり、この外に例外を受ける呼び手がいない。ここが一番外側の受け口なので、例外を投げ直さず、Trace のエラーに書く(落ちずに、診断ログへ残る)。
// 失敗した GetElement は空の部品を返す。ItemsRepeater はその部品も RecycleElement へ返すが、行の貯めに無い部品なので、何もせずに済む。
internal sealed partial class RowElementFactory(Func<object, WinUI.UIElement> 項目を見せる行を用意する, Action<WinUI.UIElement> 行を待ちへ入れる) : WinUI.IElementFactory
{
    public WinUI.UIElement GetElement(WinUI.ElementFactoryGetArgs args)
    {
        try
        {
            return 項目を見せる行を用意する(args.Data);
        }
        catch (Exception 例外)
        {
            System.Diagnostics.Trace.TraceError($"VirtualList の行を用意できなかったので、空の部品を返す: {例外}");
            return new WinUI.Controls.Border();
        }
    }

    public void RecycleElement(WinUI.ElementFactoryRecycleArgs args)
    {
        try
        {
            行を待ちへ入れる(args.Element);
        }
        catch (Exception 例外)
        {
            System.Diagnostics.Trace.TraceError($"VirtualList の行を待ちへ戻せなかった: {例外}");
        }
    }
}
