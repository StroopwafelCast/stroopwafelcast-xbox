using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Windows.Data.Json;
using Windows.Storage;

namespace StroopwafelCast.Xbox;

/// <summary>What a server's health check said: its version, and its id (servers before 0.9.3 have none).</summary>
sealed class ServerHealth
{
    public ServerHealth(string version, string? id)
    {
        Version = version;
        Id = id;
    }

    public string Version { get; }

    public string? Id { get; }
}

/// <summary>A server where a StroopwafelCast answered.</summary>
sealed class FoundServer
{
    public FoundServer(Uri address, ServerHealth health)
    {
        Address = address;
        Health = health;
    }

    public Uri Address { get; }

    public ServerHealth Health { get; }

    /// <summary>One server found two ways (a broadcast's answer, the scan) is listed once.</summary>
    public string Key => Health.Id ?? Address.Authority;
}

/// <summary>
/// The server: found from the address as typed (or on the network, <see cref="Discovery"/>), checked to be a
/// StroopwafelCast, remembered on the console with its id, so it's known again at another address.
/// </summary>
static class Server
{
    const string Key = "server";
    const string IdKey = "serverId";

    /// <summary>The Docker image's port: tried first when an http address has none, and what the scan looks for.</summary>
    public const int ImagePort = 8097;

    // Timeouts per call (CheckAsync): the scan waits much less than someone's typed address.
    static readonly HttpClient Http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };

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

    /// <summary>The saved server's id, when it has one: the address page marks it, wherever it's found.</summary>
    public static string? SavedId
    {
        get => ApplicationData.Current.LocalSettings.Values.TryGetValue(IdKey, out var value) && value is string id ? id : null;
        set
        {
            if (value == null) ApplicationData.Current.LocalSettings.Values.Remove(IdKey);
            else ApplicationData.Current.LocalSettings.Values[IdKey] = value;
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
    public static async Task<FoundServer?> FindAsync(string typed, CancellationToken token)
    {
        foreach (var candidate in Candidates(typed))
            if (await CheckAsync(candidate, TimeSpan.FromSeconds(5), token) is { } health)
                return new FoundServer(candidate, health);
        return null;
    }

    /// <summary>
    /// What a StroopwafelCast there says in its health check (anonymous): a version, and an id; null when nothing
    /// answers in <paramref name="timeout"/> or it isn't one. Only <paramref name="token"/> cancels with an exception.
    /// </summary>
    public static async Task<ServerHealth?> CheckAsync(Uri server, TimeSpan timeout, CancellationToken token)
    {
        using var call = CancellationTokenSource.CreateLinkedTokenSource(token);
        call.CancelAfter(timeout);
        try
        {
            using var response = await Http.GetAsync(new Uri(server, "api/health"), call.Token);
            if (!response.IsSuccessStatusCode) return null;
            var body = await response.Content.ReadAsStringAsync();
            if (!JsonObject.TryParse(body, out var json)) return null;
            var version = Text(json, "version");
            return version == null ? null : new ServerHealth(version, Text(json, "id"));
        }
        catch (Exception) when (!token.IsCancellationRequested)
        {
            // No answer in time, refused, not HTTP, a certificate the console doesn't trust.
            return null;
        }
    }

    /// <summary>A string member of a JSON object, else null.</summary>
    public static string? Text(JsonObject json, string name) =>
        json.TryGetValue(name, out var value) && value.ValueType == JsonValueType.String ? value.GetString() : null;
}
