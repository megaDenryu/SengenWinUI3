namespace SengenWinUI3;

// 未選択どうしと、同じ位置どうしを等しいとする。SelectionIndex の union は、場合の中身の等しさを決めていないため。
internal sealed class SelectionIndexComparer : IEqualityComparer<SelectionIndex>
{
    internal static readonly SelectionIndexComparer Instance = new();

    private SelectionIndexComparer()
    {
    }

    public bool Equals(SelectionIndex x, SelectionIndex y) => x.ToWinUI() == y.ToWinUI();

    public int GetHashCode(SelectionIndex obj) => obj.ToWinUI();
}
