using System.Reflection;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET.Generator.Templates.Models;

public class SdkConstants
{
    public required string SdkVersion { get; set; }
    public required string BuildIdentifier { get; set; }
    public required int BuildOffset { get; set; }

    /// <summary>
    /// CommunityFabs.NET's own semver. It does not follow <see cref="SdkVersion"/>, so that a
    /// client version can mean something to a consumer instead of mirroring PlayFab's releases.
    /// </summary>
    public required string ClientVersion { get; set; }

    /// <summary>
    /// Fingerprint of the upstream API definitions this run consumed. Recorded so the next run
    /// can tell an upstream change from a re-run, and therefore whether the patch digit moved.
    /// </summary>
    public required string ApiFingerprint { get; set; }

    public string PublishVersion {
        get
        {
            var versionSegments = SdkVersion.Split('.');
            int patchVersion = versionSegments.Length > 2 ? int.Parse(versionSegments[2]) : 0;
            patchVersion += BuildOffset;
            return $"{versionSegments[0]}.{versionSegments[1]}.{patchVersion}";
        }
    }

    /// <summary>
    /// The third segment of PlayFab's version. That segment is their build number, and it is the
    /// only part of the string that identifies the API definitions this SDK was generated from:
    /// the leading "1.233" is nothing but their SDK's major and minor.
    /// </summary>
    public string PlayFabBuildNumber
    {
        get
        {
            var versionSegments = SdkVersion.Split('.');
            return versionSegments.Length > 2 ? versionSegments[2] : SdkVersion;
        }
    }
}