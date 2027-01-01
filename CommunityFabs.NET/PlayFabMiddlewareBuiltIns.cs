using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// Stamps this client's version on every call. It goes in PlayFab's own header because that is
/// the only header their CORS allow-list permits, and it says CommunityFabs.NET rather than
/// CSharpSDK so their logs can tell this library apart from the official one.
/// </summary>
internal sealed class PlayFabVersionHeaderMiddleware : IPlayFabMiddleware
{
    public Task<PlayFabResponse> InvokeAsync(
        PlayFabRequestContext context,
        PlayFabNextHandler next,
        CancellationToken cancellationToken)
    {
        context.Headers["X-PlayFabSDK"] = ClientInfo.SdkVersionString;

        return next(context, cancellationToken);
    }
}

/// <summary>
/// Attaches the credential the call requires, or refuses to send it. Doing this inside
/// the pipeline rather than in each generated method is what lets a retry step outside
/// this one pick up a session ticket that a concurrent login refreshed.
/// </summary>
/// <remarks>
/// The credential tests are written as <c>is not { Length: &gt; 0 }</c> rather than
/// <see cref="string.IsNullOrEmpty"/>. On netstandard2.0 that helper carries no
/// <c>NotNullWhen</c>, so it would leave the compiler unable to see past the check and
/// the legacy leg would warn on code the modern leg accepts.
/// </remarks>
internal sealed class PlayFabAuthHeaderMiddleware : IPlayFabMiddleware
{
    public Task<PlayFabResponse> InvokeAsync(
        PlayFabRequestContext context,
        PlayFabNextHandler next,
        CancellationToken cancellationToken)
    {
        var path = context.Call.Path;
        var credentials = context.AuthContext.Read();

        switch (context.Call.Auth)
        {
            case PlayFabAuthType.EntityToken:
                if (credentials.EntityToken is not { Length: > 0 } entityToken)
                {
                    throw new PlayFabAuthenticationException(
                        PlayFabErrorCode.EntityTokenMissing,
                        "This call needs an entity token. Log in or call GetEntityToken first.",
                        path);
                }

                context.Headers["X-EntityToken"] = entityToken;
                break;

            case PlayFabAuthType.ClientSessionTicket:
                if (credentials.ClientSessionTicket is not { Length: > 0 } sessionTicket)
                {
                    throw new PlayFabAuthenticationException(
                        PlayFabErrorCode.NotAuthenticated,
                        "This call needs a client session ticket. Log in first.",
                        path);
                }

                context.Headers["X-Authorization"] = sessionTicket;
                break;

            case PlayFabAuthType.DeveloperSecretKey:
                if (context.Options.DeveloperSecretKey is not { Length: > 0 } secretKey)
                {
                    throw new PlayFabAuthenticationException(
                        PlayFabErrorCode.NotAuthorized,
                        "This call needs DeveloperSecretKey set in the client options.",
                        path);
                }

                context.Headers["X-SecretKey"] = secretKey;
                break;

            // GetEntityToken accepts any credential, and none. The precedence matches the
            // older SDK, where three assignments overwrote each other in this order.
            case PlayFabAuthType.Any:
                if (credentials.EntityToken is { Length: > 0 } anyEntityToken)
                {
                    context.Headers["X-EntityToken"] = anyEntityToken;
                }
                else if (context.Options.DeveloperSecretKey is { Length: > 0 } anySecretKey)
                {
                    context.Headers["X-SecretKey"] = anySecretKey;
                }
                else if (credentials.ClientSessionTicket is { Length: > 0 } anySessionTicket)
                {
                    context.Headers["X-Authorization"] = anySessionTicket;
                }

                break;
        }

        return next(context, cancellationToken);
    }
}
