# StroopwafelCast for Xbox

An Xbox app that shows [StroopwafelCast](https://github.com/StroopwafelCast/stroopwafelcast)'s web app in WebView2. The
server's side of it (what the web app does inside this app, finding servers, signing in with a code) is in the server's
[docs/xbox-app.md](https://github.com/StroopwafelCast/stroopwafelcast/blob/main/docs/xbox-app.md).

[docs]: https://github.com/StroopwafelCast/stroopwafelcast/blob/main/docs

- **What** (the user's choice, 2026-11-30): later it goes to the Store with a private audience; for now it's a package for the user's Xbox in Dev Mode. On the Xbox, WebView2 is only for UWP apps (since November 2023), not the GDK, WinUI 3 or MAUI. Jellyfin's Xbox app (`jellyfin/jellyfin-xbox`) is built the same way. It's GPL-2.0: read it for facts, copy nothing.
- **Where:** its own repo since 2026-12-01 (before, `xbox/` in the server's repo). For working on it next to the server, clone it next to the server's repo (`~/Projects/stroopwafelcast-xbox` beside the server's clone), never inside it.
- **Branches** (the user's call, 2026-12-05, as in the server's repo): `dev` is the default branch. Each change gets a branch off `dev` and a pull request into it. A release is a branch off `dev` that raises `AppVersion`, a pull request into `main`, and the Store build from `main`; then a pull request from `main` back into `dev`. A ruleset keeps both branches to pull requests (no direct or force pushes, no deletion), with the Package build green, merged as merge commits only.
- **The project** (`StroopwafelCast.Xbox`): C#, a classic UWP project (.NET Native in Release), WinUI 2.8 for WebView2, x64 only. It builds on Windows only. Visual Studio opens `StroopwafelCast.Xbox.sln`; it needs the Universal Windows Platform workload. `Directory.Build.props` holds the app's version and stops MSBuild there, so no props from a folder above the repo apply.
  - **`App`:**
    - Mouse mode is off (`RequiresPointerMode = WhenRequested`), so the controller reaches the page as `Gamepad*` keys (Input in [TV layout][docs]).
    - Layout scaling is off. Otherwise the Xbox scales apps 200 %, a 960 × 540 page the web app's breakpoints would take for a tablet.
    - The app uses the whole screen (`UseCoreWindow`), not the TV-safe area: the Xbox has its own overscan setting.
    - The system's Back is swallowed: B is the page's own (`GamepadB`).
    - It opens the saved server, else the address page.
  - **`ServerPage`, the address:**
    - Typed without a scheme, the address gets http://. An http address without a port tries 8097 first (the image's port), then the address as it is. Only the scheme, host and port count.
    - It's a server when `/api/health` answers with a version (`Server.CheckAsync`, 5 s per try). The address and the server's id (`SavedId`, from 0.9.3) are saved in the app's local settings.
    - **On this network** (above the field): the servers `Discovery` finds, as buttons built in code (no bindings, nothing for .NET Native to reflect over): `192.168.1.10:8097 · 0.9.3`, and "Saved" for the saved server's id wherever it now is, listed first. The first found (or the saved one) takes the focus while nobody has moved it or typed (`GettingFocus` with an input device; `TextChanged` against what was pre-filled, since it's raised later for that too). **Pre-selected, A connects: never on its own** (the user's call, 2026-11-30). How servers are found: Discovery in the server's [docs][docs].
    - The page comes back, with the reason, when the server doesn't answer (the list then shows where a moved server is), when the web app asks for it, and when **View is held 2 s**.
  - **`MainPage`, the web app:**
    - The WebView2 is made in code once the page is loaded. One from XAML can't take the focus on the Xbox.
    - **The controller only reaches the page while the browser inside the WebView2 has the focus**, and WinUI 2 only moves it there when Xaml's focus *changes* to the WebView2 after its browser exists (`HandleGettingFocus` → `HandleGotFocus` → `MoveFocus` in its source). On a cold start the Xbox focused the WebView2 at once, before its browser existed. Focusing the already focused control then did nothing, and the controller did nothing until the guide was opened and closed (the user's Xbox, 2026-11-30). So the WebView2 isn't focusable (`IsTabStop`) until its browser exists, and `FocusWeb` goes through the page (focusable for that, without a focus visual) when Xaml has the WebView2 focused already. It runs once the browser exists and for any key that reaches the app instead of the browser, which only happens while the browser hasn't the focus; that press only wakes it.
    - It's transparent until the page paints, over the web app's dark background, so nothing flashes white.
    - Turned off: context menus, the status bar, zoom, autofill (its suggestions put the console's keyboard away) and saving passwords. Dev tools are on only in Debug.
    - The user agent gets ` Xbox StroopwafelCastXbox/<version>`: the web app knows it's in this app by that.
    - When a page load fails on the connection or the certificate, the address page comes back. Other failures (a load cancelled by the next one, an HTTP error) leave the page as it is.
    - New windows open in Edge.
    - Leaving the page closes the WebView2 and its processes (an app gets 1 GB).
    - **Holding View 2 s opens the address page** (`ViewHold`), whatever the server's web app offers (the user's own 0.9.2 had no Change server…, and the TV layout's menu was out of the controller's reach). The browser gets the keys, so the button is seen two ways: the dispatcher's `AcceleratorKeyActivated` (keys pass through it on their way to the browser's input window; WinUI's WebView2 relies on that for Tab) and `Windows.Gaming.Input.Gamepad` read every 100 ms (`GamepadAdded` is listened to, or the list stays empty). A key-up lost to the guide is undone when the window deactivates. If neither works on the console, the fallback is the web posting `change-server` for keyCode 208 held, which only helps new servers.
  - **Manifest** (`Package.appxmanifest`):
    - Device family `Windows.Universal`: Partner Center picks Xbox.
    - Capabilities: `internetClient`; `privateNetworkClientServer` (the home network). No restricted ones: `hevcPlayback` (HEVC in WebView2) was dropped for the first Store submission (2026-12-04). The Store asks why for a restricted capability, and with it the WebView2 on the Xbox didn't decode HEVC anyway (below), so the server converts HEVC for the app.
    - Identity and publisher are the Store listing's (Partner Center → Product Identity; the name was reserved 2026-11-30): `LJFloor.StroopwafelCast`, `CN=6F65AB92-…`, shown as LJFloor. Store ID `9PP75K0WPTL7` (https://apps.microsoft.com/detail/9PP75K0WPTL7). CI's throwaway certificate takes the manifest's Publisher as its subject, so Dev Mode builds have the Store's identity.
    - The tiles, the splash and the address page's logo are drawn by `Art/render.mjs` (below): change the script, not the PNGs.
- **The pictures** (`Art/`): `render.mjs` draws the tiles, the splash, the address page's logo and the Store listing's art from `mark.svg`, a copy of the server repo's `web/src/assets/stroopwafelcast-mark.svg` (drawn by its `scripts/render-logo.mjs`). When the logo changes, copy that file again; then `cd Art && npm ci && npm run render` (headless Chromium from Playwright; the Ubuntu font for the wordmark) and commit the PNGs.
- **The Store listing's art** (`Store/`, uploaded by hand in Partner Center; not in the package), drawn by `Art/render.mjs`, at the sizes Partner Center asks of an app on Xbox (2026-12-05):
  - Store logos: `PosterArt-1440x2160` (2:3) and `BoxArt-2160x2160` (1:1), both required on Xbox and with the title; `AppTile-300x300`, which the Store otherwise takes from the package.
  - `SuperHeroArt-3840x2160` (16:9, shown at the top of the listing): no text or app UI, as asked.
  - Xbox images: `TitledHeroArt-1920x1080` and `BrandedKeyArt-584x800` with the title, `PromotionalSquareArt-1080x1080` without. Microsoft's games guide has dropped branded key art, while the app guide still lists it, along with a "branding bar" it never describes. So its bottom third is left empty.
  - Titles stay in the top two-thirds: the Store lays text over the bottom third, and certification checks that.
- **In the Store** with a private audience (the testers' group): 0.9.3.0 was submitted on 2026-12-05 and passed certification the same day, rated 3+ (PEGI 3, ESRB Everyone). The same package went to the **public audience** on 2026-12-06 (the user's call), passing the same day: from then on it can't be private again. Neither certification signed in to the demo server.
- **Submitting** (`Store/submitting.md`): Partner Center step by step, from the private audience to the notes for certification, updates and going public.
- **The listing's text** (`Store/listing.md`): the description, features, search terms and other fields, and the notes for certification (the demo server, how to sign in, what to try; the reviewer's password only in Partner Center).
- **Building** (`.github/workflows/xbox.yml`, on `windows-2025`: Visual Studio 2026 with the UWP workload and SDK 10.0.26100):
  - It runs on every push to `main` and `dev` and every PR, and by hand (Actions → Xbox app → Run workflow). A Store build is run by hand on `main`.
  - The package version is `Directory.Build.props`'s `AppVersion` with the run number as its fourth part, so each build installs over the last.
  - **A Store build:** Actions → Xbox app → Run workflow with **Store** ticked. The version's fourth part is 0, as the Store wants, and the build also makes the `.msixupload` for Partner Center (the package with its symbols), in the artifact `stroopwafelcast-xbox-<version>-store` next to the `_Test` folder (the same build for Dev Mode, to try what's submitted). Raise `AppVersion` for each submission: the Store refuses a version it has had.
  - Signing uses a self-signed certificate made in the run; Dev Mode doesn't check whose it is.
  - Found on the first runs: packaging wants `mp:PhoneIdentity` in the manifest (APPX1673), and .NET Native lacks parts of .NET. `UriBuilder(Uri)` compiled but would always have thrown, which only the ILTransform warning (ILT0003) told. Read the build's ILT warnings.
  - UWP 6.2.15 (its .NET Native compiler 2.2.15-rel-2605-2102) declares `Microsoft.NET.Native.Runtime.2.3` as 2.3.60521.0 but ships 2.3.60518.0. The app then asked for frameworks newer than `Dependencies\x64` holds, and the Xbox refused the install (0x80073CF3, the user's Xbox, 2026-11-30). So the project stays on 6.2.14, Jellyfin's (runtime 2.2.28604, declared and shipped alike). The job's **Check the dependencies** step fails the build when any framework the app asks for is missing from `Dependencies\x64` or older than asked.
  - The artifact `stroopwafelcast-xbox-<version>` holds the `.msix` and `Dependencies\x64` (the frameworks it needs).
- **Installing it (Dev Mode):**
  1. Activate Dev Mode with the Xbox Dev Mode app from the Store and a Partner Center account (free for individuals since September 2025), then restart into Dev Home.
  2. Turn on the Device Portal in Dev Home's remote access settings.
  3. On a computer, open `https://<xbox>:11443`, Add the `.msix` with the `Dependencies\x64` files, and start it from Dev Home.
  - Retail games don't run in Dev Mode, so this is for testing.
  - Memory limits don't apply under a debugger: try it without one too.
- **Seen on the user's Xbox** (2026-11-30, 0.9.2.7 in Dev Mode): the address page, signing in, the controller with no cursor and no game-controls hint, B going back once, the TV layout at the same size as in Edge, and the controller working straight after a cold start.
  - 2026-12-04, against the demo server: the screen didn't dim through an hour of a series played as it is (H.264). The Device Portal put the app at about 520 MB while it played; its "Running app" CPU stayed at zero, since it doesn't count the WebView2's own processes (those are on its Processes page).
- **To check on the Xbox** (not seen yet; the server's `/tv-test` logs the input, with the server on `npm run dev:lan`):
  - **HEVC: the WebView2 claims it but doesn't decode it** (the server's dev-only media report, `web/src/lib/dev-media-report.ts`, through `npm run dev:lan`, 2026-11-30). `canPlayType` "probably", `MediaSource.isTypeSupported` true and `mediaCapabilities` "supported, smooth, powerEfficient" for HEVC Main and Main10 (and AV1, VP9); the player planned a 10-bit HEVC film (`hvc1.2.4.L120.B0`) as "audio" (the video as it is), and the decoder refused it at once: `video decoder initialization failed with DecoderStatus::Codes::kUnsupportedConfig`, so it fell back to a transcode. 8-bit HEVC not tried yet; since `hevcPlayback` was dropped (2026-12-04), trying it means putting the capability back, with its reason for the Store. The user's TV is SDR, so HDR films are tone-mapped to SDR by the server anyway, as on any SDR screen (an HDR10 series, seen). HDR in the app can't be tried here.
  - Memory holds up over a long evening (a converted film too, and much browsing).
- **Later:**
  - Going public in the Store (it can't be private again after that).
  - Switching the TV's HDR mode and frame rate through a bridge (`HdmiDisplayInformation`), for HDR TVs (not the user's; someone with one has to try it).

## License

GPL-3.0-or-later, like the server: see [LICENSE](LICENSE).
