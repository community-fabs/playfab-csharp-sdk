# Unofficial PlayFab C# SDK

## 1. Overview

The PlayFab client API for .NET. One object holds your configuration, area APIs come
off it, and a call returns its result or throws.

- Configuration lives in an immutable `PlayFabClientOptions` owned by one client, so two
  titles in one process can have different settings and no code anywhere can change them
  mid-flight.
- A failed call leaves by exception. `PlayFabApiException` carries the PlayFab error
  code, the HTTP status, and the request id.
- Logging, retries, and extra headers go in middleware that sees PlayFab concepts rather
  than raw HTTP.
- It targets `netstandard2.0` and `net8.0`.

> ⚠️ These classes are auto-generated using the same resources the PlayFab team uses, but are not officially endorsed or supported by them in any way, shape, or form.

## 2. Target frameworks

`netstandard2.0` and `net8.0`.

The legacy leg carries `System.Text.Json` and its shims
(`Microsoft.Bcl.AsyncInterfaces`, `System.Buffers`, `System.Memory`,
`System.Numerics.Vectors`, `System.Runtime.CompilerServices.Unsafe`,
`System.Text.Encodings.Web`, `System.Threading.Tasks.Extensions` and
`Microsoft.NETCore.Platforms`). A `net8.0` consumer binds the other asset and
inherits none of that.

## 3. Trimming and Native AOT

The `net8.0` asset is trim and Native AOT compatible. Neither half of the design leaves the
linker guessing:

- An area is created through a `new()` constraint rather than by looking up a constructor,
  so the constructor is referenced like any other call.
- Request bodies and result models are serialised from generated metadata. Each area gets its
  own context, registered for the types that area declares plus the collections and nullable
  enums its properties imply.

An area hands its own context to the pipeline, so the metadata an application reaches is the
metadata for the areas it calls. That distinction is the whole reason for the per-area split:
a context is a class, and a class nothing references is a class a linker removes. In a trimmed
build that calls two of the nineteen areas, the PlayFab assemblies come to about 2.2 MB
against 10.7 MB for the same build without the split; a build that calls one small area lands
near 100 KB. An application that calls every area still pays for all of it, and pays about the
same as it would have, so the split is a gain and never a loss.

Nothing has to be named by hand: the generated context goes in front of whatever resolvers
the caller configured, and reflection stays last. Reflection is in the chain for one reason —
a handful of PlayFab members are typed `object` and carry values no source generator can have
seen, `RunCloudScriptRequest.Params` being the notable one. Those members are the only ones
whose metadata cannot be generated ahead of time, and if they matter to an AOT build, the
fix is to register the types behind them on a context of the application's own.

Unity's IL2CPP is a different toolchain and is not covered by the same claim, though it
benefits from both points above for the same reason.

## 4. Usage

```csharp
using CommunityFabs.NET;

var client = new PlayFabApiClient(new PlayFabClientOptions
{
    TitleId = "ABCDEF",
    DeveloperSecretKey = "secret",
});
```

There is no `Build()` step. The `With*` methods configure the client you already
constructed, and the pipeline is assembled when the first call needs it.

An area API is built from the client, and holds nothing but a reference back to it:

```csharp
// GetLanguageList is an entity call. GetEntityToken authenticates with the developer
// secret key and writes the token it receives onto the client, so every area built from
// that client can use it.
var authentication = client.BuildClient<PlayFabAuthenticationApi>();
await authentication.GetEntityTokenAsync();

var localization = client.BuildClient<PlayFabLocalizationApi>();
var languages = await localization.GetLanguageListAsync();

if (languages.LanguageList != null)
{
    foreach (var language in languages.LanguageList)
    {
        Console.WriteLine(language);
    }
}
```

Constructing one directly is the same thing:

```csharp
var localization = new PlayFabLocalizationApi { Client = client };
```

`BuildClient<TClient>()` performs that construction and nothing more, so neither form goes
through reflection, which is the lookup a linker cannot follow.

A method returns its result type directly. There is no wrapper to unwrap and no
`Error` field to check, because a failed call leaves by exception:

```csharp
using CommunityFabs.NET;

try
{
    await localization.GetLanguageListAsync();
}
catch (PlayFabApiException e) when (e.IsRetryable)
{
    // The service was busy or unreachable. e.RetryAfterSeconds, if set, is the
    // delay it asked for.
}
catch (PlayFabApiException e)
{
    Console.WriteLine($"{e.Code}: {e.Message}");
    Console.WriteLine(e.RequestId);
}
```

`PlayFabAuthenticationException` and `PlayFabTransportException` both derive from
`PlayFabApiException`, so one `catch` covers everything while code that cares about
the difference can still test for it. A call that needs a credential the client does
not hold throws the authentication one before the request goes out.

## 5. Credentials

`PlayFabAuthContext` holds the session ticket and entity token. Every area built from
one `PlayFabApiClient` shares it, so logging in through any of them is visible to all
of them.

```csharp
var client = new PlayFabApiClient(new PlayFabClientOptions
{
    TitleId = "ABCDEF",
    AuthContext = new PlayFabAuthContext(entityToken: "AAE2ABCD..."),
});
```

Pass an existing context in the options to have two clients share credentials.

The five credentials are stored as one immutable snapshot behind a single field, so a
reader never sees a new entity token next to an old entity id. Calls that establish
credentials write them back themselves; `ForgetCredentials()` drops them all, after
which the next call that needs one throws `PlayFabAuthenticationException`.

A request that already carries an `AuthenticationContext` overrides the client's
credentials for that one call.

## 6. Middleware

A middleware stage wraps a call with PlayFab's own vocabulary: the error code, the
credential, the deserialized result. For raw-HTTP interception there is already
`DelegatingHandler`.

```csharp
using CommunityFabs.NET;

public sealed class LoggingMiddleware : IPlayFabMiddleware
{
    public async Task<PlayFabResponse> InvokeAsync(
        PlayFabRequestContext context,
        PlayFabNextHandler next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"→ {context.Call.Path}");

        try
        {
            var response = await next(context, cancellationToken);
            Console.WriteLine($"← {context.Call.Path} {response.HttpStatus}");
            return response;
        }
        catch (PlayFabApiException e)
        {
            Console.WriteLine($"! {context.Call.Path} {e.Code}");
            throw;
        }
    }
}
```

Register them on the client. Stages are onion-ordered, outermost first, so the first
one you add is the first one a call enters and the last one it leaves:

```csharp
var client = new PlayFabApiClient(options)
    .WithMiddleware(new LoggingMiddleware())
    .WithMiddleware(new HeaderMiddleware("X-Correlation", "trace-42"));
```

### Headers

`context.Headers` is the only place headers come from:

```csharp
public sealed class HeaderMiddleware(string name, string value) : IPlayFabMiddleware
{
    public Task<PlayFabResponse> InvokeAsync(
        PlayFabRequestContext context,
        PlayFabNextHandler next,
        CancellationToken cancellationToken)
    {
        context.Headers[name] = value;

        return next(context, cancellationToken);
    }
}
```

To attach a header to some calls rather than every call, branch on
`context.Call.Path` or on the request type — a stage sees the same typed call the
transport does. Per-call metadata that PlayFab itself understands already has a
first-class home: most request models carry `CustomTags`.

`WithMiddleware<TMiddleware>()` constructs with a parameterless constructor, so it only
fits stateless stages. Anything configurable takes an instance — a retry stage has to
carry its retry count with it.

The built-in stages that attach the credential and the `X-PlayFabSDK` header sit
*inside* your own, which is what lets a retry stage pick up a session ticket that a
concurrent login refreshed. Headers the built-ins add are visible on
`context.Headers` after you await `next`, so a logging stage can still report them.

More shapes for a stage (retrying with the delay PlayFab asked for, request timing,
reading the typed result, or short-circuiting a call without sending it) are in the
[middleware docs](https://community-fabs.github.io/sdks/dotnet/middleware).

## 7. Bringing your own HTTP client

```csharp
var client = new PlayFabApiClient(options).WithHttpClient(myPollyClient);
```

This is how Polly policies, proxies, or platform-specific handlers get in. On
`netstandard2.0` it is also how a caller substitutes a `WinHttpHandler` for HTTP/2 and
modern TLS.

The client is never disposed here, because it was not created here. That is also why
`PlayFabApiClient` is not `IDisposable`: disposing an `HttpClient` mid-call is the
classic way to lose a socket.

## 8. Areas

All 19 areas are generated into `Generated/`, 845 methods between them. Each has a
matching `IPlayFab{Area}Api` interface under `Generated/Interfaces/`, and the classes
inherit their documentation from it, so every method carries PlayFab's own summary,
example, and docs link.

These interfaces are **not** the identically named ones in
`CommunityFabs.NET.Common`. Those return a result wrapper and take an extra-headers
dictionary, which are the two things this API moves away from, so the names overlap
without either implementing the other.

Two behaviours worth knowing about the generated code:

- Login and register requests declare `TitleId` as a `required` member, so it has to be
  set on the request even though the options carry it too.
- A login response's `EntityToken` is nullable, and the generated write-back uses null
  conditionals, so a response that omits it does not throw.

`ValidateEntityToken` uses the entity token the area's client holds, and nothing else.

## 9. Versioning

The package is versioned on its own schedule, so the number describes this client rather than a
PlayFab release: `2.0.0` is the first release of this API, and a patch digit means a change to
the client. Ingesting a change to PlayFab's API definitions bumps the patch by itself, so an
upstream change is a release without anyone having to pick a number. A change that is ours rather
than PlayFab's is released by editing the recorded number in `Directory.Build.props`: the
generator carries it forward untouched until the recorded upstream fingerprint moves. Only the
legacy packages take `--legacy-offset`, which exists to force their re-release.

The PlayFab build number a release was generated from travels as build metadata
(`2.0.0+playfab-261204`), spelled the same way the header spells it, so any release can be traced
back to the definitions behind it. That is metadata rather than part of the package version
because NuGet disregards build metadata when comparing versions, and a version a feed cannot tell
apart from its predecessor is a version that cannot be pushed.

Requests identify themselves with `X-PlayFabSDK: CommunityFabs.NET-2.0.0+playfab-261204`, the
same value as `ClientInfo.SdkVersionString`. It rides in PlayFab's own header because that is the
only header their CORS allow-list permits: they answer a preflight with a fixed list, so a header
of our own would block the call in a browser or in Unity WebGL even though the preflight itself
returns 200. The prefix names this library rather than claiming to be PlayFab's C# SDK at a
version they never released, and the number after `playfab-` is their build number — the only
segment of their version that identifies the API definitions behind a release.

The older packages are unaffected: they still send `CSharpSDK-<PlayFab version>` and carry
PlayFab's number, as they always have.

## 10. Acknowledgements

- The PlayFab team
- The [CommunityFabs](https://github.com/community-fabs) team

## 11. Copyright and Licensing Information:

Apache License --
Version 2.0, January 2004
http://www.apache.org/licenses/

Full details available within the LICENSE file.
