using CommunityFabs.NET.Common.Models.Economy;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabEconomyApi : PlayFabAreaApi, IPlayFabEconomyApi {

    [SetsRequiredMembers]
    public PlayFabEconomyApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabEconomyJsonContext.Default;

    /// <inheritdoc />
    public Task<AddInventoryItemsResponse> AddInventoryItemsAsync(AddInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddInventoryItemsResponse>(new PlayFabApiCall("/Inventory/AddInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CompleteVersionedCatalogUploadResponse> CompleteVersionedCatalogUploadAsync(CompleteVersionedCatalogUploadRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CompleteVersionedCatalogUploadResponse>(new PlayFabApiCall("/VersionedCatalog/CompleteVersionedCatalogUpload", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateDraftItemResponse> CreateDraftItemAsync(CreateDraftItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateDraftItemResponse>(new PlayFabApiCall("/Catalog/CreateDraftItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateUploadUrlsResponse> CreateUploadUrlsAsync(CreateUploadUrlsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateUploadUrlsResponse>(new PlayFabApiCall("/Catalog/CreateUploadUrls", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateVersionedCatalogUploadURLResponse> CreateVersionedCatalogUploadURLAsync(CreateVersionedCatalogUploadURLRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateVersionedCatalogUploadURLResponse>(new PlayFabApiCall("/VersionedCatalog/CreateVersionedCatalogUploadURL", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateViewResponse> CreateViewAsync(CreateViewRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateViewResponse>(new PlayFabApiCall("/Catalog/CreateView", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteEntityItemReviewsResponse> DeleteEntityItemReviewsAsync(DeleteEntityItemReviewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteEntityItemReviewsResponse>(new PlayFabApiCall("/Catalog/DeleteEntityItemReviews", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteInventoryCollectionResponse> DeleteInventoryCollectionAsync(DeleteInventoryCollectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteInventoryCollectionResponse>(new PlayFabApiCall("/Inventory/DeleteInventoryCollection", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteInventoryItemsResponse> DeleteInventoryItemsAsync(DeleteInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteInventoryItemsResponse>(new PlayFabApiCall("/Inventory/DeleteInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteItemResponse> DeleteItemAsync(DeleteItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteItemResponse>(new PlayFabApiCall("/Catalog/DeleteItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteVersionedCatalogAsync(DeleteVersionedCatalogRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/VersionedCatalog/DeleteVersionedCatalog", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteViewResponse> DeleteViewAsync(DeleteViewRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteViewResponse>(new PlayFabApiCall("/Catalog/DeleteView", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExecuteInventoryOperationsResponse> ExecuteInventoryOperationsAsync(ExecuteInventoryOperationsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExecuteInventoryOperationsResponse>(new PlayFabApiCall("/Inventory/ExecuteInventoryOperations", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExecuteTransferOperationsResponse> ExecuteTransferOperationsAsync(ExecuteTransferOperationsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExecuteTransferOperationsResponse>(new PlayFabApiCall("/Inventory/ExecuteTransferOperations", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<IActionResult> ExportVersionedCatalogAsync(ExportVersionedCatalogRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<IActionResult>(new PlayFabApiCall("/VersionedCatalog/ExportVersionedCatalog", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCatalogConfigResponse> GetCatalogConfigAsync(GetCatalogConfigRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCatalogConfigResponse>(new PlayFabApiCall("/Catalog/GetCatalogConfig", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetDraftItemResponse> GetDraftItemAsync(GetDraftItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetDraftItemResponse>(new PlayFabApiCall("/Catalog/GetDraftItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetDraftItemsResponse> GetDraftItemsAsync(GetDraftItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetDraftItemsResponse>(new PlayFabApiCall("/Catalog/GetDraftItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityDraftItemsResponse> GetEntityDraftItemsAsync(GetEntityDraftItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityDraftItemsResponse>(new PlayFabApiCall("/Catalog/GetEntityDraftItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityItemReviewResponse> GetEntityItemReviewAsync(GetEntityItemReviewRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityItemReviewResponse>(new PlayFabApiCall("/Catalog/GetEntityItemReview", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetInventoryCollectionIdsResponse> GetInventoryCollectionIdsAsync(GetInventoryCollectionIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetInventoryCollectionIdsResponse>(new PlayFabApiCall("/Inventory/GetInventoryCollectionIds", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetInventoryItemsResponse> GetInventoryItemsAsync(GetInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetInventoryItemsResponse>(new PlayFabApiCall("/Inventory/GetInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetInventoryOperationStatusResponse> GetInventoryOperationStatusAsync(GetInventoryOperationStatusRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetInventoryOperationStatusResponse>(new PlayFabApiCall("/Inventory/GetInventoryOperationStatus", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemResponse> GetItemAsync(GetItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemResponse>(new PlayFabApiCall("/Catalog/GetItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemContainersResponse> GetItemContainersAsync(GetItemContainersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemContainersResponse>(new PlayFabApiCall("/Catalog/GetItemContainers", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemModerationStateResponse> GetItemModerationStateAsync(GetItemModerationStateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemModerationStateResponse>(new PlayFabApiCall("/Catalog/GetItemModerationState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemPublishStatusResponse> GetItemPublishStatusAsync(GetItemPublishStatusRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemPublishStatusResponse>(new PlayFabApiCall("/Catalog/GetItemPublishStatus", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemReviewsResponse> GetItemReviewsAsync(GetItemReviewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemReviewsResponse>(new PlayFabApiCall("/Catalog/GetItemReviews", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemReviewSummaryResponse> GetItemReviewSummaryAsync(GetItemReviewSummaryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemReviewSummaryResponse>(new PlayFabApiCall("/Catalog/GetItemReviewSummary", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetItemsResponse> GetItemsAsync(GetItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetItemsResponse>(new PlayFabApiCall("/Catalog/GetItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTransactionHistoryResponse> GetTransactionHistoryAsync(GetTransactionHistoryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTransactionHistoryResponse>(new PlayFabApiCall("/Inventory/GetTransactionHistory", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetVersionedCatalogItemResponse> GetVersionedCatalogItemAsync(GetVersionedCatalogItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetVersionedCatalogItemResponse>(new PlayFabApiCall("/VersionedCatalog/GetVersionedCatalogItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetVersionedCatalogUploadStatusResponse> GetVersionedCatalogUploadStatusAsync(GetVersionedCatalogUploadStatusRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetVersionedCatalogUploadStatusResponse>(new PlayFabApiCall("/VersionedCatalog/GetVersionedCatalogUploadStatus", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetViewResponse> GetViewAsync(GetViewRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetViewResponse>(new PlayFabApiCall("/Catalog/GetView", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetViewsResponse> GetViewsAsync(GetViewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetViewsResponse>(new PlayFabApiCall("/Catalog/GetViews", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetXsollaPaymentTokenResponse> GetXsollaPaymentTokenAsync(GetXsollaPaymentTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetXsollaPaymentTokenResponse>(new PlayFabApiCall("/Inventory/GetXsollaPaymentToken", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListVersionedCatalogsResponse> ListVersionedCatalogsAsync(ListVersionedCatalogsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListVersionedCatalogsResponse>(new PlayFabApiCall("/VersionedCatalog/ListVersionedCatalogs", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<PublishDraftItemResponse> PublishDraftItemAsync(PublishDraftItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<PublishDraftItemResponse>(new PlayFabApiCall("/Catalog/PublishDraftItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<PurchaseInventoryItemsResponse> PurchaseInventoryItemsAsync(PurchaseInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<PurchaseInventoryItemsResponse>(new PlayFabApiCall("/Inventory/PurchaseInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemAppleAppStoreInventoryItemsResponse> RedeemAppleAppStoreInventoryItemsAsync(RedeemAppleAppStoreInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemAppleAppStoreInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemAppleAppStoreInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemAppleAppStoreWithJwsInventoryItemsResponse> RedeemAppleAppStoreWithJwsInventoryItemsAsync(RedeemAppleAppStoreWithJwsInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemAppleAppStoreWithJwsInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemAppleAppStoreWithJwsInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemGooglePlayInventoryItemsResponse> RedeemGooglePlayInventoryItemsAsync(RedeemGooglePlayInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemGooglePlayInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemGooglePlayInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemMicrosoftStoreInventoryItemsResponse> RedeemMicrosoftStoreInventoryItemsAsync(RedeemMicrosoftStoreInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemMicrosoftStoreInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemMicrosoftStoreInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemNintendoEShopInventoryItemsResponse> RedeemNintendoEShopInventoryItemsAsync(RedeemNintendoEShopInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemNintendoEShopInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemNintendoEShopInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemPlayStationStoreInventoryItemsResponse> RedeemPlayStationStoreInventoryItemsAsync(RedeemPlayStationStoreInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemPlayStationStoreInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemPlayStationStoreInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemSteamInventoryItemsResponse> RedeemSteamInventoryItemsAsync(RedeemSteamInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemSteamInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemSteamInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemXsollaInventoryItemsResponse> RedeemXsollaInventoryItemsAsync(RedeemXsollaInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemXsollaInventoryItemsResponse>(new PlayFabApiCall("/Inventory/RedeemXsollaInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ReportItemResponse> ReportItemAsync(ReportItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ReportItemResponse>(new PlayFabApiCall("/Catalog/ReportItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ReportItemReviewResponse> ReportItemReviewAsync(ReportItemReviewRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ReportItemReviewResponse>(new PlayFabApiCall("/Catalog/ReportItemReview", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ReviewItemResponse> ReviewItemAsync(ReviewItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ReviewItemResponse>(new PlayFabApiCall("/Catalog/ReviewItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SearchItemsResponse> SearchItemsAsync(SearchItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SearchItemsResponse>(new PlayFabApiCall("/Catalog/SearchItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetItemModerationStateResponse> SetItemModerationStateAsync(SetItemModerationStateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetItemModerationStateResponse>(new PlayFabApiCall("/Catalog/SetItemModerationState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SubmitItemReviewVoteResponse> SubmitItemReviewVoteAsync(SubmitItemReviewVoteRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SubmitItemReviewVoteResponse>(new PlayFabApiCall("/Catalog/SubmitItemReviewVote", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SubtractInventoryItemsResponse> SubtractInventoryItemsAsync(SubtractInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SubtractInventoryItemsResponse>(new PlayFabApiCall("/Inventory/SubtractInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<TakedownItemReviewsResponse> TakedownItemReviewsAsync(TakedownItemReviewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<TakedownItemReviewsResponse>(new PlayFabApiCall("/Catalog/TakedownItemReviews", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<TransferInventoryItemsResponse> TransferInventoryItemsAsync(TransferInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<TransferInventoryItemsResponse>(new PlayFabApiCall("/Inventory/TransferInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCatalogConfigResponse> UpdateCatalogConfigAsync(UpdateCatalogConfigRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCatalogConfigResponse>(new PlayFabApiCall("/Catalog/UpdateCatalogConfig", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateDraftItemResponse> UpdateDraftItemAsync(UpdateDraftItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateDraftItemResponse>(new PlayFabApiCall("/Catalog/UpdateDraftItem", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateInventoryItemsResponse> UpdateInventoryItemsAsync(UpdateInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateInventoryItemsResponse>(new PlayFabApiCall("/Inventory/UpdateInventoryItems", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateViewResponse> UpdateViewAsync(UpdateViewRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateViewResponse>(new PlayFabApiCall("/Catalog/UpdateView", PlayFabAuthType.EntityToken, request), cancellationToken);

}
