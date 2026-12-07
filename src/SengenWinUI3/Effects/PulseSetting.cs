namespace SengenWinUI3;

// PulseOpacity が部品へ付けた点滅の設定。部品が持ち、点滅している間だけ在る。Style の不透明度を替えたときに、この設定で点滅を始め直す。
internal sealed record PulseSetting(Ratio Lowest, TimeSpan Period);
