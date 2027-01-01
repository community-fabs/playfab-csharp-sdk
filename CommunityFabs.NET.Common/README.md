# Unofficial PlayFab C# SDK — Common

## 1. Overview

Unofficial models, interfaces, and shared types for the PlayFab HTTP API.

This package contains no HTTP transport and no serializer. It is contracts only,
which is why it depends on nothing at all and can be referenced from the widest
possible set of runtimes.

> ⚠️ These types are auto-generated using the same resources the PlayFab team uses, but are not officially endorsed or supported by them in any way, shape, or form.

## 2. Target framework

`netstandard2.0`, with **no package dependencies**. Referenceable from .NET
Framework 4.6.1+, .NET Core 2.0+, .NET 5 through .NET 10, Unity 2018.1+, Mono,
and Xamarin.

## 3. What's inside

- Request and response models for every PlayFab API area
- `IPlayFab*Api` interfaces, so you can mock the API surface without the transport
- `PlayFabError`, `PlayFabErrorCode`, `PlayFabException`, and `PlayFabResult<T>`
- `PlayFabApiSettings`, `PlayFabSettings`, and `PlayFabAuthenticationContext`

Property names match the PlayFab wire format by convention; no `[JsonPropertyName]`
attributes are used, so the models work with any serializer, not just
`System.Text.Json`.

## 4. Related packages

- `CommunityFabs.NET` — the client API: immutable options, middleware, typed results
- `CommunityFabs.NET.Instance` — ready-to-use API classes, including the HTTP transport
- `CommunityFabs.NET.Functions` — helpers for using PlayFab from Azure Functions

## 5. Acknowledgements

- The PlayFab team
- The [CommunityFabs](https://github.com/community-fabs) team

## 6. Copyright and Licensing Information:

Apache License --
Version 2.0, January 2004
http://www.apache.org/licenses/

Full details available within the LICENSE file.
