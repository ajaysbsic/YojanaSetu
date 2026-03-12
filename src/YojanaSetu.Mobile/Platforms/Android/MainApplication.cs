using Android.App;
using Android.Runtime;
using YojanaSetu.Mobile.Platforms.Android;

namespace YojanaSetu.Mobile;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override void OnCreate()
	{
		base.OnCreate();
		AndroidNotificationInitializer.CreateChannel();
	}
}
