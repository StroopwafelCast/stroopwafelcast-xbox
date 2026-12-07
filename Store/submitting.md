# Submitting to the Store

How a submission goes in Partner Center, step by step: the first one to a private audience, and the later ones. The
text to paste is in [listing.md](listing.md), the images are in this folder. Written 2026-12-05 from Microsoft's
documentation for MSIX apps; where a form differs, the form wins.

## Before you start

- **The package:** Actions → Xbox app → Run workflow, on `main`, with **Store** ticked. The artifact
  `stroopwafelcast-xbox-<version>-store` holds `StroopwafelCast.Xbox_<version>_x64.msixupload`. For 0.9.3.0 that's run
  [47445340226](https://github.com/StroopwafelCast/stroopwafelcast-xbox/actions/runs/47445340226). Its `_Test` folder
  is the same build for Dev Mode, to try what you submit.
- **Screenshots:** PNG, 1920×1080 or 3840×2160, at least one and at most eight for Xbox.
- **The reviewer's password** for `xbox` on the demo server.
- **The testers' email addresses:** personal Microsoft accounts (not work or school accounts), the ones signed in on
  the Xbox and in the Store.

## 1. A private audience group (first time only)

Partner Center → **Engage** → **Customer groups** → **Create new group**:

- Name: `StroopwafelCast testers`.
- Keep **Known user group**, and enter the email addresses (one at least).
- A change to its members can take up to 30 minutes to work. A group can't be renamed or deleted later.

## 2. Start the submission

**Apps and games** → **StroopwafelCast** (the reserved name) → **Start submission**. The sections below can be done in
any order; each shows **Complete** when it's done.

## 3. Pricing and availability

- **Markets:** all (the default).
- **Audience: Private audience**, with the group from step 1.
  > [!WARNING]
  > Never submit with **Public audience** until the app is meant to be public: after one public submission, a later
  > one can't be private again. Leave **Make this product public on** unticked.
- The **link** shown under Private audience is the one testers use (it's also under App identity: "URL if your app is
  only visible to certain people"). People in the group also find the app by searching the Store, signed in.
- **Discoverability:** as it is (with a private audience it only applies to the group).
- **Schedule:** nothing to set; a private audience gets it once it passes.
- **Base price: Free.**

## 4. Properties

- **Category: Entertainment** (it has no subcategories). No secondary category.
- **Support info:**
  - "Does this product access, collect or transmit personal information?" **Yes**: the app sends the sign-in to the
    user's own server. Partner Center may tick it anyway for the network capabilities.
  - Privacy policy URL: `https://stroopwafelcast.org/privacy/`
  - Website: `https://stroopwafelcast.org`
  - Support contact info (required for Xbox): `https://github.com/StroopwafelCast/stroopwafelcast/issues`
- **Product declarations** (seven boxes; three are ticked to start with):
  - Purchases outside the Store's commerce: unticked (nothing is sold).
  - Tested to meet accessibility guidelines: unticked (not tested for it).
  - Install to alternate drives or removable storage: ticked, as it starts.
  - Automatic backups to OneDrive: ticked, as it starts.
  - Record and broadcast clips with Windows features: **untick it**. It starts ticked, but Partner Center warns it's
    only for the Games category.
  - Pen and ink, generative AI: unticked.
- **System requirements:** tick **Xbox controller or gamepad** under **Recommended hardware** only. It's what the app
  is made for (the listing should say which input it takes), and a recommended item never shows a warning or blocks a
  rating. The rest stays empty. The server that's needed goes under the listing's **Additional system requirements**
  (step 7).

## 5. Age ratings

The IARC questionnaire, once per product:

- **I'm ready to complete the International Age Rating Coalition (IARC) questionnaire** (there's no rating from
  elsewhere to enter).
- **App Type: All Other App Types** (not Game, not Social or Communication). The app brings no content: it plays the
  user's own.
- "Will this product use ratings obtained directly from a ratings board, and/or will it be distributed on physical
  media in any region?" **No**.
- Then:
  - **Downloaded App** (ratings-relevant content in the package itself): **No**. The package is the frame, icons and
    all.
  - **User Content Sharing** (talking to or exchanging content with other users by voice, text, images or audio):
    **No**. There's no chat or messaging; on a server, the others only see your name, your picture and a playlist you
    mark Shared, within the household's own server.
  - **Online Content** (content that isn't in the download but is reached through the app, like films in a streaming
    app): **Yes**. It plays the user's films, series, music, TV and radio from their server, with posters and
    descriptions from TMDB. Its follow-up questions are about that content:
  - **Violence**, **Sexuality**, **Language**, **Controlled Substance**: **No** to each. They ask about the content
    sellers create as part of the app's catalog, not about what users bring. StroopwafelCast has no catalog: everything
    it plays is the user's own media on their own server (the demo server's open films are only for the review).
  - **Promotion or Sale of Age-Restricted Products or Activities:** **No**.
  - **Miscellaneous:** shares the location **No**, purchases of digital goods **No**, cash rewards, gift cards or NFTs
    **No**, a web browser or search engine **No** (it only opens a StroopwafelCast server, and only one that answers
    as one), primarily news or educational **No**.
- **Preview ratings**, check what it gives, then save them. Your publisher name and email go to IARC.
  - These answers gave the lowest ratings everywhere, with no interactive elements (2026-12-05): IARC and the
    Microsoft Store 3+, PEGI 3, ESRB Everyone, USK 0, and "all ages" in Brazil, Chile and Russia.
  - Saving takes ticking the agreement to IARC's terms of use (and that you're of age).

## 6. Packages

- Drop the `.msixupload` in first, and wait until it's done analyzing. The device family boxes all start unticked;
  the upload turns them into a table with a box above each column, and ticks every family except Xbox (2026-12-05).
  If it hangs on "Analyzing package", refresh: the package stays listed under **Windows 10 packages**, with the boxes
  unticked again. The banner about Arm (AArch32) doesn't apply: the package is x64 only.
- **Device family availability**, after the upload:
  - **Windows 10/11 Xbox:** ticked.
  - Windows 10/11 Desktop, Windows 10 Mobile, Windows 10 Team, Windows 10 Mixed Reality: unticked. The app is made
    and tried for Xbox only; on a PC, people use the browser.
  - **Let Microsoft decide whether to make this app available to any future device families:** unticked.
- **Save.**

## 7. Store listings

**English (United States)**, from [listing.md](listing.md):

- **Description**, **Product features** (one per box, **Add more** for the next). **What's new** stays empty the
  first time.
- Under **Additional information**: **Copyright and trademark info**, **Additional license terms** (the GPL line), and
  **Developed by** left empty.
- **Keywords** (the search terms; under **Additional information**): Enter after each one. At most 7, and 21 words in
  all.
- **Short description**, and **Short title** `StroopwafelCast` (shown on Xbox where the name doesn't fit).
- **Additional system requirements**, under Minimum: the line about the server.
- **Screenshots:** under **Xbox**. Captions are optional.
- **Store logos:** 2:3 poster art `PosterArt-1440x2160.png`, 1:1 box art `BoxArt-2160x2160.png`.
- **Store display images:** the 1:1 app tile icon (300×300) `AppTile-300x300.png`. Leave the 150×150 and 71×71
  empty: Microsoft's documentation only asks for the 300×300, and without them the Store uses the package's own logos.
- **Additional art:** 16:9 super hero art `SuperHeroArt-3840x2160.png`; the Xbox images: titled hero art
  `TitledHeroArt-1920x1080.png`, featured promotional square art `PromotionalSquareArt-1080x1080.png`, and branded key
  art `BrandedKeyArt-584x800.png` if the form still asks for it.
- No trailers.

## 8. Submission options

- **Publishing hold options:** keep **Publish this submission as soon as it passes certification** (with a private
  audience that's only the group). **Save.**
- **Notes for certification** aren't on this page any more: its **Additional Testing Information** link opens the
  page for them.
  - **Description:** the notes from [listing.md](listing.md). Copied from GitHub's page, a list loses its numbers and
    bullets: type them back, or copy from the file and join the lines. No credentials in the description (the page
    asks for that).
  - **Credentials:** **New credential** twice: `Username` with `xbox`, and `Password` with the reviewer's password
    (in Partner Center only; never in this repo).
  - The demo server has to be up while it's reviewed.
- There's no restricted capabilities section: the package asks for none.

## 9. Submit

**Submit for certification** on the submission's overview. Partner Center shows how far it is and emails you; it can
take a few days. The first submission (2026-12-05) passed the same day, and then showed when it would start
publishing. **Submission options** keeps saying "Recommended" after it's filled in; that doesn't hold anything up.

- **If it fails,** the certification report says why. Fix it, raise `AppVersion` when there's a new package (a release
  branch off `dev` and a pull request into `main`, as in the README), make a Store build on `main`, and update the
  submission.
- **Once it's in the Store,** a tester signed in with an account in the group finds it by searching the Store on the
  Xbox, or opens the private link on a PC or phone. A Store app doesn't run in Dev Mode: leave Dev Mode to try it.
  - **Search lags behind:** a day after 0.9.3.0 passed (2026-12-06), searching on the Xbox still didn't find it, though
    everything was set up right; it showed up after about two days (2026-12-07). Until then, open it by its link: in Edge on the Xbox, type
    `ms-windows-store://pdp/?productid=<Store ID>` (the Store ID is under **Product identity**) and the Store app opens
    its page, with Install. If that page says it isn't available, check the account on the Xbox, the group chosen under
    Private audience, and Discoverability.

## Later: an update, and going public

- **An update:** raise `AppVersion`, make a Store build on `main`, then in Partner Center **Update** (a new submission
  copied from the last), replace the package under Packages, change what's new, and submit. Each package needs a version
  the Store hasn't had.
- **The age rating** has to be taken again when an answer would change (IARC's terms). The app shows the server's
  pages, so that includes a server release: chat or messages between users, purchases, location sharing, or content
  of our own (films or channels StroopwafelCast provides rather than the user's) would each change an answer.
- **Going public:** in a submission, **Pricing and availability** → **Public audience**. Once that's submitted it
  can't be undone. Done on 2026-12-06 with 0.9.3.0: **Update**, only the audience changed, the same package; the overview then
  shows **In Microsoft Store** and **Update in certification** side by side, and the private version stays in the
  Store for the group while the update is checked. It passed the same day, again without anyone signing in to the demo.

## What reviewers may check

- Policy 10.13.4 for Xbox: no browsing of the console's files or the operating system, and no Microsoft account
  passwords asked for. The app does neither; the server's folder picker is in Administration, which the reviewer's
  account (not an administrator) doesn't see.
- Policy 10.1.1: the listing describes what the app needs. It says a StroopwafelCast server is needed and that the app
  has no content of its own.
- Policy 10.2.5: on Xbox, installed and updated only through the Store, as the package is.

Sources: Microsoft Learn, [Create an app submission](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/create-app-submission),
[visibility options](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/visibility-options),
[customer groups](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/create-customer-groups),
[properties](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/enter-app-properties),
[support info](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/support-info),
[product declarations](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/product-declarations),
[age ratings](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/age-ratings),
[packages](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/upload-app-packages),
[store listing](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/add-and-edit-store-listing-info),
[images](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/screenshots-and-images),
[submission options](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/manage-submission-options),
[Store policies](https://learn.microsoft.com/en-us/windows/apps/publish/store-policies).
