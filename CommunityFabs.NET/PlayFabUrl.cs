using System.Text;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// Builds the request URL. This deliberately does not call
/// <see cref="PlayFabSettings.GetFullUrl"/>: that resolves
/// <see cref="PlayFabSettings.staticSettings"/> when no settings are passed, which is
/// the process-wide mutable state this package exists to avoid. The rules themselves
/// are unchanged, so the same options produce the same URL either way.
/// </summary>
internal static class PlayFabUrl
{
    internal static string Build(PlayFabClientOptions options, string path)
    {
        // A path that does not start with "/" is already absolute, which is how a
        // private cluster or a test double can be pointed at without touching options.
        if (!path.StartsWith("/", StringComparison.Ordinal))
        {
            return AppendGetParams(path, options.RequestGetParams);
        }

        var baseUrl = options.ProductionEnvironmentUrl;
        var builder = new StringBuilder();

        if (!baseUrl.StartsWith("http", StringComparison.Ordinal))
        {
            builder.Append("https://");

            if (!string.IsNullOrEmpty(options.TitleId))
            {
                builder.Append(options.TitleId).Append('.');
            }

            if (!string.IsNullOrEmpty(options.VerticalName))
            {
                builder.Append(options.VerticalName).Append('.');
            }
        }

        builder.Append(baseUrl).Append(path);

        return AppendGetParams(builder.ToString(), options.RequestGetParams);
    }

    private static string AppendGetParams(string url, IReadOnlyDictionary<string, string>? getParams)
    {
        if (getParams == null || getParams.Count == 0)
        {
            return url;
        }

        var builder = new StringBuilder(url);
        var separator = url.IndexOf('?') >= 0 ? '&' : '?';

        foreach (var param in getParams)
        {
            builder.Append(separator).Append(param.Key).Append('=').Append(param.Value);
            separator = '&';
        }

        return builder.ToString();
    }
}
