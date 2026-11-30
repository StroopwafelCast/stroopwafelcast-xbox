using Windows.ApplicationModel.Activation;
using Windows.UI.Core;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace StroopwafelCast.Xbox;

/// <summary>
/// The app: the controller without the cursor, a 1920-wide layout, the whole screen. It opens the saved server, else
/// the address page.
/// </summary>
sealed partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // Mouse mode off: WebView2 then hands the page the controller as Gamepad* keys (web/src/lib/tv/commands.ts).
        RequiresPointerMode = ApplicationRequiresPointerMode.WhenRequested;
        // The Xbox scales apps 200 % (960 × 540) by default; the web app's breakpoints would take that for a tablet.
        ApplicationViewScaling.TrySetDisableLayoutScaling(true);
    }

    protected override void OnLaunched(LaunchActivatedEventArgs e)
    {
        if (!(Window.Current.Content is Frame frame))
        {
            // The whole screen, not the TV-safe area inside it: the Xbox has its own overscan setting.
            ApplicationView.GetForCurrentView().SetDesiredBoundsMode(ApplicationViewBoundsMode.UseCoreWindow);
            // B is the page's own Back (it gets GamepadB); the system's Back mustn't act too.
            SystemNavigationManager.GetForCurrentView().BackRequested += (sender, args) => args.Handled = true;
            frame = new Frame();
            Window.Current.Content = frame;
        }

        if (e.PrelaunchActivated) return;
        if (frame.Content == null)
        {
            var server = Server.Saved;
            if (server == null) frame.Navigate(typeof(ServerPage));
            else frame.Navigate(typeof(MainPage), server);
        }

        Window.Current.Activate();
    }
}
