namespace SengenWinUI3;

// 子の本物を、持ち主の本物のどこへ入れたか。子が離れるときに、子の本物を外す処理を持つ。外せない子の置き場は FixedPlacement が別に持つので、この目印は外せる置き場だけである。
// 子を入れるときに、置き場が作る ChildInsertion の一部として持ち主へ渡し、子の NodeFamily が持ち主と組で覚える。実装は ContentSlot・SelectionChoices・PanelChildren である。
internal interface IChildPlacement
{
    void RemoveElement(Node child); // 子が離れるとき、持ち主が子の覚えを捨てた後に呼ばれる。子の本物を置き場から外す
}
