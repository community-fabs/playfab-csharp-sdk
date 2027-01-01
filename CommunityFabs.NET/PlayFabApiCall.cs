namespace CommunityFabs.NET;

/// <summary>
/// Which credential a single API call requires. PlayFab does not decide this per
/// client, so it travels with the call rather than with the options.
/// </summary>
public enum PlayFabAuthType
{
    /// <summary> No credential is sent. </summary>
    None,

    /// <summary> Sends <c>X-EntityToken</c>. </summary>
    EntityToken,

    /// <summary> Sends <c>X-Authorization</c> with the client session ticket. </summary>
    ClientSessionTicket,

    /// <summary> Sends <c>X-SecretKey</c>. </summary>
    DeveloperSecretKey,

    /// <summary>
    /// Sends whichever credential is available, preferring the entity token, then the
    /// developer secret key, then the session ticket. Only used by
    /// <c>/Authentication/GetEntityToken</c>, which is how a caller gets the first one.
    /// Sends nothing if none are present, which is also how that call bootstraps.
    /// </summary>
    Any,
}

/// <summary>
/// One API call, described without reference to which area it belongs to. Generated
/// area clients construct these; middleware can read them to decide what to do.
/// Headers are not part of the call: they belong to
/// <see cref="PlayFabRequestContext.Headers"/>, which the pipeline assembles.
/// </summary>
/// <param name="Path">The PlayFab path beginning with <c>/</c>, or an absolute URL.</param>
/// <param name="Auth">The credential the call requires.</param>
/// <param name="Request">The request body object, serialized as-is. Null sends <c>{}</c>.</param>
public sealed record PlayFabApiCall(string Path, PlayFabAuthType Auth, object? Request);
