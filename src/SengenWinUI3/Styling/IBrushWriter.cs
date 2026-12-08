using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 部品の中にある、ブラシを1つ受けて本物へ書く書き手(Border・TextBlock の色の遷移と、Rectangle の塗り)。
// 書き手は、置き方と動きを自分の状態で決めるので、StyleTarget は本物へ直接書かず、この目印の Put へ渡す。
internal interface IBrushWriter
{
    void Put(WinUI.Media.Brush 新しいブラシ);
}
