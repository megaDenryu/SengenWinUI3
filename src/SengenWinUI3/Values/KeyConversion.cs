using Windows.System;

namespace SengenWinUI3;

// Key と VirtualKey の対応は、この1つの表だけが持つ。両方向の変換はこの表から作るので、片方向だけ足し忘れることは無い。
// Key に値を足したら、この表へ1行足す。足し忘れは、最初に引いたときに Trace の警告で知らせ、そのキーは Key.Other の扱いになる(例外にしない)。
internal static class KeyConversion
{
    // 範囲の4組は、Key と VirtualKey の両方で途切れず同じ順に並んでいることに頼る。
    private static readonly (Key キー, VirtualKey 本物のキー)[] 対応表 =
    [
        .. 連番(Key.A, VirtualKey.A, 26),
        .. 連番(Key.Number0, VirtualKey.Number0, 10),
        .. 連番(Key.NumberPad0, VirtualKey.NumberPad0, 10),
        .. 連番(Key.F1, VirtualKey.F1, 12),
        (Key.Enter, VirtualKey.Enter),
        (Key.Escape, VirtualKey.Escape),
        (Key.Tab, VirtualKey.Tab),
        (Key.Space, VirtualKey.Space),
        (Key.Back, VirtualKey.Back),
        (Key.Delete, VirtualKey.Delete),
        (Key.Insert, VirtualKey.Insert),
        (Key.Home, VirtualKey.Home),
        (Key.End, VirtualKey.End),
        (Key.PageUp, VirtualKey.PageUp),
        (Key.PageDown, VirtualKey.PageDown),
        (Key.Left, VirtualKey.Left),
        (Key.Up, VirtualKey.Up),
        (Key.Right, VirtualKey.Right),
        (Key.Down, VirtualKey.Down),
        (Key.Shift, VirtualKey.Shift),
        (Key.Control, VirtualKey.Control),
        (Key.Menu, VirtualKey.Menu),
    ];

    // 本物のキーから Key へ引くときだけ、左右の区別を同じ Key にまとめる。
    private static readonly (Key キー, VirtualKey 本物のキー)[] 左右の別名の表 =
    [
        (Key.Shift, VirtualKey.LeftShift),
        (Key.Shift, VirtualKey.RightShift),
        (Key.Control, VirtualKey.LeftControl),
        (Key.Control, VirtualKey.RightControl),
        (Key.Menu, VirtualKey.LeftMenu),
        (Key.Menu, VirtualKey.RightMenu),
    ];

    private static readonly Dictionary<Key, VirtualKey> キーから本物へ = 表を検査して作る();
    private static readonly Dictionary<VirtualKey, Key> 本物からキーへ = [.. 対応表.Concat(左右の別名の表).Select(組 => KeyValuePair.Create(組.本物のキー, 組.キー))];

    /// <summary>対応する WinUI のキーを返す。表に無いキー(Key.Other と、表へ足し忘れた値)は null を返す。</summary>
    internal static VirtualKey? ToVirtualKey(this Key キー) => キーから本物へ.TryGetValue(キー, out VirtualKey 本物のキー) ? 本物のキー : null;

    internal static Key ToKey(this VirtualKey キー) => 本物からキーへ.TryGetValue(キー, out Key 対応するキー) ? 対応するキー : Key.Other;

    private static IEnumerable<(Key キー, VirtualKey 本物のキー)> 連番(Key 先頭のキー, VirtualKey 先頭の本物のキー, int 個数) =>
        Enumerable.Range(0, 個数).Select(i => (先頭のキー + i, 先頭の本物のキー + i));

    private static Dictionary<Key, VirtualKey> 表を検査して作る()
    {
        Dictionary<Key, VirtualKey> 表 = [.. 対応表.Select(組 => KeyValuePair.Create(組.キー, 組.本物のキー))];
        foreach (Key キー in Enum.GetValues<Key>())
        {
            if (キー != Key.Other && !表.ContainsKey(キー)) System.Diagnostics.Trace.TraceWarning($"Key.{キー} が KeyConversion の表に無い。このキーのショートカットは登録されず、押されても Key.Other になる");
        }
        return 表;
    }
}
