using System;
using Windows.Gaming.Input;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Xaml;

namespace StroopwafelCast.Xbox;

/// <summary>
/// Holding View (the two-squares button) for 2 s runs an action, once per press: the way back to the address page
/// whatever the server's web app is (its Change server… needs a new server). The browser inside the WebView2 gets the
/// keys while it has the focus, so the button is seen two ways: the dispatcher's accelerator keys (keys pass through
/// them on their way to the browser's input window; WinUI's WebView2 relies on that for Tab) and the gamepads
/// themselves (Windows.Gaming.Input), which don't depend on the focus.
/// </summary>
sealed class ViewHold : IDisposable
{
    static readonly TimeSpan HoldFor = TimeSpan.FromSeconds(2);

    readonly CoreDispatcher dispatcher;
    readonly Action action;
    readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
    bool keyHeld;
    DateTime? heldSince;
    bool done;

    public ViewHold(CoreDispatcher dispatcher, Action action)
    {
        this.dispatcher = dispatcher;
        this.action = action;
        dispatcher.AcceleratorKeyActivated += OnAcceleratorKey;
        Window.Current.Activated += OnWindowActivated;
        // Gamepad.Gamepads stays empty until something listens for pads being added.
        Gamepad.GamepadAdded += OnGamepadAdded;
        timer.Tick += OnTick;
        timer.Start();
    }

    public void Dispose()
    {
        timer.Stop();
        timer.Tick -= OnTick;
        dispatcher.AcceleratorKeyActivated -= OnAcceleratorKey;
        Window.Current.Activated -= OnWindowActivated;
        Gamepad.GamepadAdded -= OnGamepadAdded;
    }

    void OnAcceleratorKey(CoreDispatcher sender, AcceleratorKeyEventArgs args)
    {
        if (args.VirtualKey != VirtualKey.GamepadView) return;
        switch (args.EventType)
        {
            case CoreAcceleratorKeyEventType.KeyDown:
            case CoreAcceleratorKeyEventType.SystemKeyDown:
                keyHeld = true;
                break;
            case CoreAcceleratorKeyEventType.KeyUp:
            case CoreAcceleratorKeyEventType.SystemKeyUp:
                keyHeld = false;
                break;
        }
    }

    // A key-up lost to the guide mustn't leave the button held.
    void OnWindowActivated(object sender, WindowActivatedEventArgs e)
    {
        if (e.WindowActivationState == CoreWindowActivationState.Deactivated) keyHeld = false;
    }

    static void OnGamepadAdded(object sender, Gamepad pad)
    {
    }

    void OnTick(object sender, object e)
    {
        if (!keyHeld && !PadHeld())
        {
            heldSince = null;
            done = false;
            return;
        }

        var now = DateTime.UtcNow;
        heldSince ??= now;
        if (done || now - heldSince.Value < HoldFor) return;
        done = true;
        action();
    }

    static bool PadHeld()
    {
        try
        {
            foreach (var pad in Gamepad.Gamepads)
                if ((pad.GetCurrentReading().Buttons & GamepadButtons.View) != 0) return true;
        }
        catch (Exception)
        {
            // A pad that went away while being read.
        }

        return false;
    }
}
