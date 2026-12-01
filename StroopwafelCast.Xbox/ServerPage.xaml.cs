using System;
using System.Threading;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace StroopwafelCast.Xbox;

/// <summary>
/// The server's address: on the first start, when the server didn't answer (the reason comes as the navigation's
/// parameter), when the web app asked to change it, and when View was held. Filled in with the saved address; servers
/// found on the network are listed above it (the saved one, by its id, first and marked), the first found taking the
/// focus while nobody has moved it or typed: A connects, never on its own.
/// </summary>
public sealed partial class ServerPage : Page
{
    CancellationTokenSource? looking;
    // Whether a server found may take the focus: until someone moves it or types.
    bool focusFree = true;
    string prefilled = "";

    public ServerPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        Address.Text = prefilled = Server.Saved?.ToString().TrimEnd('/') ?? "";
        ShowError(e.Parameter as string);
        // Raised later for the text set here too, so only a change from it counts as typing.
        Address.TextChanged += (sender, args) =>
        {
            if (Address.Text != prefilled) focusFree = false;
        };
        Discover();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e) => looking?.Cancel();

    void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (Address.Text.Length == 0) Address.Focus(FocusState.Keyboard);
        else ConnectButton.Focus(FocusState.Keyboard);
    }

    // Raised as the focus moves (GotFocus comes later): only a controller's or keyboard's move counts, not this page's.
    void OnGettingFocus(UIElement sender, GettingFocusEventArgs args)
    {
        if (args.InputDevice != FocusInputDeviceKind.None) focusFree = false;
    }

    async void Discover()
    {
        var cts = looking = new CancellationTokenSource();
        Looking.IsActive = true;
        try
        {
            await Discovery.RunAsync(Add, cts.Token);
        }
        catch (Exception)
        {
            // Left the page, or no network: the address can still be typed.
        }
        if (cts.IsCancellationRequested) return;
        Looking.IsActive = false;
        if (FoundList.Children.Count == 0) FoundSection.Visibility = Visibility.Collapsed;
    }

    void Add(FoundServer server)
    {
        var saved = server.Health.Id != null && server.Health.Id == Server.SavedId;
        var button = new Button
        {
            Content = $"{server.Address.Authority} · {server.Health.Version}" + (saved ? " · Saved" : ""),
            FontSize = 28,
            Padding = new Thickness(32, 12, 32, 12),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            Tag = server,
        };
        button.Click += OnFound;
        // The saved server first (it may have moved to another address), the rest in the order found.
        if (saved) FoundList.Children.Insert(0, button);
        else FoundList.Children.Add(button);
        if (focusFree && (saved || FoundList.Children.Count == 1)) button.Focus(FocusState.Keyboard);
    }

    void OnFound(object sender, RoutedEventArgs e)
    {
        if (!(sender is Button button) || !(button.Tag is FoundServer server)) return;
        Address.Text = server.Address.ToString().TrimEnd('/');
        Submit();
    }

    void OnConnect(object sender, RoutedEventArgs e) => Submit();

    void OnAddressKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter) return;
        e.Handled = true;
        Submit();
    }

    async void Submit()
    {
        if (!ConnectButton.IsEnabled) return;
        var typed = Address.Text.Trim();
        if (Server.Candidates(typed).Count == 0)
        {
            ShowError(typed.Length == 0 ? null : "That isn't a web address.");
            Address.Focus(FocusState.Keyboard);
            return;
        }

        ShowError(null);
        ConnectButton.IsEnabled = false;
        Checking.IsActive = true;
        // Up to two tries of 5 s each (port 8097, then the address as it is): Server.FindAsync.
        var found = await Server.FindAsync(typed, CancellationToken.None);
        Checking.IsActive = false;
        ConnectButton.IsEnabled = true;
        if (found == null)
        {
            ShowError($"No StroopwafelCast answered at {typed}.");
            ConnectButton.Focus(FocusState.Keyboard);
            return;
        }

        Server.Saved = found.Address;
        Server.SavedId = found.Health.Id;
        Frame.Navigate(typeof(MainPage), found.Address);
        Frame.BackStack.Clear();
    }

    void ShowError(string? message)
    {
        Error.Text = message ?? "";
        Error.Visibility = message == null ? Visibility.Collapsed : Visibility.Visible;
    }
}
