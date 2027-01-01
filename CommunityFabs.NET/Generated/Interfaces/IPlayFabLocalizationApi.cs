using CommunityFabs.NET.Common.Models.Localization;

namespace CommunityFabs.NET;

/// <summary>
/// The Localization area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabLocalizationApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabLocalizationApi {
    /// <summary>
    /// Retrieves the list of allowed languages, only accessible by title entities
    /// <example><br/>Example:<code>
    /// var response = await localizationApi.GetLanguageListAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/locale/localization/getlanguagelist">Microsoft Documentation</see>
    /// </summary>
    Task<GetLanguageListResponse> GetLanguageListAsync(GetLanguageListRequest? request = null, CancellationToken cancellationToken = default);
}
