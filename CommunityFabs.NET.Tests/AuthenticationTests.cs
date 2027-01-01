using CommunityFabs.NET.Tests.Mocks;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// <c>GetEntityToken</c> adds an entity identity to whatever the caller already has. The
/// same ground <c>authentication.test.ts</c> covers in the JavaScript SDK, plus the part it
/// does not: the identity that was already there.
/// </summary>
public class AuthenticationTests
{
    private const string EntityTokenPayload =
        """
        {"EntityToken":"mock_entity_token",
         "Entity":{"Id":"mock_entity_id","Type":"title_player_account"}}
        """;

    [Fact]
    public async Task GetEntityTokenStoresTheEntityTokenItIsHanded()
    {
        var handler = new FakeHttpMessageHandler().RespondData(EntityTokenPayload);
        var client = TestClientFactory.Create(handler, Credentials(clientSessionTicket: "mock_session_ticket"));

        var result = await client.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();

        Assert.Equal("mock_entity_token", result.EntityToken);
        Assert.Equal("mock_entity_token", client.AuthContext.EntityToken);
        Assert.Equal("mock_entity_id", client.AuthContext.EntityId);
        Assert.Equal("title_player_account", client.AuthContext.EntityType);
        Assert.True(client.AuthContext.IsEntityLoggedIn());
    }

    [Fact]
    public async Task GetEntityTokenKeepsTheLoginItWasCalledFrom()
    {
        // The response carries only entity credentials. Replacing the whole context here
        // would silently log the caller out of the Client API, which is what writing all
        // five fields invites.
        var handler = new FakeHttpMessageHandler().RespondData(EntityTokenPayload);
        var client = TestClientFactory.Create(handler, Credentials(
            clientSessionTicket: "mock_session_ticket",
            playFabId: "mock_playfab_id"));

        await client.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();

        Assert.Equal("mock_session_ticket", client.AuthContext.ClientSessionTicket);
        Assert.Equal("mock_playfab_id", client.AuthContext.PlayFabId);
        Assert.True(client.AuthContext.IsClientLoggedIn());
    }

    [Fact]
    public async Task GetEntityTokenReplacesTheEntityCredentialsItReplaces()
    {
        var handler = new FakeHttpMessageHandler().RespondData(EntityTokenPayload);
        var client = TestClientFactory.Create(handler, Credentials(
            clientSessionTicket: "mock_session_ticket",
            entityToken: "stale_entity_token",
            entityId: "stale_entity_id",
            entityType: "title_account"));

        await client.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();

        Assert.Equal("mock_entity_token", client.AuthContext.EntityToken);
        Assert.Equal("mock_entity_id", client.AuthContext.EntityId);
        Assert.Equal("title_player_account", client.AuthContext.EntityType);
    }

    [Fact]
    public async Task AnEmptyResponseClearsTheEntityCredentialsAndNothingElse()
    {
        var handler = new FakeHttpMessageHandler().RespondData("{}");
        var client = TestClientFactory.Create(handler, Credentials(
            clientSessionTicket: "mock_session_ticket",
            entityToken: "stale_entity_token",
            entityId: "stale_entity_id"));

        await client.BuildClient<PlayFabAuthenticationApi>().GetEntityTokenAsync();

        Assert.False(client.AuthContext.IsEntityLoggedIn());
        Assert.Null(client.AuthContext.EntityId);
        Assert.True(client.AuthContext.IsClientLoggedIn());
    }

    private static PlayFabClientOptions Credentials(
        string? clientSessionTicket = null,
        string? entityToken = null,
        string? playFabId = null,
        string? entityId = null,
        string? entityType = null)
        => TestClientFactory.Options() with
        {
            AuthContext = new PlayFabAuthContext(
                clientSessionTicket,
                entityToken,
                playFabId,
                entityId,
                entityType),
        };
}
