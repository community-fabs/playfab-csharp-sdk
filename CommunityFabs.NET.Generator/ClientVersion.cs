using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace CommunityFabs.NET.Generator;

/// <summary>
/// CommunityFabs.NET versions itself rather than riding PlayFab's number, so that "2.0.1" means
/// the first patch after 2.0.0 to whoever reads it. The older packages keep parity with
/// PlayFab's release; the client's number is its own.
/// </summary>
static class ClientVersion
{
    /// <summary>Names recorded in the props file. These must match the props template.</summary>
    const string PROPS_VERSION = "ClientSdkVersion";
    const string PROPS_FINGERPRINT = "PlayFabApiFingerprint";

    /// <summary>Where the client starts, and where its patch counter begins.</summary>
    const string FLOOR = "2.0.0";

    /// <summary>
    /// Fingerprint of the upstream documents this run consumed. Order-independent, because the
    /// definitions are fetched concurrently: the individual digests are sorted before being
    /// digested, so a rerun against unchanged inputs yields the same value.
    /// </summary>
    public static string Fingerprint(IReadOnlyDictionary<string, string> rawDocuments)
    {
        var joined = new StringBuilder();
        foreach (var path in rawDocuments.Keys.OrderBy(key => key, StringComparer.Ordinal))
        {
            joined.Append(path).Append('=').Append(Digest(rawDocuments[path])).Append('\n');
        }

        return "sha256:" + Digest(joined.ToString());
    }

    static string Digest(string text) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    /// <summary>
    /// The next client version, given the record the previous run left behind.
    ///
    /// A run that pulled different upstream documents bumps the patch, because bringing in a
    /// PlayFab change is the event that should release a new client on its own. A run that pulled
    /// the same documents leaves the version alone, which keeps the generator idempotent.
    ///
    /// To release a change that is ours rather than PlayFab's, edit the recorded number by hand:
    /// a hand-set version is preserved verbatim until the upstream fingerprint moves, so the
    /// generated props file is a record rather than a value that gets recomputed every run.
    /// </summary>
    public static string Next(string? recordedVersion, string? recordedFingerprint, string fingerprint)
    {
        var segments = (recordedVersion ?? string.Empty).Split('.');
        if (segments.Length != 3 || !int.TryParse(segments[2], out var patch))
        {
            // Nothing usable recorded yet, so this is the client's first release under its own
            // numbering: start at the floor rather than bumping from a phantom. System.Version
            // is deliberately unused here, because it reads a three-part version as having no
            // revision at all (-1) rather than a patch of that third number.
            return FLOOR;
        }

        if (recordedFingerprint != fingerprint)
        {
            patch += 1;
        }

        return $"{segments[0]}.{segments[1]}.{patch}";
    }

    /// <summary>Reads the version record back out of a previously rendered props file.</summary>
    public static (string? Version, string? Fingerprint) Read(string propsPath)
    {
        if (!File.Exists(propsPath))
        {
            return (null, null);
        }

        // Both elements sit under <PropertyGroup>, so this cannot be a direct-child lookup.
        var root = XDocument.Load(propsPath).Root;
        return (
            root?.Descendants(PROPS_VERSION).FirstOrDefault()?.Value.Trim(),
            root?.Descendants(PROPS_FINGERPRINT).FirstOrDefault()?.Value.Trim());
    }
}
