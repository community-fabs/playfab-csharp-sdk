# Unofficial PlayFab C# SDK — Instance

## 1. Overview

Unofficial C# API classes for PlayFab, one per API area, following the same shape
as the official SDK. Each class holds its own settings and authentication
context rather than relying on process-wide state, so a single process can talk
to more than one title.

> ⚠️ These classes are auto-generated using the same resources the PlayFab team uses, but are not officially endorsed or supported by them in any way, shape, or form.

## 2. Target framework

`net8.0`, depending on `CommunityFabs.NET.Common` for its models. Serialisation
uses the in-box `System.Text.Json`.

## 3. Usage

```csharp
using CommunityFabs.NET.Common;
using CommunityFabs.NET.Common.Models;
using CommunityFabs.NET.Common.Models.Client;
using CommunityFabs.NET.Instance;

var api = new PlayFabClientInstanceApi(new PlayFabApiSettings
{
    TitleId = "ABCDEF",
    DeveloperSecretKey = "secret",
});

var login = await api.LoginWithCustomIDAsync(new LoginWithCustomIDRequest
{
    TitleId = "ABCDEF",
    CustomId = "player-one",
    CreateAccount = true,
});

if (login.Result is null)
{
    Console.WriteLine($"{login.Error!.Error}: {login.Error.ErrorMessage}");
}
else
{
    Console.WriteLine(login.Result.PlayFabId);
}
```

Methods return `PlayFabResult<T>`, which carries either a `Result` or an `Error`
of type `PlayFabError`.

## 4. Bringing your own HTTP client

Every API class takes an optional `HttpClient`, which is the supported way to add
resilience, proxying, or platform-specific handlers:

```csharp
var api = new PlayFabMultiplayerInstanceApi(settings, authContext, httpClient: myPollyClient);
```

`settings` is a `PlayFabApiSettings` and `authContext` a `PlayFabAuthenticationContext`.

Passing your own client also lets callers on .NET Framework substitute a
`WinHttpHandler` for HTTP/2 and modern TLS, which the default handler does not
provide.

## 5. Acknowledgements

- The PlayFab team
- The [CommunityFabs](https://github.com/community-fabs) team

## 6. Copyright and Licensing Information:

Apache License --
Version 2.0, January 2004
http://www.apache.org/licenses/

Full details available within the LICENSE file.
