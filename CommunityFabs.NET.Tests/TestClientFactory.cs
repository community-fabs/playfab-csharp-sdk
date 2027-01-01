using CommunityFabs.NET.Tests.Mocks;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// Builds a client aimed at a fake transport, so a test states only what differs from the
/// ordinary case. The analogue of <c>createMockPlayfabClient</c> in the JavaScript SDK,
/// with real objects instead of mocks: nothing here needs stubbing, because every
/// interesting behaviour is observable on the wire.
/// </summary>
internal static class TestClientFactory
{
    /// <summary>
    /// A title, a secret, and an entity token. Varied with <c>with</c> rather than by
    /// mutation, because the options are init-only: a test that mutates its own
    /// configuration after handing it over is testing something the package does not
    /// support.
    /// </summary>
    internal static PlayFabClientOptions Options() => new PlayFabClientOptions
    {
        TitleId = "TEST_TITLE",
        DeveloperSecretKey = "TEST_SECRET",
        AuthContext = new PlayFabAuthContext(entityToken: "TEST_ENTITY_TOKEN"),
    };

    /// <summary> The same, but with nothing to authenticate with. </summary>
    internal static PlayFabClientOptions NoCredentials() => Options() with
    {
        AuthContext = new PlayFabAuthContext(),
    };

    internal static PlayFabApiClient Create(
        FakeHttpMessageHandler handler,
        PlayFabClientOptions? options = null,
        params IPlayFabMiddleware[] middleware)
    {
        var client = new PlayFabApiClient(options ?? Options()).WithHttpClient(new HttpClient(handler));

        foreach (var stage in middleware)
        {
            client.WithMiddleware(stage);
        }

        return client;
    }
}
