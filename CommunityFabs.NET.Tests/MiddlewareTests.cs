using System.Text;
using CommunityFabs.NET.Common.Models.Localization;
using CommunityFabs.NET.Tests.Mocks;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// Where middleware sits in the pipeline, and what it can see and change. The ordering
/// matters most: it decides whether a retry stage re-reads credentials or keeps stale ones.
/// </summary>
public class MiddlewareTests
{
    private const string NoLanguages = "{\"LanguageList\":[]}";

    [Fact]
    public async Task RunsOutermostFirstAndOutermostLast()
    {
        var log = new StringBuilder();
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(
            handler,
            null,
            new Stage("first", log),
            new Stage("second", log));

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        // Registered order is onion order: the first stage added is the outermost, which
        // is how the JavaScript SDK reads too.
        Assert.Equal("[first enter][second enter][second exit][first exit]", log.ToString());
    }

    [Fact]
    public async Task CanShortCircuitWithoutSendingAnything()
    {
        var handler = new FakeHttpMessageHandler();
        var cached = new GetLanguageListResponse { LanguageList = new List<string> { "cached" } };
        var client = TestClientFactory.Create(handler, null, new ShortCircuit(cached));

        var result = await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        Assert.Equal(new[] { "cached" }, result.LanguageList);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task SeesTheHeadersTheBuiltInStagesAdded()
    {
        var log = new StringBuilder();
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler, null, new HeaderReader(log));

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        // An outermost logging stage still reports the final header set, because the
        // context is readable after awaiting the next stage rather than only before.
        Assert.Contains("X-EntityToken", log.ToString());
        Assert.Contains("X-PlayFabSDK", log.ToString());
    }

    [Fact]
    public async Task CanReplaceTheRequestBody()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler, null, new RequestSwapper());

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync(new GetLanguageListRequest());

        Assert.Equal("{\"CustomTags\":{\"swapped\":\"yes\"}}", handler.LastRequest.Body);
    }

    [Fact]
    public async Task ConfigurationAfterTheFirstCallIsRefusedRatherThanIgnored()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler);

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        var error = Assert.Throws<InvalidOperationException>(() =>
        {
            client.WithMiddleware(new ShortCircuit(new GetLanguageListResponse()));
        });

        Assert.Contains("would have no effect", error.Message);
    }

    [Fact]
    public async Task AFailureBeforeTheSendIsStillVisibleToMiddleware()
    {
        var log = new StringBuilder();
        var handler = new FakeHttpMessageHandler();
        var client = TestClientFactory.Create(
            handler,
            TestClientFactory.NoCredentials(),
            new ErrorRecorder(log));

        await Assert.ThrowsAsync<PlayFabAuthenticationException>(
            () => client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync());

        // The credential stages sit inside the caller's, so a logging or retrying stage
        // sees this failure the same way it sees one from the service.
        Assert.Equal("[EntityTokenMissing]", log.ToString());
    }

    private sealed class ErrorRecorder(StringBuilder log) : IPlayFabMiddleware
    {
        public async Task<PlayFabResponse> InvokeAsync(
            PlayFabRequestContext context,
            PlayFabNextHandler next,
            CancellationToken cancellationToken)
        {
            try
            {
                return await next(context, cancellationToken);
            }
            catch (PlayFabApiException e)
            {
                log.Append('[').Append(e.Code).Append(']');

                throw;
            }
        }
    }

    private sealed class RequestSwapper : IPlayFabMiddleware
    {
        public Task<PlayFabResponse> InvokeAsync(
            PlayFabRequestContext context,
            PlayFabNextHandler next,
            CancellationToken cancellationToken)
        {
            context.Request = new GetLanguageListRequest
            {
                CustomTags = new Dictionary<string, string> { ["swapped"] = "yes" },
            };

            return next(context, cancellationToken);
        }
    }

    private sealed class HeaderReader(StringBuilder log) : IPlayFabMiddleware
    {
        public async Task<PlayFabResponse> InvokeAsync(
            PlayFabRequestContext context,
            PlayFabNextHandler next,
            CancellationToken cancellationToken)
        {
            var response = await next(context, cancellationToken);

            foreach (var header in context.Headers)
            {
                log.Append(header.Key).Append(';');
            }

            return response;
        }
    }

    private sealed class ShortCircuit(GetLanguageListResponse result) : IPlayFabMiddleware
    {
        public Task<PlayFabResponse> InvokeAsync(
            PlayFabRequestContext context,
            PlayFabNextHandler next,
            CancellationToken cancellationToken)
            => Task.FromResult(new PlayFabResponse(result, 200, null));
    }

    private sealed class Stage(string name, StringBuilder log) : IPlayFabMiddleware
    {
        public async Task<PlayFabResponse> InvokeAsync(
            PlayFabRequestContext context,
            PlayFabNextHandler next,
            CancellationToken cancellationToken)
        {
            log.Append('[').Append(name).Append(" enter]");

            var response = await next(context, cancellationToken);

            log.Append('[').Append(name).Append(" exit]");

            return response;
        }
    }
}
