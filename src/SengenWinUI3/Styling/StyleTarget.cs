namespace SengenWinUI3;

// 1種類の部品の当て方List。部品が持つ項目の印を当て方List から作るので、印と実際に当てる処理がずれない。
// 部品の型ごとに static readonly で1つ持ち、ApplyStyle はこの Apply を呼ぶだけにする。
// 部品の中の書き手へ当てる色の項目(Border の枠線・TextBlock の文字・Rectangle の塗り)は、印と当てる処理を組にした SelfPaintedBrushItem で受け、書き手を Apply の引数にする。
internal sealed class StyleTarget<TElement>
{
    private readonly IStyleGroup<TElement>[] 当て方List;
    private readonly SelfPaintedBrushItem? 書き手へ当てる項目;
    private readonly StyleItems 持つ項目;

    internal StyleTarget(params IStyleGroup<TElement>[] 当て方List) : this(null, 当て方List, StyleItems.None)
    {
    }

    internal StyleTarget(SelfPaintedBrushItem 書き手へ当てる項目, params IStyleGroup<TElement>[] 当て方List) : this(書き手へ当てる項目, 当て方List, 書き手へ当てる項目.Items)
    {
    }

    private StyleTarget(SelfPaintedBrushItem? 書き手へ当てる項目, IStyleGroup<TElement>[] 当て方List, StyleItems 書き手の印)
    {
        this.書き手へ当てる項目 = 書き手へ当てる項目;
        this.当て方List = 当て方List;
        持つ項目 = 当て方List.Aggregate(書き手の印, static (合わせた印, 当て方) => 合わせた印 | 当て方.Items);
    }

    // 部品が持たない項目があれば、何も当てずに例外を投げる。
    internal void Apply(Style style, TElement 本物, Node 部品)
    {
        style.ThrowIfUnsupported(持つ項目, 部品);
        foreach (IStyleGroup<TElement> 当て方 in 当て方List)
        {
            当て方.Apply(style, 本物);
        }
    }

    // 群を当てた後に、書き手へ当てる項目を書き手へ渡す。
    internal void Apply(Style style, TElement 本物, IBrushWriter 書き手, Node 部品)
    {
        Apply(style, 本物, 部品);
        書き手へ当てる項目?.Apply(style, 書き手);
    }
}
