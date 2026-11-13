using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace JIGControl.Scanner;

/// HTTPS trust for the JIG Monitoring server. Certificates Windows already trusts are accepted as usual.
/// The server's self-signed certificate is also accepted without installing it on the station, but only that
/// exact certificate (pinned by thumbprint), only for the right host name, and only while it is in date.
public static class ServerTrust
{
    public static HttpClient CreateClient(StationConfig config, TimeSpan timeout) =>
        new(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, cert, _, errors) => IsTrusted(cert, errors, config.PinnedThumbprint),
        })
        {
            BaseAddress = new Uri(config.ApiUrl.TrimEnd('/') + "/"),
            Timeout = timeout,
        };

    public static bool IsTrusted(X509Certificate2? cert, SslPolicyErrors errors, string pinnedThumbprint)
    {
        if (errors == SslPolicyErrors.None) return true;
        // A wrong host name or no certificate is never accepted; only an untrusted chain (self-signed) can be.
        if (cert is null || errors != SslPolicyErrors.RemoteCertificateChainErrors) return false;
        var now = DateTime.Now;
        return string.Equals(cert.Thumbprint, pinnedThumbprint, StringComparison.OrdinalIgnoreCase)
            && now >= cert.NotBefore && now <= cert.NotAfter;
    }
}
