using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// VirtualList の行の貯め。作った行・項目を見せている行・使い回しを待つ行を持ち、作った行がどれかに必ず入るようにする。
// 作った行は、一覧の子として登録済みで作った行Map に入っているか、作る途中で失敗して破棄してあるかのどちらかである。
// 行は、見せている行か待つ行のどちらかにいる。Show が例外を投げた行と、Release が例外を投げた行も、待つ行へ入れる。
// 前提: UI スレッドで使う。
internal sealed class RowPool<TItem, TRow>(Func<TRow> 行を作る, Action<TRow> 一覧の子として登録する) where TRow : Component, IRecyclableRow<TItem>
{
    private readonly Dictionary<WinUI.UIElement, TRow> 作った行Map = [];
    private readonly HashSet<TRow> 項目を見せている行Set = [];
    private readonly Stack<TRow> 使い回しを待つ行List = new();

    // 待っている行があれば使い回し、無ければ作って、項目を見せる。Show が例外を投げたら、Release を呼んで待ちへ入れ、Show の例外を投げ直す。
    // Release も例外を投げたら、2つの例外をまとめて投げる。
    internal WinUI.FrameworkElement Show(TItem item)
    {
        TRow 行 = 使い回しを待つ行List.TryPop(out TRow? 待っていた行) ? 待っていた行 : 行を新しく作る();
        try
        {
            行.Show(item);
        }
        catch (Exception 例外)
        {
            Exception? 離す失敗 = 行を項目から離して待ちへ入れる(行);
            if (離す失敗 is null)
            {
                throw;
            }
            throw new AggregateException(例外, 離す失敗);
        }
        _ = 項目を見せている行Set.Add(行);
        return 行.Element;
    }

    // ItemsRepeater が返した行の本物を、項目から離して待ちへ入れる。この貯めの行でなければ何もしない。
    internal void Return(WinUI.UIElement 行の本物)
    {
        if (作った行Map.TryGetValue(行の本物, out TRow? 行) && 項目を見せている行Set.Remove(行))
        {
            Exception? 離す失敗 = 行を項目から離して待ちへ入れる(行);
            if (離す失敗 is not null)
            {
                throw 離す失敗;
            }
        }
    }

    // 項目を見せている行を全部項目から離す。全部の行の Release を呼んでから、起きた例外をまとめて投げる。待っている行は離れてある。
    internal void ReleaseAll()
    {
        CollectedExceptions 集めた例外 = new();
        foreach (TRow 行 in 項目を見せている行Set)
        {
            集めた例外.Run(行.Release);
        }
        項目を見せている行Set.Clear();
        集めた例外.ThrowIfAny();
    }

    // Release が例外を投げても、行は待ちへ入れる。投げた例外を返す。
    private Exception? 行を項目から離して待ちへ入れる(TRow 行)
    {
        try
        {
            行.Release();
            return null;
        }
        catch (Exception 例外)
        {
            return 例外;
        }
        finally
        {
            使い回しを待つ行List.Push(行);
        }
    }

    // 作った行Map へ入れてから一覧の子として登録する。どちらかが失敗したら、作った行を破棄して、起きた例外を投げる。
    private TRow 行を新しく作る()
    {
        TRow 行 = 行を作る();
        WinUI.UIElement? 本物 = null;
        try
        {
            本物 = 行.Element;
            作った行Map.Add(本物, 行);
            一覧の子として登録する(行);
            return 行;
        }
        catch (Exception 例外)
        {
            if (本物 is not null)
            {
                _ = 作った行Map.Remove(本物);
            }
            Exception? 破棄の失敗 = 行を破棄する(行);
            if (破棄の失敗 is null)
            {
                throw;
            }
            throw new AggregateException(例外, 破棄の失敗);
        }
    }

    // 破棄が例外を投げたら、その例外を返す。
    private static Exception? 行を破棄する(TRow 行)
    {
        try
        {
            行.Destroy();
            return null;
        }
        catch (Exception 例外)
        {
            return 例外;
        }
    }
}
