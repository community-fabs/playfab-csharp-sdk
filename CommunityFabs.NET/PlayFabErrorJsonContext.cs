using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for PlayFab's error body. This is the one type the package serializes
/// that is not a PlayFab model, so it is not in the generated
/// <see cref="PlayFabJsonSerializerContext"/>, and registering it there would force the
/// type public for no reason a caller would thank us for.
/// </summary>
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(PlayFabTransport.ErrorPayload))]
internal partial class PlayFabErrorJsonContext : JsonSerializerContext
{
}
