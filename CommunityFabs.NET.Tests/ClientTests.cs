using CommunityFabs.NET.Common;
using CommunityFabs.NET.Common.Models.Client;
using CommunityFabs.NET.Common.Models.Localization;
using CommunityFabs.NET.Tests.Mocks;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// The login flow, where credentials become useful. The same ground <c>client.test.ts</c>
/// covers in the JavaScript SDK: log in, then assert the identity was stored.
/// </summary>
public class ClientTests
{
    private const string LoginPayload =
        """
        {"SessionTicket":"mock_session_ticket","PlayFabId":"mock_playfab_id",
         "EntityToken":{"EntityToken":"mock_entity_token",
                        "Entity":{"Id":"mock_playfab_id","Type":"title_player_account"}}}
        """;

    [Fact]
    public async Task LoginStoresTheCredentialsItIsHanded()
    {
        var handler = new FakeHttpMessageHandler().RespondData(LoginPayload);
        var client = TestClientFactory.Create(handler, TestClientFactory.NoCredentials());

        var result = await client
            .BuildClient<PlayFabClientApi>()
            .LoginWithCustomIDAsync(LoginRequest());

        Assert.Equal("mock_playfab_id", result.PlayFabId);
        Assert.Equal("mock_session_ticket", client.AuthContext.ClientSessionTicket);
        Assert.Equal("mock_entity_token", client.AuthContext.EntityToken);
        Assert.Equal("mock_playfab_id", client.AuthContext.EntityId);
        Assert.Equal("title_player_account", client.AuthContext.EntityType);
        Assert.True(client.AuthContext.IsClientLoggedIn());
        Assert.True(client.AuthContext.IsEntityLoggedIn());
    }

    [Fact]
    public async Task LoginCarriesTheNewIdentityIntoEveryOtherArea()
    {
        var handler = new FakeHttpMessageHandler()
            .RespondData(LoginPayload)
            .RespondData("""{"LanguageList":["en"]}""");
        var client = TestClientFactory.Create(handler, TestClientFactory.NoCredentials());

        await client.BuildClient<PlayFabClientApi>().LoginWithCustomIDAsync(LoginRequest());
        await client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        // A second area, built separately, with no credentials passed by hand.
        Assert.Equal("mock_entity_token", handler.Requests[1].Header("X-EntityToken"));
    }

    [Fact]
    public async Task LoginWithoutAnEntityTokenStillKeepsTheSessionTicket()
    {
        // EntityToken is optional on a login response. The older generated code walks
        // result.EntityToken.Entity without checking, which throws when PlayFab leaves it
        // out; a ticket-only login has to still count as a login.
        var handler = new FakeHttpMessageHandler()
            .RespondData("""{"SessionTicket":"mock_session_ticket","PlayFabId":"mock_playfab_id"}""");
        var client = TestClientFactory.Create(handler, TestClientFactory.NoCredentials());

        await client.BuildClient<PlayFabClientApi>().LoginWithCustomIDAsync(LoginRequest());

        Assert.Equal("mock_session_ticket", client.AuthContext.ClientSessionTicket);
        Assert.True(client.AuthContext.IsClientLoggedIn());
        Assert.False(client.AuthContext.IsEntityLoggedIn());
    }

    [Fact]
    public async Task ForgettingCredentialsEndsTheSession()
    {
        var handler = new FakeHttpMessageHandler()
            .RespondData(LoginPayload)
            .RespondData("""{"LanguageList":[]}""");
        var client = TestClientFactory.Create(handler, TestClientFactory.NoCredentials());

        await client.BuildClient<PlayFabClientApi>().LoginWithCustomIDAsync(LoginRequest());
        client.AuthContext.ForgetCredentials();

        Assert.False(client.AuthContext.IsClientLoggedIn());
        Assert.False(client.AuthContext.IsEntityLoggedIn());

        var error = await Assert.ThrowsAsync<PlayFabAuthenticationException>(
            () => client.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync());
        Assert.Equal(PlayFabErrorCode.EntityTokenMissing, error.Code);
    }

    [Fact]
    public async Task ClientsGivenTheSameContextShareCredentials()
    {
        // Options allow one context to be handed to several clients, which is how a title
        // server keeps one identity across areas built from different clients.
        var shared = new PlayFabAuthContext();
        var loggedIn = TestClientFactory.Create(
            new FakeHttpMessageHandler().RespondData(LoginPayload),
            TestClientFactory.Options() with { AuthContext = shared });
        var watchingHandler = new FakeHttpMessageHandler().RespondData("""{"LanguageList":["en"]}""");
        var watching = TestClientFactory.Create(
            watchingHandler,
            TestClientFactory.Options() with { AuthContext = shared });

        await loggedIn.BuildClient<PlayFabClientApi>().LoginWithCustomIDAsync(LoginRequest());
        await watching.BuildClient<PlayFabLocalizationApi>().GetLanguageListAsync();

        Assert.Equal("mock_session_ticket", shared.ClientSessionTicket);
        Assert.Equal("mock_entity_token", watchingHandler.LastRequest.Header("X-EntityToken"));
    }

    [Fact]
    public async Task ClientsThatWereNotGivenAContextDoNotShareOne()
    {
        var logged = TestClientFactory.Create(
            new FakeHttpMessageHandler().RespondData(LoginPayload),
            TestClientFactory.NoCredentials());
        var other = TestClientFactory.Create(
            new FakeHttpMessageHandler(),
            TestClientFactory.NoCredentials());

        await logged.BuildClient<PlayFabClientApi>().LoginWithCustomIDAsync(LoginRequest());

        Assert.True(logged.AuthContext.IsClientLoggedIn());
        Assert.False(other.AuthContext.IsClientLoggedIn());
    }

    [Fact]
    public async Task ASuccessfulLoginSendsNoCredentialHeader()
    {
        var handler = new FakeHttpMessageHandler().RespondData(LoginPayload);
        var client = TestClientFactory.Create(handler, TestClientFactory.NoCredentials());

        await client.BuildClient<PlayFabClientApi>().LoginWithCustomIDAsync(LoginRequest());

        Assert.Null(handler.LastRequest.Header("X-EntityToken"));
        Assert.Null(handler.LastRequest.Header("X-SecretKey"));
    }

    private static LoginWithCustomIDRequest LoginRequest() => new()
    {
        TitleId = "TEST_TITLE",
        CustomId = "test-custom-id",
        CreateAccount = true,
    };
}
