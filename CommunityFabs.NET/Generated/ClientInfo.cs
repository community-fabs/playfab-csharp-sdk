namespace CommunityFabs.NET;

/// <summary>
/// This client's own version, and the string it reports to PlayFab on every call.
/// </summary>
/// <remarks>
/// The version travels in the <c>X-PlayFabSDK</c> header rather than in a header of our own,
/// because that is the only header PlayFab's CORS allow-list permits: it answers a preflight
/// with a fixed list, so an unrecognised header blocks the call in a browser or in Unity WebGL
/// even though the preflight itself reports status 200.
///
/// The <c>CommunityFabs.NET</c> prefix says what this library is instead of claiming to be
/// PlayFab's own C# SDK at a version they never released, and the number after
/// <c>playfab-</c> is the third segment of PlayFab's version: their build number, which is the
/// part that identifies the API definitions this client was generated from.
/// </remarks>
public static class ClientInfo
{
    /// <summary>
    /// This client's version, which follows its own releases rather than PlayFab's.
    /// </summary>
    public const string Version = "2.0.0";

    /// <summary>
    /// The value every call sends in <c>X-PlayFabSDK</c>.
    /// </summary>
    public const string SdkVersionString = "CommunityFabs.NET-2.0.0+playfab-261204";
}
