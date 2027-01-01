using CommunityFabs.NET.Common.Models.Localization;

namespace CommunityFabs.NET;

/// <summary>
/// The Localization area.
/// </summary>
/// <remarks>
/// <para>
/// Hand-written on purpose, at the path the generator will eventually own: this is the
/// shape to copy into a template, and it is cheaper to argue about one method than
/// nineteen templates. It sits under <c>Generated/</c> so the eventual swap is an
/// overwrite rather than a move.
/// </para>
/// <para>
/// Area classes are named <c>PlayFab{Area}Api</c>, matching the
/// <c>IPlayFab{Area}Api</c> interfaces in <c>CommunityFabs.NET.Common</c>, but they do
/// not implement them: those return <c>PlayFabResult&lt;T&gt;</c>, the shape this package
/// exists to move away from. Taking the interface would reintroduce the per-call branch
/// at every implementation too.
/// </para>
/// <para>
/// The generator currently wipes only <c>CommunityFabs.NET.Common/Generated</c> and
/// <c>CommunityFabs.NET.Instance/Generated</c>. The moment it gains an output path for
/// this project, that wipe reaches this file — so the Localization template has to land
/// in the same change that widens the wipe, or the area silently disappears.
/// </para>
/// </remarks>
public sealed class PlayFabLocalizationApi : PlayFabAreaApi
{
    public PlayFabLocalizationApi(PlayFabApiClient client) : base(client)
    {
    }

    /// <summary>
    /// Retrieves the list of languages and locales available for a title.
    /// </summary>
    /// <param name="request">Optional request body; sending null posts an empty object.</param>
    /// <param name="cancellationToken">Cancels the call. The HTTP request is aborted, not abandoned.</param>
    /// <exception cref="PlayFabAuthenticationException">No entity token is available to send.</exception>
    /// <exception cref="PlayFabApiException">PlayFab rejected the call.</exception>
    /// <exception cref="PlayFabTransportException">The request could not be sent or answered.</exception>
    public Task<GetLanguageListResponse> GetLanguageListAsync(
        GetLanguageListRequest? request = null,
        CancellationToken cancellationToken = default)
        => SendAsync<GetLanguageListResponse>(
            new PlayFabApiCall("/Locale/GetLanguageList", PlayFabAuthType.EntityToken, request),
            cancellationToken);
}
