namespace SengenWinUI3;

// 処理済みの印(Handled)を持つ出来事1回分の呼び出し。出来事の引数と処理を持つ構造体が実装し、EventHandledState.Lend へ渡す。
// Handled の読みと書きを1つの窓口に揃えるので、別々の引数で渡して取り違える道が無い。構造体で渡すので、出来事のたびにクロージャもデリゲートも作らない。
internal interface IHandledDispatch
{
    // 出来事の引数の Handled。
    bool Handled { get; set; }

    // 処理を呼ぶ。札を、処理へ渡す入力の値に包んで渡す。
    void Invoke(EventHandledState 札);
}
