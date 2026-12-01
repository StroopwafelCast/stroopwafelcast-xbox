using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Windows.Data.Json;
using Windows.Networking;
using Windows.Networking.Connectivity;

namespace StroopwafelCast.Xbox;

/// <summary>
/// Finding servers on the network for the address page (docs/discovery.md), two ways at once for about 6 s: a UDP
/// broadcast servers answer (host networking, installs without Docker, any port), and a scan of this console's own
/// network for port 8097 (Docker's bridge network, which no broadcast crosses). Every server is checked with its health
/// check before it's reported, and reported once. Run on the UI thread: the reports come back on it.
/// </summary>
static class Discovery
{
    const string Question = "stroopwafelcast:discover:1";
    static readonly TimeSpan Listen = TimeSpan.FromSeconds(6);
    static readonly TimeSpan ScanTimeout = TimeSpan.FromMilliseconds(1200);
    const int ScanAtOnce = 48;

    public static async Task RunAsync(Action<FoundServer> found, CancellationToken token)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void Report(FoundServer server)
        {
            if (!token.IsCancellationRequested && seen.Add(server.Key)) found(server);
        }

        var networks = LocalNetworks();
        await Task.WhenAll(BroadcastAsync(networks, Report, token), ScanAsync(networks, Report, token));
    }

    sealed class LocalNetwork
    {
        public LocalNetwork(IPAddress address, int prefix)
        {
            Address = address;
            Prefix = prefix;
        }

        public IPAddress Address { get; }

        public int Prefix { get; }
    }

    /// <summary>The console's private IPv4 networks (Ethernet, Wi-Fi): its address and prefix on each.</summary>
    static List<LocalNetwork> LocalNetworks()
    {
        var networks = new List<LocalNetwork>();
        foreach (var host in NetworkInformation.GetHostNames())
        {
            if (host.Type != HostNameType.Ipv4 || host.IPInformation?.PrefixLength is not byte prefix) continue;
            if (!IPAddress.TryParse(host.CanonicalName, out var address) || !IsPrivate(address)) continue;
            networks.Add(new LocalNetwork(address, prefix));
        }
        return networks;
    }

    static bool IsPrivate(IPAddress address)
    {
        var b = address.GetAddressBytes();
        return b.Length == 4 && (b[0] == 10 || (b[0] == 172 && b[1] >= 16 && b[1] <= 31) || (b[0] == 192 && b[1] == 168));
    }

    static uint ToNumber(IPAddress address)
    {
        var b = address.GetAddressBytes();
        return (uint)b[0] << 24 | (uint)b[1] << 16 | (uint)b[2] << 8 | b[3];
    }

    static IPAddress FromNumber(uint n) => new IPAddress(new[] { (byte)(n >> 24), (byte)(n >> 16), (byte)(n >> 8), (byte)n });

    static uint Mask(int prefix) => prefix <= 0 ? 0 : prefix >= 32 ? uint.MaxValue : ~(uint.MaxValue >> prefix);

    /// <summary>The hosts of the network's own /24 around the console (or its smaller subnet), not the console itself.</summary>
    static IEnumerable<IPAddress> Hosts(LocalNetwork network)
    {
        var own = ToNumber(network.Address);
        var mask = Mask(Math.Max(network.Prefix, 24));
        var first = own & mask;
        var broadcast = first | ~mask;
        for (var n = first + 1; n < broadcast; n++)
            if (n != own) yield return FromNumber(n);
    }

    static async Task BroadcastAsync(List<LocalNetwork> networks, Action<FoundServer> report, CancellationToken token)
    {
        UdpClient udp;
        try
        {
            udp = new UdpClient(new IPEndPoint(IPAddress.Any, 0)) { EnableBroadcast = true };
        }
        catch (SocketException)
        {
            return;
        }

        var checks = new List<Task>();
        using (udp)
        using (token.Register(() => udp.Dispose()))
        {
            // To everyone on every network (Windows sends 255.255.255.255 out of one only), twice: a datagram can get lost.
            var question = Encoding.ASCII.GetBytes(Question);
            var targets = new List<IPEndPoint> { new IPEndPoint(IPAddress.Broadcast, Server.ImagePort) };
            foreach (var network in networks)
                targets.Add(new IPEndPoint(FromNumber(ToNumber(network.Address) | ~Mask(network.Prefix)), Server.ImagePort));
            var sending = SendAsync(udp, question, targets);

            var deadline = DateTime.UtcNow + Listen;
            while (!token.IsCancellationRequested)
            {
                var left = deadline - DateTime.UtcNow;
                if (left <= TimeSpan.Zero) break;
                var receive = udp.ReceiveAsync();
                if (await Task.WhenAny(receive, Task.Delay(left)) != receive)
                {
                    // Ended by closing the socket below; its exception is expected.
                    _ = receive.ContinueWith(t => t.Exception, TaskContinuationOptions.OnlyOnFaulted);
                    break;
                }
                UdpReceiveResult answer;
                try
                {
                    answer = await receive;
                }
                catch (SocketException)
                {
                    continue;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                checks.Add(CheckAnswerAsync(answer, report, token));
            }
            await sending;
        }
        await Task.WhenAll(checks);
    }

    static async Task SendAsync(UdpClient udp, byte[] question, List<IPEndPoint> targets)
    {
        for (var round = 0; round < 2; round++)
        {
            foreach (var target in targets)
            {
                try
                {
                    await udp.SendAsync(question, question.Length, target);
                }
                catch (Exception)
                {
                    // A network without broadcast, or the socket closed: the scan still looks.
                }
            }
            await Task.Delay(1000);
        }
    }

    /// <summary>An answer to the broadcast: the server at the address it came from, on the port it names.</summary>
    static async Task CheckAnswerAsync(UdpReceiveResult answer, Action<FoundServer> report, CancellationToken token)
    {
        try
        {
            if (!JsonObject.TryParse(Encoding.UTF8.GetString(answer.Buffer), out var json)) return;
            if (Server.Text(json, "app") != "StroopwafelCast") return;
            var scheme = Server.Text(json, "scheme") ?? "http";
            if (scheme != "http" && scheme != "https") return;
            var port = json.TryGetValue("port", out var value) && value.ValueType == JsonValueType.Number ? (int)value.GetNumber() : 0;
            if (port <= 0 || port > 65535) return;
            var address = new Uri($"{scheme}://{answer.RemoteEndPoint.Address}:{port}/");
            var id = Server.Text(json, "id");
            var health = await Server.CheckAsync(address, TimeSpan.FromSeconds(3), token);
            if (health != null && (id == null || health.Id == id)) report(new FoundServer(address, health));
        }
        catch (Exception)
        {
            // Not an answer after all, or the page was left.
        }
    }

    /// <summary>Port 8097 on every host of the console's network, a few at a time, briefly each.</summary>
    static async Task ScanAsync(List<LocalNetwork> networks, Action<FoundServer> report, CancellationToken token)
    {
        var hosts = networks.SelectMany(Hosts).Distinct().ToList();
        using var gate = new SemaphoreSlim(ScanAtOnce);
        var checks = hosts.Select(async host =>
        {
            try
            {
                await gate.WaitAsync(token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            try
            {
                var address = new Uri($"http://{host}:{Server.ImagePort}/");
                if (await Server.CheckAsync(address, ScanTimeout, token) is { } health) report(new FoundServer(address, health));
            }
            catch (Exception)
            {
                // The page was left.
            }
            finally
            {
                gate.Release();
            }
        }).ToList();
        await Task.WhenAll(checks);
    }
}
