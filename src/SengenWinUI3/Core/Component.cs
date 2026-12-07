using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

/// <summary>
/// ほかの部品を組み合わせて1つの単位にした部品の基底。派生は <c>sealed</c> にし、<see cref="Build"/> で中身の木を返す。
/// 自分では WinUI の部品を増やさず、親の木へ入るのは <see cref="Build"/> が返した根の本物である。当てた <see cref="Style"/> は根へ渡す。
/// 派生のコンストラクタでは、Style や OnLoaded など本物を読む操作を自分へ呼ばない。その場で Build が走るためである。Own は本物を読まないので呼べる。
/// <see cref="Build"/> が例外を投げたら、この部品を破棄して(Build の途中で預けた資源と部品を解く)、その例外を投げ直す。破棄した後は使えない。
/// </summary>
public abstract class Component : Node
{
    private 根の状態 根 = new 未構築();

    /// <summary>根はここでは作らず、初めて本物が要ったときに作る。</summary>
    protected Component()
    {
    }

    internal sealed override WinUI.FrameworkElement Element => 根を得る().Element;

    /// <summary>中身の木を返す。初めて本物が要ったとき(親の木へ入れるとき)に1回だけ呼ばれる。</summary>
    protected abstract Node Build();

    internal sealed override void ApplyStyle(Style style) => 根を得る().ApplyStyle(style);

    internal sealed override void ThrowIfChildCannotLeave(Node child) =>
        throw new InvalidOperationException($"{GetType().Name} の根は外せない。根の本物は {GetType().Name} の本物そのものである");

    private Node 根を得る() => 根 switch
    {
        構築済み 構築した状態 => 構築した状態.根,
        未構築 => 根を構築する(),
        構築中 => throw new InvalidOperationException($"{GetType().Name} の Build の中で、自分の本物を読む操作を呼んだ。Build が返す前の根は読めない"),
        構築に失敗 失敗した状態 => throw new InvalidOperationException($"{GetType().Name} の Build が失敗したので、この部品は使えない。失敗の原因は InnerException にある", 失敗した状態.原因),
    };

    // 注意: 失敗したときは、Build の途中で預けた資源と部品が残らないよう、この部品を破棄する。親へ入れる前なので、親から外す処理は起きない。
    private Node 根を構築する()
    {
        根 = new 構築中();
        try
        {
            Node 構築した根 = Build();
            _ = 構築した根.Element; // 入れ子の Component の根も、親へ登録する前にここで構築する。登録した後に失敗すると、外せない子として破棄できない
            AdoptChildPlacedElsewhere(構築した根); // 根の本物は、この部品の本物として親が入れる
            根 = new 構築済み(構築した根);
            return 構築した根;
        }
        catch (Exception 原因)
        {
            根 = new 構築に失敗(原因);
            Exception? 破棄の失敗 = 作りかけを破棄する();
            if (破棄の失敗 is null)
            {
                throw;
            }
            throw new AggregateException(原因, 破棄の失敗);
        }
    }

    private Exception? 作りかけを破棄する()
    {
        try
        {
            Destroy();
            return null;
        }
        catch (Exception 例外)
        {
            return 例外;
        }
    }

    private sealed record 未構築;
    private sealed record 構築中;
    private sealed record 構築済み(Node 根);
    private sealed record 構築に失敗(Exception 原因);
    private union 根の状態(未構築, 構築中, 構築済み, 構築に失敗);
}
