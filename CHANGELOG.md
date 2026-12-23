# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [Unreleased]

---

## [1.1.0] - 2026-12-23

### Added
- `IRefreshTokenStore.TryConsumeAsync` — revokes a refresh token only if it is still valid. It has a default implementation, so existing custom stores keep compiling and working; override it with an atomic operation to be protected against concurrent reuse

- .NET 11 target. .NET 8, 9 and 10 are still supported
- `JwtAuthOptions.MapInboundClaims` — set it to `false` to keep the original JWT claim names. Default `true`, as before
- `ApiKeyOptions.IncludeKeyInClaims` — set it to `false` to keep the API key out of the user claims. Default `true`, as before
- XML documentation for IntelliSense, SourceLink and symbol package

### Changed
- `SecretKey` too short for the algorithm (32 bytes for HS256, 48 for HS384, 64 for HS512) is now rejected at startup instead of failing at the first token. `AddSimpleJwtBearer` validates the key at startup too
- `JwtBearer` now follows the target framework version; `System.IdentityModel.Tokens.Jwt` updated to 8.25.0, with `Microsoft.IdentityModel.Protocols.OpenIdConnect` aligned to the same version
- Static API keys are compared in constant time
- `InMemoryRefreshTokenStore` periodically removes expired tokens

### Fixed
- `AdminOnly` and `[RequireClaim("role", ...)]` always returned 403 with JWT, because the bearer handler maps `role` to `ClaimTypes.Role`. Policies now accept both the short and the mapped claim type; claim mapping itself is unchanged
- The same refresh token could be used more than once by concurrent requests. `InMemoryRefreshTokenStore` now consumes tokens atomically
- `ValidateTokenIgnoreExpiry` now returns `null` for malformed tokens instead of throwing, so `RefreshAsync` throws `RefreshTokenException` as documented
- The configured audience was duplicated in the access token at every refresh
- `AddSimpleJwtBearer` ignored `JwtAuthOptions.ClockSkew` and always used 30 seconds
- `ApiKeyOrJwt` threw when only one of the two schemes was registered. It now uses the registered ones
- `[RequireClaim("dept")]` without values always returned 403. It now requires the claim to be present, with any value
- `[RequireClaim]` now supports claim types containing `__` and values containing commas. A value such as `"a,b"` still accepts `a` or `b` as in 1.0.0, and now also the literal `a,b`

### CI
- Tests run on all target frameworks, on every pull request and before publishing to NuGet
- The package version comes from the git tag, and the public API is checked against 1.0.0

---

## [1.0.0] - 2026-03-27

### Added
- `IJwtTokenService` interface with `GenerateToken`, `ValidateToken`, `ValidateTokenIgnoreExpiry`, `GenerateRefreshToken`
- `JwtTokenService` — implementation with cryptographically secure token generation via `RandomNumberGenerator`
- `JwtAuthOptions` — configurable `SecretKey`, `Issuer`, `Audience`, `AccessTokenExpiry`, `RefreshTokenExpiry`, `Algorithm`, `ClockSkew`
- `TokenRequest` record with `Subject`, `Claims`, and per-token `ExpiresIn` override
- `TokenResult` record with `AccessToken`, `RefreshToken`, `ExpiresAt`
- `AddSimpleJwtBearer(Action<JwtAuthOptions>)` extension method
- `InboundClaimTypeMap` cleared to preserve original JWT claim names (`sub`, `role`, etc.) without WS-Federation mapping
- `ClockSkew` exposed as configurable option (default: 30 seconds)
- `SecretKey` validated at startup via `ValidateOnStart` — fails fast with a clear error if missing
- `ApiKeyAuthHandler` — native `IAuthenticationHandler` implementation for API Key scheme
- `ApiKeyOptions` — configurable `HeaderName`, `QueryParamName`, `ValidKeys`, `ValidateKeyAsync`
- Support for both header-based and query string-based API Key extraction
- Custom async validator delegate (`Func<string, Task<bool>>`) for database or external lookups
- `AddApiKeyAuthentication(Action<ApiKeyOptions>)` extension method
- `RequireClaimAttribute` — declarative claim-based authorization without manual policy registration
- `DynamicClaimPolicyProvider` — builds `[RequireClaim]` policies dynamically at runtime via `IAuthorizationPolicyProvider`
- `CommonPolicies` — built-in named policies: `AuthenticatedUser`, `AdminOnly`, `ApiKeyOrJwt`
- `AuthKitAuthorizationOptions` — configurable `RoleClaimType`, `AdminRoleValue`, `JwtScheme`, `ApiKeyScheme`
- Multi-scheme policy (`ApiKeyOrJwt`) auto-registered when both JWT and API Key modules are active
- `IRefreshTokenStore` — abstraction for refresh token persistence
- `InMemoryRefreshTokenStore` — thread-safe default implementation via `ConcurrentDictionary`
- `RefreshTokenEntry` record with `Subject`, `ExpiresAt`, `IsRevoked`, `CreatedAt`, `Metadata`
- `IRefreshTokenService` / `RefreshTokenService` — `RefreshAsync` with token rotation, `RevokeAsync`, `RevokeAllAsync`
- `RefreshTokenException` — typed exception for invalid, expired or revoked refresh tokens
- `AddRefreshTokens(Action<RefreshTokenStoreOptions>?)` extension method with opt-in custom store via `RefreshTokenStoreOptions.CustomStore`
- `AddAuthKit(Action<AuthKitOptions>)` — single fluent entry point that orchestrates all modules
- `AuthKitOptions` — master builder with `UseJwt`, `UseApiKey`, `UseAuthorization`, `UseRefreshTokens` (all opt-in)
- `AuthKitDefaults` — centralized constants for scheme names, claim types, header names and policy names
- `PackageLicenseExpression` added to `.csproj`
- Unit test suite (`AspNetCoreAuthKit.Tests`) — 26 tests covering JWT generation/validation, API Key integration via `TestServer`, refresh token store, refresh flow with token rotation, and dynamic claim policy provider
- MIT license

### Fixed
- Null checks added to `JwtTokenService` and `RefreshTokenService` constructors
- `catch` block in `ValidateToken` and `ValidateTokenIgnoreExpiry` narrowed to `SecurityTokenException` — previously swallowed all exceptions including configuration errors
- `notBefore` in `GenerateToken` simplified to always use `DateTime.UtcNow` — previous logic could produce already-expired tokens
- Unused `using` directives removed from `ApiKeyOptions.cs`

---

[Unreleased]: https://github.com/simoneM93/AspNetCoreAuthKit/compare/v1.1.0...HEAD
[1.1.0]: https://github.com/simoneM93/AspNetCoreAuthKit/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/simoneM93/AspNetCoreAuthKit/releases/tag/v1.0.0
