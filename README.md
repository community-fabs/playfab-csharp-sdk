# Unofficial PlayFab C# SDK

## 1. Overview

Unofficial C# SDK for PlayFab

> ⚠️ This SDK is auto-generated using the same resources the PlayFab team uses, but is not officially endorsed or supported by them in any way, shape, or form.

## 2. Packages

This repo contains the code for the following public packages (available via NuGet):

- `CommunityFabs.NET` - the client API. Configuration is an immutable options object owned
  by the client, area APIs are built from it, and a failed call throws. Targets
  `netstandard2.0` and `net8.0`. See [its readme](CommunityFabs.NET/README.md).
- `CommunityFabs.NET.Common` - models, interfaces, and common utilities. Has no dependencies
  at all and targets `netstandard2.0`, so it reaches the widest set of runtimes.
  See [its readme](CommunityFabs.NET.Common/README.md).
- `CommunityFabs.NET.Functions` - utilities for using PlayFab in Azure Functions
- `CommunityFabs.NET.Instance` - the "Instance APIs", similar to what's provided via the
  official PlayFab package. Superseded by `CommunityFabs.NET`.

## 3. Features

- One client object holds the configuration, so two titles in one process can have
  different settings and nothing can change them mid-flight
- Calls return their result type directly, or throw `PlayFabApiException` carrying the
  PlayFab error code, the HTTP status, and the request id
- [Middleware](https://community-fabs.github.io/sdks/dotnet/middleware)
  wraps every call with PlayFab's own vocabulary, which is how logging, retries, and
  extra headers get added; the transport itself is replaceable
- The SDK generator itself was rewritten using Razor views (.cshtml) for templating
- Models are compatible with `System.Text.Json` serialization, and use no attributes, so
  any serializer works
- The client package is trim and Native AOT compatible: area clients are created without
  reflection, and JSON metadata is generated per area, so an application carries the areas
  it calls rather than all nineteen
- .NET 8 Isolated Workers are supported

## 4. Development

The generated code is committed, so a build needs nothing beyond the .NET SDK. Regenerate
it with:

```
dotnet run --project ./CommunityFabs.NET.Generator/CommunityFabs.NET.Generator.csproj -- --out=.
```

The client package has unit tests under `CommunityFabs.NET.Tests`, which run against a fake
HTTP handler rather than a live title:

```
dotnet test CommunityFabs.NET.Tests/CommunityFabs.NET.Tests.csproj
```

## 5. Acknowledgements

- The PlayFab team
- The [CommunityFabs](https://github.com/community-fabs) team

## 6. Copyright and Licensing Information:

Apache License --
Version 2.0, January 2004
http://www.apache.org/licenses/

Full details available within the LICENSE file.
