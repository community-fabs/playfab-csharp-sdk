using CommunityFabs.NET.Common.Models.Localization;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabLocalizationApi : PlayFabAreaApi, IPlayFabLocalizationApi {

    [SetsRequiredMembers]
    public PlayFabLocalizationApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabLocalizationJsonContext.Default;

    /// <inheritdoc />
    public Task<GetLanguageListResponse> GetLanguageListAsync(GetLanguageListRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLanguageListResponse>(new PlayFabApiCall("/Locale/GetLanguageList", PlayFabAuthType.EntityToken, request), cancellationToken);

}
