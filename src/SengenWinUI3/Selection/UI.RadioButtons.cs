namespace SengenWinUI3;

public static partial class UI
{
    /// <summary>未選択の選択肢の集まりを作る。選択肢は AddChoice で入れ、初期選択はその後で SetSelected へ渡す。値の等しさが決まっていない型(union など)は、valueComparer で比べ方を渡す。</summary>
    public static RadioButtons<TValue> RadioButtons<TValue>(Style? style = null, IEqualityComparer<TValue>? valueComparer = null) where TValue : notnull => StyleIfGiven(new RadioButtons<TValue>(valueComparer), style);

    /// <summary>選択肢(値と部品の組)を入れた、未選択の選択肢の集まりを作る。</summary>
    public static RadioButtons<TValue> RadioButtons<TValue>((TValue Value, Node Content)[] choices, Style? style = null, IEqualityComparer<TValue>? valueComparer = null) where TValue : notnull =>
        StyleIfGiven(選択肢を入れる(RadioButtons<TValue>(valueComparer: valueComparer), choices), style);

    /// <summary>選択肢(値と部品の組)を入れてから、初期選択を値で設定した選択肢の集まりを作る。初期選択の値が選択肢に無いときは、Trace の警告を出して未選択のままにする。</summary>
    public static RadioButtons<TValue> RadioButtons<TValue>((TValue Value, Node Content)[] choices, TValue selected, Style? style = null, IEqualityComparer<TValue>? valueComparer = null) where TValue : notnull =>
        StyleIfGiven(選択肢を入れる(RadioButtons<TValue>(valueComparer: valueComparer), choices).SetSelected(selected), style);

    private static RadioButtons<TValue> 選択肢を入れる<TValue>(RadioButtons<TValue> 部品, (TValue Value, Node Content)[] choices) where TValue : notnull
    {
        foreach ((TValue 値, Node 中身) in choices) _ = 部品.AddChoice(値, 中身);
        return 部品;
    }
}
