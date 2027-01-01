using System.Text.Json;

namespace CommunityFabs.NET;

/// <summary>
/// Assembles the stages around a call. The order, innermost first, is transport,
/// credentials, version header, then the caller's stages outside those.
/// </summary>
internal static class PlayFabPipeline
{
    internal static PlayFabNextHandler Build(
        IReadOnlyList<IPlayFabMiddleware> middleware,
        HttpClient httpClient)
    {
        PlayFabNextHandler handler = (context, cancellationToken) =>
            PlayFabTransport.SendAsync(context, httpClient, cancellationToken);

        handler = Wrap(new PlayFabAuthHeaderMiddleware(), handler);
        handler = Wrap(new PlayFabVersionHeaderMiddleware(), handler);

        for (var index = middleware.Count - 1; index >= 0; index--)
        {
            handler = Wrap(middleware[index], handler);
        }

        return handler;
    }

    private static PlayFabNextHandler Wrap(IPlayFabMiddleware middleware, PlayFabNextHandler next) =>
        (context, cancellationToken) => middleware.InvokeAsync(context, next, cancellationToken);
}
