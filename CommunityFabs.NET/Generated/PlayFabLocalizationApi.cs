using CommunityFabs.NET.Common.Models.Localization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabLocalizationApi : PlayFabAreaApi, IPlayFabLocalizationApi {

    public PlayFabLocalizationApi(PlayFabApiClient client) : base(client) {
    }

    /// <inheritdoc />
    public Task<GetLanguageListResponse> GetLanguageListAsync(GetLanguageListRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLanguageListResponse>(new PlayFabApiCall("/Locale/GetLanguageList", PlayFabAuthType.EntityToken, request), cancellationToken);

}
