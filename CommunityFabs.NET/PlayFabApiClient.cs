using System.Text;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// A PlayFab client, built by configuring the instance you constructed. Both halves of
/// the older SDK's design are avoided here: the settings are immutable and per-client
/// rather than process-global, and a failure leaves by exception rather than by a
/// branch at the start of every call.
/// </summary>
/// <example>
/// <code>
/// var client = new PlayFabApiClient(new PlayFabClientOptions { TitleId = "ABCDEF" })
///     .WithHttpClient(pollyClient)
///     .WithMiddleware(new LoggingMiddleware());
///
/// var localization = client.BuildClient&lt;PlayFabLocalizationApi&gt;();
/// var languages = await localization.GetLanguageListAsync(ct);
/// </code>
/// </example>
public sealed class PlayFabApiClient
{
    private static readonly JsonSerializerOptions DefaultSerializerOptions = new JsonSerializerOptions
    {
        // PlayFab sends the same casing the models declare, so this only forgives a response
        // that does not; request bodies are unaffected. Resolvers are per area and are added
        // in SerializerOptionsFor, so an area nothing calls stays unreferenced.
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>
    /// The fallback of last resort. A handful of PlayFab members are typed <c>object</c> and
    /// carry values no source generator can have seen, so this is the only metadata that
    /// still has to be read off a type at runtime; every PlayFab model itself is answered
    /// from generated metadata before the chain reaches here.
    /// </summary>
    /// <remarks>
    /// The suppression sits on a method rather than on the field that holds the result, even
    /// though that reads oddly: a field initializer is compiled into the static constructor,
    /// and the trimmer reports the call against that constructor, where an attribute on the
    /// field does not reach it.
    /// </remarks>
    private static readonly IJsonTypeInfoResolver ReflectionResolver = CreateReflectionResolver();

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Reached only for the members typed object, which is what the package did before source generation existed.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "As above: no PlayFab model needs this resolver.")]
    private static DefaultJsonTypeInfoResolver CreateReflectionResolver() => new DefaultJsonTypeInfoResolver();

    private readonly ConcurrentDictionary<JsonSerializerContext, JsonSerializerOptions> _serializerOptions =
        new ConcurrentDictionary<JsonSerializerContext, JsonSerializerOptions>();

    private readonly JsonSerializerOptions _serializerOptionsWithoutContext;

    /// <summary>
    /// The options to serialize with for one area: the caller's, with that area's generated
    /// metadata placed in front of whatever resolvers they brought.
    /// </summary>
    /// <remarks>
    /// A copy rather than the caller's own instance, which may already be frozen by use
    /// elsewhere and is theirs to configure. The area's context goes first so that the only
    /// contexts an application reaches are the ones for the areas it calls, which is what
    /// lets a linker remove the rest; a caller who registered their own types is still
    /// consulted, and reflection stays last.
    /// </remarks>
    private JsonSerializerOptions SerializerOptionsFor(JsonSerializerContext? context)
        => context is null
            ? _serializerOptionsWithoutContext
            : _serializerOptions.GetOrAdd(context, CreateSerializerOptions);

    private JsonSerializerOptions CreateSerializerOptions(JsonSerializerContext? context)
    {
        var effective = new JsonSerializerOptions(SerializerOptions);
        var requested = effective.TypeInfoResolverChain.ToArray();

        effective.TypeInfoResolverChain.Clear();

        if (context is not null)
        {
            effective.TypeInfoResolverChain.Add(context);
        }

        foreach (var resolver in requested)
        {
            effective.TypeInfoResolverChain.Add(resolver);
        }

        effective.TypeInfoResolverChain.Add(ReflectionResolver);

        return effective;
    }

    private readonly object _gate = new object();
    private readonly List<IPlayFabMiddleware> _middleware = new List<IPlayFabMiddleware>();
    private PlayFabNextHandler? _pipeline;
    private HttpClient _httpClient;

    /// <summary>
    /// Creates a client that owns its <see cref="HttpClient"/>. The type is not
    /// disposable, because disposing an <see cref="HttpClient"/> while a call is in
    /// flight is the classic way to lose a socket; pass your own client if you want
    /// that lifetime under your control.
    /// </summary>
    public PlayFabApiClient(PlayFabClientOptions options, HttpClient? httpClient = null)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));

        if (Options.TitleId is not { Length: > 0 })
        {
            throw new ArgumentException("TitleId is required.", nameof(options));
        }

        _httpClient = httpClient ?? new HttpClient();
        AuthContext = options.AuthContext ?? new PlayFabAuthContext();
        SerializerOptions = options.SerializerOptions ?? DefaultSerializerOptions;

        // An area written by hand brings no metadata of its own. Building that variant once
        // here keeps the dictionary above to keys it can hold and this off every lock.
        _serializerOptionsWithoutContext = CreateSerializerOptions(null);
    }

    /// <summary> The options this client was created with. </summary>
    public PlayFabClientOptions Options { get; }

    /// <summary>
    /// The credentials shared by every area client built from this one.
    /// </summary>
    public PlayFabAuthContext AuthContext { get; }

    internal JsonSerializerOptions SerializerOptions { get; }

    /// <summary>
    /// Use <paramref name="httpClient"/> for every call, which is how a Polly-decorated
    /// client or one with a custom <see cref="DelegatingHandler"/> gets in. The client
    /// is never disposed here, since it was not created here.
    /// </summary>
    public PlayFabApiClient WithHttpClient(HttpClient httpClient)
    {
        if (httpClient is null)
        {
            throw new ArgumentNullException(nameof(httpClient));
        }

        lock (_gate)
        {
            Freeze("WithHttpClient");
            _httpClient = httpClient;
        }

        return this;
    }

    /// <summary>
    /// Adds a stage around every call. The first added is the outermost.
    /// </summary>
    public PlayFabApiClient WithMiddleware(IPlayFabMiddleware middleware)
    {
        if (middleware is null)
        {
            throw new ArgumentNullException(nameof(middleware));
        }

        lock (_gate)
        {
            Freeze("WithMiddleware");
            _middleware.Add(middleware);
        }

        return this;
    }

    /// <summary>
    /// Adds a stateless stage, constructed with its parameterless constructor. Prefer
    /// the instance overload for anything configurable: a retry stage needs a retry
    /// count, which a <c>new()</c> constraint cannot pass.
    /// </summary>
    public PlayFabApiClient WithMiddleware<TMiddleware>()
        where TMiddleware : IPlayFabMiddleware, new()
        => WithMiddleware(new TMiddleware());

    /// <summary>
    /// Creates an area API surface, wired to this client's options, credentials and
    /// pipeline. An area holds nothing but a reference back here, so build one wherever
    /// it is needed instead of holding on to it.
    /// </summary>
    /// <remarks>
    /// Nothing here is reflective. The <c>new()</c> constraint compiles to a direct
    /// allocation, and <see cref="PlayFabAreaApi.Client"/> is a required member, so the
    /// compiler enforces the wiring a linker would otherwise have to preserve. Writing
    /// <c>new PlayFabLocalizationApi { Client = client }</c> is the same construction.
    /// </remarks>
    public TClient BuildClient<TClient>()
        where TClient : PlayFabAreaApi, new()
        => new() { Client = this };

    internal PlayFabNextHandler Pipeline
    {
        get
        {
            lock (_gate)
            {
                return _pipeline ??= PlayFabPipeline.Build(_middleware.ToArray(), _httpClient);
            }
        }
    }

    internal async Task<TResult> SendAreaRequestAsync<TResult>(
        PlayFabApiCall call,
        JsonSerializerContext? jsonContext,
        CancellationToken cancellationToken)
        where TResult : PlayFabResultCommon
    {
        var context = new PlayFabRequestContext(
            call,
            Options,
            ResolveAuthContext(call.Request),
            typeof(TResult),
            SerializerOptionsFor(jsonContext));

        var response = await Pipeline(context, cancellationToken).ConfigureAwait(false);

        return (TResult)response.Result!;
    }

    /// <summary>
    /// Honours the per-request credential override the older SDK exposes as
    /// <see cref="PlayFabRequestCommon.AuthenticationContext"/>, so an override written
    /// against one package keeps working against the other.
    /// </summary>
    private PlayFabAuthContext ResolveAuthContext(object? request)
    {
        if (request is PlayFabRequestCommon common)
        {
            var legacy = common.AuthenticationContext;

            if (legacy is not null)
            {
                return PlayFabAuthContext.FromLegacyContext(legacy);
            }
        }

        return AuthContext;
    }

    /// <summary>
    /// Builds the pipeline, which fixes the middleware list and the transport client for
    /// the lifetime of this object. Configuration attempted after that point is refused
    /// rather than silently ignored, since a stage that never runs is the kind of bug
    /// that costs a day to find.
    /// </summary>
    private void Freeze(string attempted)
    {
        if (_pipeline is not null)
        {
            throw new InvalidOperationException(
                $"This client already has a pipeline, so {attempted} would have no effect. "
                + "Configure the client before its first call, or build a second client.");
        }
    }
}
