namespace SengenWinUI3;

// 部品を子として持てるもの(部品・浮かぶ部品の中身・ウインドウ)。子の本物を自分の本物へ入れることと、子として登録することを1つの操作にする。
internal interface IChildOwner
{
    void AdoptChild(Node child, IChildPlacement placement, Action 本物へ入れる); // 本物へ入れてから登録する。入れるのに失敗したら登録しない。置き場は子が離れるときに使う

    void ForgetChild(Node child) { } // 子が Detach か Destroy で離れるとき、置き場が子の本物を外す前に呼ばれる。子の覚えを持つ持ち主は、覚えを捨てる
}
