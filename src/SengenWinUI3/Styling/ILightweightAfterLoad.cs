using WinUI = Microsoft.UI.Xaml;

namespace SengenWinUI3;

// 状態ごとの色を設定されたとき、部品が読み込まれた後かどうかで何をするかを決める。
// テンプレートは資源を読み込みのときに1回引くので、読み込まれた後に書いただけでは効かない。部品の種類ごとに、引き直させるか、書かずに警告するかが決まる。
internal interface ILightweightAfterLoad
{
    void Write<TColors>(TColors 色, LightweightResourceTarget 書き先, WinUI.FrameworkElement 本物, Node 部品) where TColors : ILightweightColors;
}
