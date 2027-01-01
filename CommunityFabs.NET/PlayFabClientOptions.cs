using System.Text.Json;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// Everything a <see cref="PlayFabApiClient"/> needs to know, supplied once and never
/// mutated afterwards. The older SDK reads its settings from the process-wide
/// <c>PlayFabSettings.staticSettings</c>, so two titles in one process cannot have
/// different settings and any code anywhere can change them mid-flight.
/// </summary>
public sealed record PlayFabClientOptions
{
    /// <summary>
    /// Found in the Game Manager for your title on the PlayFab website.
    /// </summary>
    public required string TitleId { get; init; }

    /// <summary>
    /// Required only by calls that authenticate a developer rather than a player.
    /// Nullable by design: a client that only ever uses player credentials should not
    /// have to hold a secret it never sends.
    /// </summary>
    public string? DeveloperSecretKey { get; init; }

    /// <summary> Only for customers running a private cluster. Generally leave this alone. </summary>
    public string ProductionEnvironmentUrl { get; init; } = Constants.DefaultProductionEnvironmentUrl;

    /// <summary> A customer vertical name, for private clusters. Generally leave this alone. </summary>
    public string? VerticalName { get; init; }

    /// <summary> Query parameters appended to every request URL. </summary>
    public IReadOnlyDictionary<string, string>? RequestGetParams { get; init; }

    /// <summary>
    /// The credentials to start with. When null the client creates an empty context,
    /// which a login call then fills in. Pass an existing context to share credentials
    /// across clients.
    /// </summary>
    public PlayFabAuthContext? AuthContext { get; init; }

    /// <summary>
    /// The serializer settings for request bodies and response payloads. PlayFab's wire
    /// format uses the same casing as the generated model properties, so the only
    /// deviation from the defaults is case-insensitive reads.
    /// </summary>
    /// <remarks>
    /// These settings are copied rather than adopted, so the instance stays the caller's to
    /// reuse. The area's generated metadata is consulted ahead of any resolvers configured
    /// here, and reflection is appended after them, so what is set here still binds; only
    /// the order of the resolvers is decided by the client.
    /// </remarks>
    public JsonSerializerOptions? SerializerOptions { get; init; }

    /// <summary>
    /// How long a single call may take. Applied per call rather than on the
    /// <see cref="System.Net.Http.HttpClient"/>, so a caller-supplied client keeps
    /// whatever configuration it was built with and one client can still serve calls
    /// with different budgets.
    /// </summary>
    public TimeSpan? Timeout { get; init; }
}
