using Android.App;
using Android.Runtime;

namespace CookBook.Presentation.MauiApplication.Platforms.Android;

[Application]
public class MainApplication(IntPtr handle, JniHandleOwnership ownership)
    : Microsoft.Maui.MauiApplication(handle, ownership)
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
