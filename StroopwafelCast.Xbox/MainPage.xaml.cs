using System;
using Microsoft.Web.WebView2.Core;
using Windows.ApplicationModel;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;
using WebView2 = Microsoft.UI.Xaml.Controls.WebView2;

namespace StroopwafelCast.Xbox;

/// <summary>
/// The web app in WebView2 (the navigation's parameter is the server). Its user agent tells the page it's the Xbox app
/// (`inXboxApp` in web/src/lib/tv/tv-mode.ts); the address page comes back when the server doesn't answer, or when the
/// page asks for it (the web message "change-server": the user menu and the sign-in page).
/// </summary>
public sealed partial class MainPage : Page
{
    Uri? server;
    WebView2? web;

    public MainPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e) => server = e.Parameter as Uri;

    async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (server == null || web != null) return;
        // Transparent until the page paints, over this page's own background: no white flash.
        Environment.SetEnvironmentVariable("WEBVIEW2_DEFAULT_BACKGROUND_COLOR", "00000000");
        // Made here, once the page is on the screen, not in XAML: else it can't take the focus on the Xbox.
        var view = web = new WebView2();
        view.NavigationCompleted += OnNavigationCompleted;
        view.WebMessageReceived += OnWebMessageReceived;
        Root.Children.Add(view);
        try
        {
            await view.EnsureCoreWebView2Async();
        }
        catch (Exception)
        {
            Leave("The browser engine didn't start.");
            return;
        }

        if (web != view) return;
        var core = view.CoreWebView2;
        var settings = core.Settings;
        settings.AreDefaultContextMenusEnabled = false;
        settings.IsStatusBarEnabled = false;
        settings.IsZoomControlEnabled = false;
        // Autofill's suggestions put the console's keyboard away.
        settings.IsGeneralAutofillEnabled = false;
        settings.IsPasswordAutosaveEnabled = false;
#if !DEBUG
        settings.AreDevToolsEnabled = false;
#endif
        var version = Package.Current.Id.Version;
        settings.UserAgent += $" Xbox StroopwafelCastXbox/{version.Major}.{version.Minor}.{version.Build}";
        core.NewWindowRequested += OnNewWindowRequested;
        view.Source = server;
        view.Focus(FocusState.Programmatic);
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        // The browser engine's processes go with the page: the Xbox gives an app 1 GB.
        var view = web;
        web = null;
        if (view == null) return;
        view.NavigationCompleted -= OnNavigationCompleted;
        view.WebMessageReceived -= OnWebMessageReceived;
        if (view.CoreWebView2 != null) view.CoreWebView2.NewWindowRequested -= OnNewWindowRequested;
        Root.Children.Remove(view);
        view.Close();
    }

    void OnNavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
    {
        if (args.IsSuccess) return;
        switch (args.WebErrorStatus)
        {
            case CoreWebView2WebErrorStatus.CertificateCommonNameIsIncorrect:
            case CoreWebView2WebErrorStatus.CertificateExpired:
            case CoreWebView2WebErrorStatus.CertificateRevoked:
            case CoreWebView2WebErrorStatus.CertificateIsInvalid:
                Leave($"{server?.Authority}'s certificate isn't valid.");
                break;
            case CoreWebView2WebErrorStatus.ServerUnreachable:
            case CoreWebView2WebErrorStatus.Timeout:
            case CoreWebView2WebErrorStatus.ErrorHttpInvalidServerResponse:
            case CoreWebView2WebErrorStatus.ConnectionAborted:
            case CoreWebView2WebErrorStatus.ConnectionReset:
            case CoreWebView2WebErrorStatus.Disconnected:
            case CoreWebView2WebErrorStatus.CannotConnect:
            case CoreWebView2WebErrorStatus.HostNameNotResolved:
                Leave($"{server?.Authority} didn't answer.");
                break;
            // Anything else (a navigation cancelled by the next one, an HTTP error) leaves the page as it is.
        }
    }

    void OnWebMessageReceived(WebView2 sender, CoreWebView2WebMessageReceivedEventArgs args)
    {
        string message;
        try
        {
            message = args.TryGetWebMessageAsString();
        }
        catch (Exception)
        {
            return; // Not a string: nothing the app knows.
        }

        if (message == "change-server") Leave(null);
    }

    async void OnNewWindowRequested(CoreWebView2 sender, CoreWebView2NewWindowRequestedEventArgs args)
    {
        // A link to another site opens in Edge, not in a second WebView.
        args.Handled = true;
        if (Uri.TryCreate(args.Uri, UriKind.Absolute, out var uri)) await Launcher.LaunchUriAsync(uri);
    }

    void Leave(string? reason)
    {
        if (Frame.Content != this) return;
        Frame.Navigate(typeof(ServerPage), reason);
        Frame.BackStack.Clear();
    }
}
