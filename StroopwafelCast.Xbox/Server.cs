using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Windows.Data.Json;
using Windows.Storage;

namespace StroopwafelCast.Xbox;

/// <summary>The server: found from the address as typed, checked to be a StroopwafelCast, remembered on the console.</summary>
static class Server
{
    const string Key = "server";

    /// <summary>The Docker image's port, tried first when an http address has none.</summary>
    const int ImagePort = 8097;

    static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

    static readonly Regex HasPort = new Regex(@"^[a-z][a-z0-9+.-]*://(\[[^\]]*\]|[^/:?#]*):\d+", RegexOptions.IgnoreCase);

    public static Uri? Saved
    {
        get => ApplicationData.Current.LocalSettings.Values.TryGetValue(Key, out var value)
               && value is string text
               && Uri.TryCreate(text, UriKind.Absolute, out var uri)
            ? uri
            : null;
        set
        {
            if (value == null) ApplicationData.Current.LocalSettings.Values.Remove(Key);
            else ApplicationData.Current.LocalSettings.Values[Key] = value.ToString();
        }
    }

    /// <summary>
    /// The addresses to try for what was typed: http:// when it has no scheme, and port 8097 first when an http address
    /// has no port (then the address as it is, for a server on 80). Only the scheme, host and port count.
    /// </summary>
    public static IReadOnlyList<Uri> Candidates(string typed)
    {
        var text = typed.Trim();
        if (text.Length == 0) return Array.Empty<Uri>();
        if (!text.Contains("://")) text = "http://" + text;
        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri)
            || (uri.Scheme != "http" && uri.Scheme != "https")
            || uri.Host.Length == 0)
            return Array.Empty<Uri>();

        var root = new Uri(uri.GetLeftPart(UriPartial.Authority) + "/");
        if (HasPort.IsMatch(text) || uri.Scheme == "https") return new[] { root };
        // Not UriBuilder: .NET Native on UWP doesn't have its Uri constructor. Host keeps an IPv6 address's brackets.
        return new[] { new Uri($"{uri.Scheme}://{uri.Host}:{ImagePort}/"), root };
    }

    /// <summary>The first of the typed address's candidates where a StroopwafelCast answers, else null.</summary>
    public static async Task<Uri?> FindAsync(string typed, CancellationToken token)
    {
        foreach (var candidate in Candidates(typed))
            if (await AnswersAsync(candidate, token)) return candidate;
        return null;
    }

    /// <summary>Whether a StroopwafelCast answers there: its health check (anonymous) names a version.</summary>
    static async Task<bool> AnswersAsync(Uri server, CancellationToken token)
    {
        try
        {
            using var response = await Http.GetAsync(new Uri(server, "api/health"), token);
            if (!response.IsSuccessStatusCode) return false;
            var body = await response.Content.ReadAsStringAsync();
            return JsonObject.TryParse(body, out var json) && json.ContainsKey("version");
        }
        catch (Exception) when (!token.IsCancellationRequested)
        {
            // No answer in time, refused, not HTTP, a certificate the console doesn't trust.
            return false;
        }
    }
}
