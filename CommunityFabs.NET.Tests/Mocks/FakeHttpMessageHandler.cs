using System.Net;
using System.Text;

namespace CommunityFabs.NET.Tests.Mocks;

/// <summary>
/// Stands in for PlayFab at the HTTP boundary, the way <c>tests/mocks/core.ts</c> does
/// in the JavaScript SDK. Everything the client does that is worth asserting — the URL,
/// the headers, the body — is observable on the request it emits, and everything it does
/// with a response is driven by what this hands back.
/// </summary>
internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<CannedResponse> _queued = new Queue<CannedResponse>();

    /// <summary> Every request the client sent, in order. </summary>
    internal List<CapturedRequest> Requests { get; } = new List<CapturedRequest>();

    internal CapturedRequest LastRequest => Requests.Count switch
    {
        0 => throw new InvalidOperationException("No request was sent."),
        var count => Requests[count - 1],
    };

    /// <summary> Queues a raw response body. </summary>
    internal FakeHttpMessageHandler Respond(
        string body,
        int status = 200,
        string? requestId = null,
        string? reasonPhrase = null)
    {
        _queued.Enqueue(new CannedResponse(body, status, requestId, reasonPhrase, null, null));

        return this;
    }

    /// <summary>
    /// Queues a response wrapped the way PlayFab wraps them, so tests can describe the
    /// payload they care about rather than the envelope around it.
    /// </summary>
    internal FakeHttpMessageHandler RespondData(
        string dataJson,
        int status = 200,
        string? requestId = null,
        string? reasonPhrase = null)
        => Respond(
            $$"""{"code":{{status}},"status":"OK","data":{{dataJson}}}""",
            status,
            requestId,
            reasonPhrase);

    /// <summary> Queues a failure from the transport, such as an unreachable host. </summary>
    internal FakeHttpMessageHandler FailWith(Exception failure)
    {
        _queued.Enqueue(new CannedResponse(null, 200, null, null, failure, null));

        return this;
    }

    /// <summary> Queues a response that only arrives after a delay, to drive timeouts. </summary>
    internal FakeHttpMessageHandler RespondDataAfter(TimeSpan delay, string dataJson, int status = 200)
    {
        _queued.Enqueue(new CannedResponse(
            $$"""{"code":{{status}},"status":"OK","data":{{dataJson}}}""",
            status,
            null,
            null,
            null,
            delay));

        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Requests.Add(await Capture(request, cancellationToken).ConfigureAwait(false));

        if (_queued.Count == 0)
        {
            throw new InvalidOperationException("FakeHttpMessageHandler has no response queued for this request.");
        }

        var canned = _queued.Dequeue();

        if (canned.Failure is not null)
        {
            throw canned.Failure;
        }

        if (canned.Delay is { } delay)
        {
            await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
        }

        var response = new HttpResponseMessage((HttpStatusCode)canned.Status);

        if (canned.ReasonPhrase is not null)
        {
            response.ReasonPhrase = canned.ReasonPhrase;
        }

        response.Content = new StringContent(canned.Body ?? string.Empty, Encoding.UTF8, "application/json");

        if (canned.RequestId is not null)
        {
            response.Headers.TryAddWithoutValidation("X-RequestId", canned.RequestId);
        }

        return response;
    }

    private static async Task<CapturedRequest> Capture(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // Request and content headers are merged because the assertion a test wants to
        // make does not care which collection the client used, and neither should it.
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var header in request.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        string? body = null;

        if (request.Content is not null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key] = string.Join(",", header.Value);
            }

            body = await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        }

        return new CapturedRequest(
            request.Method.Method,
            request.RequestUri?.ToString() ?? string.Empty,
            headers,
            body);
    }

    private sealed record CannedResponse(
        string? Body,
        int Status,
        string? RequestId,
        string? ReasonPhrase,
        Exception? Failure,
        TimeSpan? Delay);
}

/// <summary>
/// What the client actually put on the wire.
/// </summary>
internal sealed record CapturedRequest(
    string Method,
    string Url,
    IReadOnlyDictionary<string, string> Headers,
    string? Body)
{
    internal string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;
}
