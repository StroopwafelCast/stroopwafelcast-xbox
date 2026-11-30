using System.Threading;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace StroopwafelCast.Xbox;

/// <summary>
/// The server's address: on the first start, when the server didn't answer (the reason comes as the navigation's
/// parameter), and when the web app asked to change it. Filled in with the saved address.
/// </summary>
public sealed partial class ServerPage : Page
{
    public ServerPage() => InitializeComponent();

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        Address.Text = Server.Saved?.ToString().TrimEnd('/') ?? "";
        ShowError(e.Parameter as string);
    }

    void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (Address.Text.Length == 0) Address.Focus(FocusState.Keyboard);
        else ConnectButton.Focus(FocusState.Keyboard);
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

        Server.Saved = found;
        Frame.Navigate(typeof(MainPage), found);
        Frame.BackStack.Clear();
    }

    void ShowError(string? message)
    {
        Error.Text = message ?? "";
        Error.Visibility = message == null ? Visibility.Collapsed : Visibility.Visible;
    }
}
