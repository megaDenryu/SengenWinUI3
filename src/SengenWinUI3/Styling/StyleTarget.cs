namespace SengenWinUI3;

// 1種類の部品の当て方List。部品が持つ項目の印を当て方List から作るので、印と実際に当てる処理がずれない。
// 部品の型ごとに static readonly で1つ持ち、ApplyStyle はこの Apply を呼ぶだけにする。
// 部品の中の書き手へ当てる色の項目(Border の枠線・TextBlock の文字・Rectangle の塗り)を持つ部品は、書き手を受ける Apply だけを持つ SelfPaintedStyleTarget を使う。
internal sealed class StyleTarget<TElement>
{
    private readonly IStyleGroup<TElement>[] 当て方List;
    private readonly StyleItems 持つ項目;

    internal StyleTarget(params IStyleGroup<TElement>[] 当て方List) : this(StyleItems.None, 当て方List)
    {
    }

    // 書き手へ当てる項目の印も、部品が持つ項目に数える(その項目は SelfPaintedStyleTarget が書き手へ渡す)
    internal StyleTarget(StyleItems 書き手へ当てる項目の印, IStyleGroup<TElement>[] 当て方List)
    {
        this.当て方List = 当て方List;
        持つ項目 = 当て方List.Aggregate(書き手へ当てる項目の印, static (合わせた印, 当て方) => 合わせた印 | 当て方.Items);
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
}
