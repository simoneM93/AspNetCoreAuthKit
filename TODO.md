# TODO

Vincolo per ogni voce: **nessuna rottura di API o di comportamento esistente**. Ogni bug va chiuso con un test che fallisce prima della correzione.

## 1.1.0

Release unica, sul branch `release/1.1.0`.

### Bug critici

- [x] **Policy sui ruoli sempre 403 con JWT**: il middleware rinomina `role` in `ClaimTypes.Role`, ma `AdminOnly` e `[RequireClaim("role", ...)]` cercano `role`.
  - Accettare sia il nome breve sia quello rinominato in `CommonPolicies` e `DynamicClaimPolicyProvider`
  - Non disattivare la rinomina di default (romperebbe `ClaimTypes.NameIdentifier` e `[Authorize(Roles = ...)]`)
  - Test end-to-end con `TestServer` e un token reale
- [x] **Refresh token riutilizzabile in parallelo**: in `RefreshTokenService.RefreshAsync` lettura e revoca non sono atomiche.
  - Aggiungere `TryConsumeAsync` a `IRefreshTokenStore` con implementazione predefinita
  - Implementarlo in modo atomico in `InMemoryRefreshTokenStore`, rendendo atomiche anche `RevokeAsync` e `RevokeAllAsync`
  - Documentare nel README che gli store personalizzati devono implementarlo per essere protetti
  - Test con richieste concorrenti: una sola deve riuscire
- [x] **Errore 500 con access token malformato**: in `JwtTokenService.ValidateTokenIgnoreExpiry` catturare anche `ArgumentException`, come in `ValidateToken`.
- [x] **`aud` duplicato a ogni refresh**: escludere `aud` e `iss` dai claim copiati in `RefreshAsync`.

### Altri bug

- [x] `AddSimpleJwtBearer`: usare `options.ClockSkew` invece dei 30 secondi fissi
- [x] `ApiKeyOrJwt`: includere solo gli schemi registrati (oggi va in eccezione con il solo modulo API Key)
- [x] `[RequireClaim("dept")]` senza valori: richiedere solo la presenza del claim (oggi sempre 403)
- [x] `RequireClaim`: escape di `,` nei valori e di `__` nel tipo di claim
  - `"a,b"` continua ad accettare anche `a` o `b` per compatibilità; valutare la rimozione nella 2.0

### CI

- [x] Eseguire i test in `publish.yml` prima della pubblicazione
- [x] Installare nel workflow gli SDK/runtime di tutti i target (oggi solo 9.0.x)
- [x] Aggiungere un workflow di build e test per le pull request

### Funzionalità e sicurezza

- [x] Opzione `MapInboundClaims` in `JwtAuthOptions` (default: comportamento attuale)
- [x] Validare all'avvio la lunghezza di `SecretKey` in base all'algoritmo, rifiutando solo le chiavi che oggi falliscono già alla generazione del token
- [x] Pulizia periodica dei token scaduti in `InMemoryRefreshTokenStore`
- [x] Opzione per non inserire la API key in chiaro nei claim (default: comportamento attuale)
- [x] Confronto delle API key a tempo costante con `CryptographicOperations.FixedTimeEquals`

### Framework e dipendenze

- [x] Aggiungere il target `net11.0`, mantenendo `net8.0`, `net9.0` e `net10.0`
- [x] `Microsoft.AspNetCore.Authentication.JwtBearer`: una versione per target (8.0.34, 9.0.23, 10.0.16, 11.0.x)
- [x] `System.IdentityModel.Tokens.Jwt`: da 8.17.0 a 8.25.0
- [x] `Microsoft.IdentityModel.Protocols.OpenIdConnect` allineato alla stessa versione (era 7.1.2)
- [x] Eseguire i test su tutti i target
- [x] Aggiornare i pacchetti di test
- [x] FluentAssertions riportato alla 7.2.2 (Apache 2.0): la 8 è a pagamento per uso commerciale

### Pacchetto

- [x] Portare la versione a 1.1.0 nel `.csproj`
- [x] Ricavare la versione dal tag git
- [x] Documentazione XML per IntelliSense
- [x] SourceLink e pacchetto dei simboli (`snupkg`)
- [x] `EnablePackageValidation` con la 1.0.0 come riferimento

## 2.0

- [ ] `[RequireClaim("dept", "a,b")]`: valutare di accettare solo il valore letterale

## A ogni release

- [ ] Aggiornare `CHANGELOG.md` e `README.md`
- [ ] Test verdi su tutti i target
- [ ] Dopo la pubblicazione, aggiornare `PackageValidationBaselineVersion`
