using CommunityFabs.NET.Common;
using CommunityFabs.NET.Common.Models;
using CommunityFabs.NET.Common.Models.Admin;
using CommunityFabs.NET.Common.Models.Authentication;
using CommunityFabs.NET.Common.Models.Client;
using CommunityFabs.NET.Common.Models.Localization;
using CommunityFabs.NET.Tests.Mocks;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// Which credential goes on which call, answered by what arrives on the wire rather than
/// by what the client claims about itself.
/// </summary>
public class CoreTests
{
    [Fact]
    public async Task EntityTokenCallSendsXEntityToken()
    {
        var handler = new FakeHttpMessageHandler().RespondData("""{"LanguageList":["en"]}""");

        var result = await TestClientFactory.Create(handler)
            .BuildClient<PlayFabLocalizationApi>()
            .GetLanguageListAsync(new GetLanguageListRequest());

        Assert.Equal("TEST_ENTITY_TOKEN", handler.LastRequest.Header("X-EntityToken"));
        Assert.Equal(new[] { "en" }, result.LanguageList);
    }

    [Fact]
    public async Task SecretKeyCallSendsXSecretKey()
    {
        var handler = new FakeHttpMessageHandler().RespondData("{}");

        await TestClientFactory.Create(handler)
            .BuildClient<PlayFabAdminApi>()
            .AddPlayerTagAsync(new AddPlayerTagRequest { PlayFabId = "PLAYER", TagName = "tag" });

        Assert.Equal("TEST_SECRET", handler.LastRequest.Header("X-SecretKey"));
    }

    [Fact]
    public async Task SessionTicketCallSendsXAuthorization()
    {
        var handler = new FakeHttpMessageHandler().RespondData("{}");
        var client = TestClientFactory.Create(handler, Options() with
        {
            AuthContext = new PlayFabAuthContext(clientSessionTicket: "TEST_SESSION_TICKET"),
        });

        await client.BuildClient<PlayFabClientApi>().GetAccountInfoAsync();

        Assert.Equal("TEST_SESSION_TICKET", handler.LastRequest.Header("X-Authorization"));
    }

    [Fact]
    public async Task EveryCallCarriesTheClientVersion()
    {
        var handler = new FakeHttpMessageHandler().RespondData("""{"LanguageList":[]}""");

        await TestClientFactory.Create(handler)
            .BuildClient<PlayFabLocalizationApi>()
            .GetLanguageListAsync();

        var header = handler.LastRequest.Header("X-PlayFabSDK");
        Assert.Equal(ClientInfo.SdkVersionString, header);

        // The client must not claim to be PlayFab's own C# SDK: that is what the older package
        // sends, and it is the reason their logs could not tell the two apart.
        Assert.StartsWith("CommunityFabs.NET-", header);
        Assert.DoesNotContain("CSharpSDK", header);
    }

    [Fact]
    public async Task ACallNeedingAnEntityTokenFailsBeforeAnythingIsSent()
    {
        var handler = new FakeHttpMessageHandler();

        var error = await Assert.ThrowsAsync<PlayFabAuthenticationException>(
            () => TestClientFactory.Create(handler, TestClientFactory.NoCredentials())
                .BuildClient<PlayFabLocalizationApi>()
                .GetLanguageListAsync());

        Assert.Equal(PlayFabErrorCode.EntityTokenMissing, error.Code);
        Assert.Equal("/Locale/GetLanguageList", error.ApiPath);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ACallNeedingASessionTicketFailsBeforeAnythingIsSent()
    {
        var handler = new FakeHttpMessageHandler();

        var error = await Assert.ThrowsAsync<PlayFabAuthenticationException>(
            () => TestClientFactory.Create(handler, TestClientFactory.NoCredentials())
                .BuildClient<PlayFabClientApi>()
                .GetAccountInfoAsync());

        Assert.Equal(PlayFabErrorCode.NotAuthenticated, error.Code);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ACallNeedingASecretKeyFailsBeforeAnythingIsSent()
    {
        var handler = new FakeHttpMessageHandler();
        var client = TestClientFactory.Create(handler, Options() with
        {
            DeveloperSecretKey = null,
            AuthContext = new PlayFabAuthContext(),
        });

        var error = await Assert.ThrowsAsync<PlayFabAuthenticationException>(
            () => client.BuildClient<PlayFabAdminApi>()
                .AddPlayerTagAsync(new AddPlayerTagRequest { PlayFabId = "PLAYER", TagName = "tag" }));

        Assert.Equal(PlayFabErrorCode.NotAuthorized, error.Code);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task GetEntityTokenPrefersTheEntityTokenItAlreadyHas()
    {
        var handler = new FakeHttpMessageHandler().RespondData("{}");
        var client = TestClientFactory.Create(handler, Options() with
        {
            AuthContext = new PlayFabAuthContext(
                clientSessionTicket: "TEST_SESSION_TICKET",
                entityToken: "TEST_ENTITY_TOKEN"),
        });

        await client.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();

        // The precedence the older SDK reached by overwriting one variable three times,
        // in this order.
        Assert.Equal("TEST_ENTITY_TOKEN", handler.LastRequest.Header("X-EntityToken"));
        Assert.Null(handler.LastRequest.Header("X-SecretKey"));
        Assert.Null(handler.LastRequest.Header("X-Authorization"));
    }

    [Fact]
    public async Task GetEntityTokenFallsBackToTheSecretKeyThenTheTicket()
    {
        var secretKeyHandler = new FakeHttpMessageHandler().RespondData("{}");
        await TestClientFactory.Create(secretKeyHandler, TestClientFactory.NoCredentials())
            .BuildClient<PlayFabAuthenticationApi>()
            .GetEntityTokenAsync();
        Assert.Equal("TEST_SECRET", secretKeyHandler.LastRequest.Header("X-SecretKey"));

        var ticketHandler = new FakeHttpMessageHandler().RespondData("{}");
        var ticketOnly = TestClientFactory.Create(ticketHandler, Options() with
        {
            DeveloperSecretKey = null,
            AuthContext = new PlayFabAuthContext(clientSessionTicket: "TEST_SESSION_TICKET"),
        });
        await ticketOnly.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();
        Assert.Equal("TEST_SESSION_TICKET", ticketHandler.LastRequest.Header("X-Authorization"));
    }

    [Fact]
    public async Task GetEntityTokenSendsNoCredentialWhenThereIsNone()
    {
        var handler = new FakeHttpMessageHandler().RespondData("{}");
        var client = TestClientFactory.Create(handler, Options() with
        {
            DeveloperSecretKey = null,
            AuthContext = new PlayFabAuthContext(),
        });

        // This is how a caller bootstraps, so arriving with nothing has to be allowed.
        await client.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();

        Assert.Null(handler.LastRequest.Header("X-EntityToken"));
        Assert.Null(handler.LastRequest.Header("X-SecretKey"));
        Assert.Null(handler.LastRequest.Header("X-Authorization"));
    }

    [Fact]
    public async Task APerCallCredentialOverridesTheClientOne()
    {
        var handler = new FakeHttpMessageHandler().RespondData("{}");
        var client = TestClientFactory.Create(handler, TestClientFactory.NoCredentials());

        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync(new GetLanguageListRequest
        {
            AuthenticationContext = new PlayFabAuthenticationContext
            {
                EntityToken = "REQUEST_ENTITY_TOKEN",
            },
        });

        Assert.Equal("REQUEST_ENTITY_TOKEN", handler.LastRequest.Header("X-EntityToken"));
    }

    private static PlayFabClientOptions Options() => TestClientFactory.Options();
}
