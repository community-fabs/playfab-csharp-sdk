using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// The exception thrown when a PlayFab call did not produce a result. It carries the
/// same data the older SDK surfaced as a <c>PlayFabError</c>, so a call site that used
/// to inspect <c>result.Error</c> can catch this instead.
/// </summary>
public class PlayFabApiException : Exception
{
    /// <summary> The PlayFab error code, or <see cref="PlayFabErrorCode.Unknown"/> when the response carried none. </summary>
    public PlayFabErrorCode Code { get; }

    /// <summary> The HTTP status code, or 0 when the request never reached the service. </summary>
    public int HttpStatus { get; }

    /// <summary> The HTTP reason phrase, when one was returned. </summary>
    public string? HttpStatusText { get; }

    /// <summary> The service's X-RequestId, which PlayFab support asks for. </summary>
    public string? RequestId { get; }

    /// <summary> Per-field details from the response, when PlayFab sent any. </summary>
    public IReadOnlyDictionary<string, string[]>? Details { get; }

    /// <summary>
    /// How long to wait before retrying, when PlayFab asked for a delay. A retry
    /// middleware should treat this as the minimum backoff.
    /// </summary>
    public uint? RetryAfterSeconds { get; }

    /// <summary> The path of the API call that failed, such as <c>/Locale/GetLanguageList</c>. </summary>
    public string? ApiPath { get; }

    /// <summary>
    /// Whether the failure came from something about the transport or the service's
    /// load rather than about the call. Retrying an <c>InvalidParams</c> forever is a
    /// bug, so the judgement belongs on the error and not in every consumer.
    /// </summary>
    public bool IsRetryable => HttpStatus == 0
        || HttpStatus == 408
        || HttpStatus == 429
        || HttpStatus >= 500
        || Code is PlayFabErrorCode.InternalServerError
            or PlayFabErrorCode.ServiceUnavailable
            or PlayFabErrorCode.DownstreamServiceUnavailable
            or PlayFabErrorCode.PartyRequestsThrottledFromRateLimiter
            or PlayFabErrorCode.RequestMultiplayerServersThrottledFromRateLimiter;

    public PlayFabApiException(
        PlayFabErrorCode code,
        string message,
        int httpStatus = 0,
        string? httpStatusText = null,
        string? requestId = null,
        IReadOnlyDictionary<string, string[]>? details = null,
        uint? retryAfterSeconds = null,
        string? apiPath = null,
        Exception? innerException = null)
        : base(BuildMessage(code, message, httpStatus, requestId), innerException)
    {
        Code = code;
        HttpStatus = httpStatus;
        HttpStatusText = httpStatusText;
        RequestId = requestId;
        Details = details;
        RetryAfterSeconds = retryAfterSeconds;
        ApiPath = apiPath;
    }

    /// <summary>
    /// Bridges back to the error type the <c>CommunityFabs.NET.Instance</c> package
    /// returns, so shared logging and error-mapping code keeps working while a title
    /// migrates from one package to the other.
    /// </summary>
    public PlayFabError ToPlayFabError()
    {
        // Copied by hand rather than with the IReadOnlyDictionary constructor, which
        // netstandard2.0 does not have.
        var errorDetails = new Dictionary<string, string[]>();

        if (Details != null)
        {
            foreach (var detail in Details)
            {
                errorDetails[detail.Key] = detail.Value;
            }
        }

        return new PlayFabError
        {
            HttpCode = HttpStatus,
            HttpStatus = HttpStatusText ?? Code.ToString(),
            Error = Code,
            ErrorMessage = Message,
            ErrorDetails = errorDetails,
            RequestId = RequestId ?? string.Empty,
            RetryAfterSeconds = RetryAfterSeconds,
        };
    }

    private static string BuildMessage(PlayFabErrorCode code, string message, int httpStatus, string? requestId)
    {
        var text = string.IsNullOrEmpty(message) ? code.ToString() : message;

        if (httpStatus != 0)
        {
            text = $"{text} (HTTP {httpStatus})";
        }

        return requestId is null ? text : $"{text} [RequestId: {requestId}]";
    }
}

/// <summary>
/// Thrown before a request goes out, because the call needs a credential the client
/// does not have. It is a distinct type because "ask the user to log in" and "the
/// service rejected this call" lead to very different user interfaces.
/// </summary>
public sealed class PlayFabAuthenticationException(PlayFabErrorCode code, string message, string? apiPath = null)
    : PlayFabApiException(code, message, apiPath: apiPath)
{
}

/// <summary>
/// Thrown when the request could not be sent or answered at all, so the failure says
/// nothing about the call itself and everything about the network.
/// </summary>
public sealed class PlayFabTransportException(string message, Exception? innerException = null, string? apiPath = null)
    : PlayFabApiException(PlayFabErrorCode.ConnectionError, message, apiPath: apiPath, innerException: innerException)
{
}
