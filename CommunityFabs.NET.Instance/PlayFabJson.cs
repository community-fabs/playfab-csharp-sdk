using CommunityFabs.NET.Common;

namespace CommunityFabs.NET.Instance;

internal class PlayFabJsonError
{
    public required int code { get; set; }
    public string? status { get; set; }
    public string? error { get; set; }
    public int? errorCode { get; set; }
    public string? errorMessage { get; set; }
    public Dictionary<string, string[]>? errorDetails { get; set; }
    public uint? retryAfterSeconds { get; set; } = null;
}

internal class PlayFabJsonSuccess<TResult> where TResult : PlayFabResultCommon
{
    public int code { get; set; }
    public string status { get; set; }
    public TResult data { get; set; }
}
