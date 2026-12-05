# The Store listing

What goes into Partner Center for the Xbox app, kept here so each submission starts from the last one. The reviewer's
password never goes here, nor in the notes' text: it goes under **Credentials** in Partner Center only.

## Product name

StroopwafelCast

## Short description

Your own media server on your Xbox: films, series, music, live TV and radio from your StroopwafelCast server.

## Description

StroopwafelCast puts your own media server on your Xbox: your films, series, music, live TV and radio, on the big
screen and played with the controller.

StroopwafelCast is a free and open-source media server that you run yourself, on a PC, a NAS or in Docker. This app is
its Xbox client. It finds the server on your home network, lets you sign in with a code you approve on your phone, and
plays what's on it.

The app comes with no content. It needs a StroopwafelCast server with your own media: see stroopwafelcast.org for how
to install one.

## Product features

1. Finds your StroopwafelCast server on your home network, or connects to it by its address
2. Sign in with a code approved on your phone: no typing with the controller
3. Films and series with posters, descriptions and cast
4. Continue watching and Next up, with skip intro and credits
5. Plays what the console can't on its own: your server converts the video while you watch
6. Subtitles, chapters, audio tracks and seek previews
7. DVD menus
8. Live TV with a programme guide, and recordings, from your server's channels
9. Radio, from internet stations or FM and DAB+ on your server
10. Music: artists, albums, songs and playlists
11. Everyone in the house signs in with their own watch history and favourites
12. Free and open source

## Search terms

media server, home media, movies, TV shows, live TV, music, open source

## Other fields

- **Copyright and trademark info:** © 2026 StroopwafelCast contributors
- **Additional license terms:** StroopwafelCast is free software, licensed under the GNU General Public License,
  version 3. Its source code is at https://github.com/StroopwafelCast/stroopwafelcast-xbox. Where these terms differ
  from the Standard Application License Terms, the GNU General Public License applies.
- **Developed by:** empty (the listing shows the publisher's name under Published by anyway).
- **Website:** https://stroopwafelcast.org
- **Support contact:** https://github.com/StroopwafelCast/stroopwafelcast/issues
- **Privacy policy:** https://stroopwafelcast.org/privacy/
- **Additional system requirements:** A StroopwafelCast server (free, from stroopwafelcast.org) on your network or on
  the internet.
- **Category:** Entertainment

## Notes for certification

The **Description** on Partner Center's Additional Testing Information page. Under **Credentials** there: **Username**
`xbox`, and **Password** the reviewer's password.

StroopwafelCast is the Xbox client for StroopwafelCast, a free and open-source media server that people run themselves
(GPL-3.0). The app has no content of its own. It shows the user's own server in WebView2, and adds what a console needs:
finding servers on the local network, the controller, and signing in with a code approved on a phone.

Both are open source:

- The app: https://github.com/StroopwafelCast/stroopwafelcast-xbox
- The server: https://github.com/StroopwafelCast/stroopwafelcast
- Website and privacy policy: https://stroopwafelcast.org, https://stroopwafelcast.org/privacy/

For review we run a demo server with openly licensed content only: the Blender Foundation's open films (CC BY), an
independent series and an album released under Creative Commons (CC BY-NC-SA), and a TV channel and a radio station
made from them.

1. Start the app. On the first page, enter `demo.stroopwafelcast.org` and press Connect.
2. Sign in with the username and password under Credentials.
3. Things to try: play a film; play an episode of the series (Skip intro shows during its intro); Live TV and its
   guide; Radio; Music.

The controller: the D-pad or left stick moves, A selects, B goes back, X opens an item's menu, Y searches, LB and RB
switch tabs. Holding View for 2 seconds goes back to the server address page.

Capabilities: `internetClient`, and `privateNetworkClientServer` to find and reach a server on the home network. No
restricted capabilities. The app itself collects no data; the server belongs to the user (see the privacy policy).
