namespace SengenWinUI3;

// 子の本物を、持ち主の本物のどこへ入れたか。子が離れるときの、外せるかの判断と、子の本物を外す処理を持つ。
// 子を入れるときに、置き場が作る ChildInsertion の一部として持ち主へ渡し、子の NodeFamily が持ち主と組で覚える。実装は ContentSlot・SelectionChoices・PanelChildren・FixedPlacement である。
internal interface IChildPlacement
{
    void ThrowIfCannotRemove(Node child) { } // 子が離れる前に、状態を変えずに呼ばれる。外せない子なら例外を投げる

    void RemoveElement(Node child); // 子が離れるとき、持ち主が子の覚えを捨てた後に呼ばれる。子の本物を置き場から外す
}
