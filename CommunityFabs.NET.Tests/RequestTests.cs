using CommunityFabs.NET.Common;
using CommunityFabs.NET.Common.Models.Localization;
using CommunityFabs.NET.Tests.Mocks;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// What the client sends and what it makes of the answer. The wire format is the contract
/// with PlayFab, and two rules here are easy to break by accident: request bodies are
/// serialised exactly as the generated models declare them, and a request is never sent
/// without a body.
/// </summary>
public class RequestTests
{
    private const string NoLanguages = "{\"LanguageList\":[]}";

    [Fact]
    public async Task UsesThePostVerbAndJsonContentType()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);

        await Call(handler);

        Assert.Equal("POST", handler.LastRequest.Method);
        Assert.Equal("application/json", handler.LastRequest.Header("Content-Type"));
    }

    [Fact]
    public async Task SerialisesRequestBodiesAsTheModelsDeclareThem()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);

        await TestClientFactory.Create(handler)
            .BuildClient<PlayFabLocalizationApi>()
            .GetLanguageListAsync(new GetLanguageListRequest
            {
                CustomTags = new Dictionary<string, string> { ["build"] = "123" },
            });

        // PlayFab expects the PascalCase names the models carry, so no naming policy may
        // be applied. A camelCase body would be rejected by the service, not by us.
        Assert.Equal("{\"CustomTags\":{\"build\":\"123\"}}", handler.LastRequest.Body);
    }

    [Fact]
    public async Task AnAbsentRequestStillSendsAnEmptyBody()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);

        await Call(handler);

        Assert.Equal("{}", handler.LastRequest.Body);
    }

    [Fact]
    public async Task BuildsTheTitleUrlFromTheOptions()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);

        await Call(handler);

        // System.Uri normalises the host to lowercase, so a title id is case-insensitive
        // on the wire. PlayFab issues them lowercase anyway.
        Assert.Equal("https://test_title.playfabapi.com/Locale/GetLanguageList", handler.LastRequest.Url);
    }

    [Fact]
    public async Task AVerticalNameGoesBetweenTheTitleAndTheEnvironment()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler, Options() with { VerticalName = "vertical" });

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        Assert.Equal(
            "https://test_title.vertical.playfabapi.com/Locale/GetLanguageList",
            handler.LastRequest.Url);
    }

    [Fact]
    public async Task AnAbsoluteEnvironmentUrlIsUsedAsGiven()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler, Options() with
        {
            ProductionEnvironmentUrl = "https://playfab.example.com",
        });

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        // A private cluster already owns its hostname, so the title is not prefixed.
        Assert.Equal("https://playfab.example.com/Locale/GetLanguageList", handler.LastRequest.Url);
    }

    [Fact]
    public async Task AppendsTheConfiguredQueryParameters()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler, Options() with
        {
            RequestGetParams = new Dictionary<string, string> { ["api"] = "4" },
        });

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        Assert.Equal(
            "https://test_title.playfabapi.com/Locale/GetLanguageList?api=4",
            handler.LastRequest.Url);
    }

    [Fact]
    public async Task DeserializesTheDataPayloadIntoTheDeclaredResult()
    {
        var handler = new FakeHttpMessageHandler()
            .RespondData("""{"LanguageList":["en","de","ja"]}""", requestId: "REQ-1");

        var result = await Call(handler);

        Assert.Equal(new[] { "en", "de", "ja" }, result.LanguageList);
    }

    [Fact]
    public async Task TheEnvelopeIsMatchedRegardlessOfCasing()
    {
        var handler = new FakeHttpMessageHandler()
            .Respond("""{"code":200,"status":"OK","Data":{"LanguageList":["en"]}}""");

        var result = await Call(handler);

        Assert.Equal(new[] { "en" }, result.LanguageList);
    }

    [Fact]
    public async Task ReportsTheRequestIdOnSuccess()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages, requestId: "REQ-42");
        var recorded = new HeaderReader();

        await TestClientFactory.Create(handler, null, recorded)
            .BuildClient<PlayFabLocalizationApi>()
            .GetLanguageListAsync();

        Assert.Equal("REQ-42", recorded.Response!.RequestId);
    }

    [Fact]
    public async Task ASuccessfulResponseWithNoBodyIsNotAResult()
    {
        var handler = new FakeHttpMessageHandler().Respond(string.Empty);

        var error = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(handler));

        Assert.Equal(PlayFabErrorCode.Unknown, error.Code);
    }

    [Fact]
    public async Task MapsEveryFieldOfAPlayFabError()
    {
        var handler = new FakeHttpMessageHandler().Respond(
            """{"code":1222,"status":"Bad Request","error":"BadRequest","errorCode":1222,"errorMessage":"Statistic name is required","errorDetails":{"Name":["missing"]},"retryAfterSeconds":30}""",
            status: 400,
            requestId: "REQ-7");

        var error = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(handler));

        Assert.Equal(PlayFabErrorCode.InvalidStatisticName, error.Code);
        Assert.Equal(400, error.HttpStatus);
        Assert.Equal("Statistic name is required", error.Message.Split(" (HTTP")[0]);
        Assert.Equal("REQ-7", error.RequestId);
        Assert.Equal(30u, error.RetryAfterSeconds);
        Assert.Equal(new[] { "missing" }, error.Details!["Name"]);
    }

    [Fact]
    public async Task AHighPlayFabErrorCodeDoesNotLookLikeAServerFailure()
    {
        // PlayFab repeats its own code in the body as "code", with no "errorCode" beside
        // it. Reading that as the HTTP status would make every code above 500 retryable,
        // which is how a rejected call ends up retried forever.
        var handler = new FakeHttpMessageHandler()
            .Respond("""{"code":1222,"errorMessage":"nope"}""", status: 400);

        var error = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(handler));

        Assert.Equal(PlayFabErrorCode.InvalidStatisticName, error.Code);
        Assert.Equal(400, error.HttpStatus);
        Assert.False(error.IsRetryable);
    }

    [Fact]
    public async Task PrefersTheErrorMessageAndFallsBackToTheErrorName()
    {
        var named = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(
            new FakeHttpMessageHandler()
                .Respond("""{"code":1,"error":"EntityTokenInvalid"}""", status: 401)));
        Assert.StartsWith("EntityTokenInvalid", named.Message);

        var bare = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(
            new FakeHttpMessageHandler().Respond(string.Empty, status: 401, reasonPhrase: "nope")));
        Assert.StartsWith("nope", bare.Message);
    }

    [Fact]
    public async Task ANonJsonErrorBodyIsReportedAsAParseFailureWithTheBodyAttached()
    {
        var handler = new FakeHttpMessageHandler()
            .Respond("<html>the proxy said no</html>", status: 502, reasonPhrase: "Bad Gateway");

        var error = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(handler));

        Assert.Equal(PlayFabErrorCode.JsonParseError, error.Code);
        Assert.Equal(502, error.HttpStatus);
        Assert.Contains("<html>", error.Message);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    public async Task ATimeoutIsReportedAsATransportFailure()
    {
        var handler = new FakeHttpMessageHandler()
            .RespondDataAfter(TimeSpan.FromSeconds(30), NoLanguages);
        var client = TestClientFactory.Create(handler, Options() with
        {
            Timeout = TimeSpan.FromMilliseconds(50),
        });

        var error = await Assert.ThrowsAsync<PlayFabTransportException>(
            () => client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync());

        Assert.True(error.IsRetryable);
        Assert.IsAssignableFrom<OperationCanceledException>(error.InnerException);
    }

    [Fact]
    public async Task AnUnreachableServiceIsReportedAsATransportFailure()
    {
        var handler = new FakeHttpMessageHandler().FailWith(new HttpRequestException("no route to host"));

        var error = await Assert.ThrowsAsync<PlayFabTransportException>(() => Call(handler));

        Assert.Equal(PlayFabErrorCode.ConnectionError, error.Code);
        Assert.Equal("no route to host", error.Message.Split(" (HTTP")[0]);
        Assert.True(error.IsRetryable);
    }

    [Fact]
    public async Task CancellationFromTheCallerIsNotRewrittenAsATransportFailure()
    {
        var handler = new FakeHttpMessageHandler()
            .RespondDataAfter(TimeSpan.FromSeconds(30), NoLanguages);
        using var cancelling = new CancellationTokenSource();
        var call = TestClientFactory.Create(handler)
            .BuildClient<PlayFabLocalizationApi>()
            .GetLanguageListAsync(cancellationToken: cancelling.Token);

        await Task.Delay(50);
        cancelling.Cancel();

        // Relabelling a cancel as a connection failure is how a library teaches its users
        // to stop trusting it, so the caller's own exception has to survive.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
    }

    [Fact]
    public async Task TheErrorBridgesBackToTheTypeInstanceReturns()
    {
        var handler = new FakeHttpMessageHandler()
            .Respond("""{"errorCode":1222,"errorMessage":"nope"}""", status: 400, requestId: "REQ-7");

        var error = await Assert.ThrowsAsync<PlayFabApiException>(() => Call(handler));

        var legacy = error.ToPlayFabError();

        Assert.Equal(PlayFabErrorCode.InvalidStatisticName, legacy.Error);
        Assert.Equal(400, legacy.HttpCode);
        Assert.Equal("REQ-7", legacy.RequestId);
        Assert.Contains("nope", legacy.ErrorMessage);
    }

    [Fact]
    public async Task ReadsModelPropertiesRegardlessOfTheirCasing()
    {
        // PlayFab sends the casing the models declare, so this only forgives a response that
        // does not. It matters here because the metadata now comes from the generated
        // context, whose options are its own and not the ones the caller passed in.
        var handler = new FakeHttpMessageHandler().RespondData(@"{""lAnGuAgElIsT"":[""en-GB""]}");

        var result = await Call(handler);

        Assert.Equal(new[] { "en-GB" }, result.LanguageList);
    }

    [Fact]
    public async Task AnAreaCanBeWiredUpByIDirectConstruction()
    {
        var handler = new FakeHttpMessageHandler().RespondData(NoLanguages);
        var client = TestClientFactory.Create(handler);

        var result = await new PlayFabLocalizationApi { Client = client }.GetLanguageListAsync();

        Assert.Empty(result.LanguageList!);
    }

    [Fact]
    public async Task AnAreaWithNoClientSaysSoRatherThanNullReferencing()
    {
        // The parameterless constructor exists so areas can satisfy a new() constraint,
        // so an area that was allocated but never wired is reachable by hand.
        var area = new PlayFabLocalizationApi();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => area.GetLanguageListAsync());

        Assert.Contains(nameof(PlayFabLocalizationApi), error.Message);
    }

    private static Task<GetLanguageListResponse> Call(FakeHttpMessageHandler handler)
        => TestClientFactory.Create(handler)
            .BuildClient<PlayFabLocalizationApi>()
            .GetLanguageListAsync();

    private static PlayFabClientOptions Options() => TestClientFactory.Options();

    private sealed class HeaderReader : IPlayFabMiddleware
    {
        internal PlayFabResponse? Response { get; private set; }

        public async Task<PlayFabResponse> InvokeAsync(
            PlayFabRequestContext context,
            PlayFabNextHandler next,
            CancellationToken cancellationToken)
        {
            Response = await next(context, cancellationToken);

            return Response;
        }
    }
}
