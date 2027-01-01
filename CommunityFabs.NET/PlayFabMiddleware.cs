using System.Text.Json;

namespace CommunityFabs.NET;

/// <summary>
/// The next stage of the pipeline. The terminal stage is the one that talks HTTP.
/// </summary>
public delegate Task<PlayFabResponse> PlayFabNextHandler(PlayFabRequestContext context, CancellationToken cancellationToken);

/// <summary>
/// A step that runs around every PlayFab call. Middleware exists so that concerns like
/// logging, retries and metrics can see PlayFab concepts — the error code, the session
/// ticket, the deserialized result. For intercepting raw HTTP there is already
/// <see cref="System.Net.Http.DelegatingHandler"/>, and anything done there can be done
/// by handing <see cref="PlayFabApiClient.WithHttpClient"/> an <see cref="HttpClient"/>.
/// </summary>
/// <remarks>
/// Middleware is onion-ordered and outermost-first, exactly like the middleware in the
/// CommunityFabs JavaScript SDK, so the two read the same way. The built-in credential
/// and version-header steps are installed innermost: a retry step placed outside them
/// re-applies the credential on each attempt, which is what makes a session-ticket
/// refresh mid-retry work. Because a stage can read <see cref="PlayFabRequestContext.Headers"/>
/// after awaiting <c>next</c>, an outermost logging step still sees the headers the
/// inner ones added.
/// </remarks>
public interface IPlayFabMiddleware
{
    Task<PlayFabResponse> InvokeAsync(
        PlayFabRequestContext context,
        PlayFabNextHandler next,
        CancellationToken cancellationToken);
}

/// <summary>
/// One call in flight. Middleware may add headers, replace <see cref="Request"/>, or
/// short-circuit by returning a <see cref="PlayFabResponse"/> without calling the next
/// stage.
/// </summary>
public sealed class PlayFabRequestContext
{
    internal PlayFabRequestContext(
        PlayFabApiCall call,
        PlayFabClientOptions options,
        PlayFabAuthContext authContext,
        Type resultType,
        JsonSerializerOptions serializerOptions)
    {
        Call = call;
        Options = options;
        AuthContext = authContext;
        ResultType = resultType;
        SerializerOptions = serializerOptions;
        Url = PlayFabUrl.Build(options, call.Path);
        Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary> The call being made, including the body object about to be sent. </summary>
    public PlayFabApiCall Call { get; private set; }

    /// <summary> The options the client was built with. </summary>
    public PlayFabClientOptions Options { get; }

    /// <summary> The credentials in effect for this call. </summary>
    public PlayFabAuthContext AuthContext { get; }

    /// <summary> The model type the <c>data</c> payload is deserialized into. </summary>
    public Type ResultType { get; }

    /// <summary> The serializer settings the terminal stage uses. </summary>
    public JsonSerializerOptions SerializerOptions { get; }

    /// <summary>
    /// The absolute URL for this call. Read-only so that middleware which needs to
    /// redirect has to say so on the call rather than half-mutating what was sent.
    /// </summary>
    public string Url { get; }

    /// <summary>
    /// The headers to send. This is the only place headers come from, which is what
    /// replaces the per-call dictionary the older SDK threaded through every method
    /// signature: add one here from a stage, and it applies to the calls that stage
    /// wraps. Names are matched case-insensitively.
    /// </summary>
    public IDictionary<string, string> Headers { get; }

    /// <summary> The body object to serialize. Replace it to rewrite a call in flight. </summary>
    public object? Request
    {
        get => Call.Request;
        set => Call = Call with { Request = value };
    }
}

/// <summary>
/// The outcome of the pipeline, successful by construction: the terminal stage throws
/// <see cref="PlayFabApiException"/> rather than returning a failed response, so a
/// middleware that receives one knows the call worked.
/// </summary>
public sealed record PlayFabResponse(object? Result, int HttpStatus, string? RequestId)
{
    /// <summary>
    /// The result as the typed model. Middleware that wraps a specific area can cast
    /// through this instead of matching on <see cref="Result"/>.
    /// </summary>
    public TResult As<TResult>() where TResult : notnull => (TResult)Result!;
}
