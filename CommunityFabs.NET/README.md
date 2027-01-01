# Unofficial PlayFab C# SDK

## 1. Overview

The PlayFab client API for .NET. One object holds your configuration, area APIs come
off it, and a call returns its result or throws.

It is written against the same generated models as
[`CommunityFabs.NET.Instance`](https://www.nuget.org/packages/CommunityFabs.NET.Instance),
so the request and response types are identical between the two packages. The
differences are the parts that were chosen rather than inherited:

| | `Instance` | this package |
| --- | --- | --- |
| Configuration | `PlayFabSettings.staticSettings`, process-global and mutable | `PlayFabClientOptions`, immutable and per-client |
| Failure | every call returns `PlayFabResult<T>` and the caller branches | throws `PlayFabApiException` |
| Cross-cutting work | none available | middleware that sees PlayFab concepts |
| Frameworks | `net8.0` | `netstandard2.0` and `net8.0` |

`Instance` stays supported and the two can be installed together. This package is
additive; it is not a rename.

> ⚠️ These classes are auto-generated using the same resources the PlayFab team uses, but are not officially endorsed or supported by them in any way, shape, or form.

## 2. Target frameworks

`netstandard2.0` and `net8.0`.

The legacy leg carries `System.Text.Json` and its shims
(`Microsoft.Bcl.AsyncInterfaces`, `System.Buffers`, `System.Memory`,
`System.Numerics.Vectors`, `System.Runtime.CompilerServices.Unsafe`,
`System.Text.Encodings.Web`, `System.Threading.Tasks.Extensions` and
`Microsoft.NETCore.Platforms`). A `net8.0` consumer binds the other asset and
inherits none of that.

## 3. Usage

```csharp
using CommunityFabs.NET;

var client = new PlayFabApiClient(new PlayFabClientOptions
{
    TitleId = "ABCDEF",
    DeveloperSecretKey = "secret",
    // GetLanguageList is an entity call, so it needs a token. Until the Authentication
    // area is generated, supply one from your title server.
    AuthContext = new PlayFabAuthContext(entityToken: "AAE2ABCD..."),
});
```

There is no `Build()` step. The `With*` methods configure the client you already
constructed, and the pipeline is assembled when the first call needs it.

Then call an area:

```csharp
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
the difference can still test for it.

## 4. Middleware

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

Register them on the client. Stages are onion-ordered, outermost first, the same way
round as the middleware in the [CommunityFabs JavaScript
SDK](https://community-fabs.github.io/sdks/js/middleware):

```csharp
var client = new PlayFabApiClient(options)
    .WithMiddleware(new LoggingMiddleware())
    .WithMiddleware(new HeaderMiddleware("X-Correlation", "trace-42"));
```

### Headers

`context.Headers` is the only place headers come from, which is what replaces the
`extraHeaders` dictionary that every `Instance` method signature carried:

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

`WithMiddleware<T>()` constructs with a parameterless constructor, so it only fits
stateless stages. Anything configurable takes an instance — a retry stage has to
carry its retry count with it.

The built-in stages that attach the credential and the `X-PlayFabSDK` header sit
*inside* your own, which is what lets a retry stage pick up a session ticket that a
concurrent login refreshed. Headers the built-ins add are visible on
`context.Headers` after you await `next`, so a logging stage can still report them.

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

The five credentials are stored as one immutable snapshot behind a single field, so
a reader never sees a new entity token next to an old entity id — which the older
`PlayFabAuthenticationContext`, with five independent setters, does allow.

## 6. Bringing your own HTTP client

```csharp
var client = new PlayFabApiClient(options).WithHttpClient(myPollyClient);
```

This is how Polly policies, proxies, or platform-specific handlers get in. On .NET
Framework it is also how a caller substitutes a `WinHttpHandler` for HTTP/2 and
modern TLS.

The client is never disposed here, because it was not created here. That is also why
`PlayFabApiClient` is not `IDisposable`: disposing an `HttpClient` mid-call is the
classic way to lose a socket.

## 7. Areas

All 19 areas are generated into `Generated/`, matching `Instance` method for method:
845 of them. Each has a matching `IPlayFab@(Area)Api` interface under
`Generated/Interfaces/`, and the classes inherit their documentation from it, so every
method carries PlayFab's own summary, example, and docs link.

The interfaces here are **not** the `IPlayFab@(Area)Api` interfaces in
`CommunityFabs.NET.Common`. Those return `PlayFabResult<T>` and take an `extraHeaders`
dictionary, which are the two things this package moved away from, so the names overlap
without either implementing the other.

Two deliberate differences from `Instance`'s generated code:

- Login and register requests declare `TitleId` as a `required` member, so it has to be
  set on the request even though it is also in the options. `Instance` fills it in from
  settings, but a required member must be initialised at construction anyway, so that
  fill-in could never have done anything.
- A login response's `EntityToken` is nullable, and the generated write-back uses null
  conditionals. `Instance` dereferences it directly, which throws when PlayFab omits it.

`ValidateEntityToken` uses the area's entity token. `Instance` falls back to the
process-wide `PlayFabSettings.staticPlayer` there, which this package has no equivalent
of by design.

## 8. Acknowledgements

- The PlayFab team
- The [CommunityFabs](https://github.com/community-fabs) team

## 9. Copyright and Licensing Information:

Apache License --
Version 2.0, January 2004
http://www.apache.org/licenses/

Full details available within the LICENSE file.
