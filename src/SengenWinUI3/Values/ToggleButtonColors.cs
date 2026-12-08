namespace SengenWinUI3;

/// <summary>ToggleButton の、切れているときと入っているときの状態ごとの色。<see cref="ToggleButton.SetColors"/> が使う。</summary>
public readonly record struct ToggleButtonColors : ILightweightColors
{
    /// <summary>切れているときの色。</summary>
    public ButtonColors Unchecked { get; init; }
    /// <summary>入っているときの色。</summary>
    public ButtonColors Checked { get; init; }

    void ILightweightColors.WriteTo(LightweightResourceTarget 書き先)
    {
        Unchecked.WriteTo(書き先, LightweightResourceStates.Normal);
        Checked.WriteTo(書き先, LightweightResourceStates.Checked);
    }
}
