namespace SengenWinUI3;

// 書き手(IBrushWriter)へ当てる色の項目を持つ部品の当て方List。群の当て方は StyleTarget に任せ、群を当てた後に、書き手へ当てる項目を書き手へ渡す。
// 書き手を受けない Apply を持たないので、書き手へ当てる項目を持つ部品を、書き手を渡し忘れて当てることができない
internal sealed class SelfPaintedStyleTarget<TElement>
{
    private readonly StyleTarget<TElement> 群の当て方;
    private readonly SelfPaintedBrushItem 書き手へ当てる項目;

    internal SelfPaintedStyleTarget(SelfPaintedBrushItem 書き手へ当てる項目, params IStyleGroup<TElement>[] 当て方List)
    {
        群の当て方 = new StyleTarget<TElement>(書き手へ当てる項目.Items, 当て方List);
        this.書き手へ当てる項目 = 書き手へ当てる項目;
    }

    internal void Apply(Style style, TElement 本物, IBrushWriter 書き手, Node 部品)
    {
        群の当て方.Apply(style, 本物, 部品);
        書き手へ当てる項目.Apply(style, 書き手);
    }
}
