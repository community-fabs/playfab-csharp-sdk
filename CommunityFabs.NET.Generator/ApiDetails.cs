using CommunityFabs.NET.Generator.Templates.Models;
using System.Collections.Concurrent;
using System.Text.Json;

namespace CommunityFabs.NET.Generator;

static class ApiDetails
{
    const string RESOURCE_PREFIX = "https://raw.githubusercontent.com/PlayFab/API_Specs/master";
    static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Every document this run fetched, keyed by the path it came from. Read by
    /// <see cref="ClientVersion.ApiRevision"/> to fingerprint what was consumed.
    /// </summary>
    static readonly ConcurrentDictionary<string, string> Fetched = new();

    public static IReadOnlyDictionary<string, string> RawDocuments => Fetched;

    private static async Task<T> FetchResource<T>(string path) where T : class
    {
        var url = $"{RESOURCE_PREFIX}/{path}";
        using var httpClient = new HttpClient();
        // Newlines are normalised so that a difference in line endings cannot be mistaken for
        // PlayFab having changed the API.
        var json = (await httpClient.GetStringAsync(url)).Replace("\r\n", "\n");
        Fetched[path] = json;
        var toc = JsonSerializer.Deserialize<T>(json, SerializerOptions);
        if (toc == null)
        {
            throw new InvalidOperationException($"Failed to deserialize {path}");
        }
        return toc;
    }

    public static Task<ApiTableOfContents> GetTableOfContents() => FetchResource<ApiTableOfContents>("TOC.json");

    public static Task<SdkManualNotes> GetSdkManualNotes(string path) => FetchResource<SdkManualNotes>(path);

    public static Task<LegacyApiDocument> GetLegacyDocument(string path) => FetchResource<LegacyApiDocument>(path);
}
