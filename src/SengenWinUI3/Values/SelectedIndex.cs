namespace SengenWinUI3;

/// <summary>0 始まりの選択済みの位置。選ぶ部品の内側だけで使う。</summary>
internal sealed class SelectedIndex : IEquatable<SelectedIndex>
{
    private SelectedIndex(int index) => Index = index;

    /// <summary>0 始まりの位置。</summary>
    public int Index { get; }

    // WinUI の未選択を除いた位置だけを、SelectionIndex.FromWinUI から受け取る。
    internal static SelectedIndex FromWinUI(int index) => new(index);

    public bool Equals(SelectedIndex? other) => other is not null && Index == other.Index;

    public override bool Equals(object? obj) => obj is SelectedIndex 位置 && Equals(位置);

    public override int GetHashCode() => Index.GetHashCode();
}
