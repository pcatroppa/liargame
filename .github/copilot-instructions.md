# Copilot instructions

## Prerequisites and commands

- This solution targets .NET 10 (`net10.0`). Install the 10.0 SDK; local validation fails on an older SDK before compilation starts.
- Restore and build the full solution:
  ```powershell
  dotnet restore Liargame.sln
  dotnet build Liargame.sln --configuration Release
  ```
- Run the API:
  ```powershell
  dotnet run --project LiarGame.Api
  ```
  It uses `http://localhost:5090` and exposes Swagger at `/swagger`.
- Run the Blazor web app in a second terminal:
  ```powershell
  dotnet run --project LiarGame.Web
  ```
  It uses `http://localhost:5265`. `LiarGame.Web/appsettings.json` sets `ApiBaseUrl` to `http://localhost:5090/`; keep both processes running for full functionality.
- Run all backend API tests:
  ```powershell
  dotnet test LiarGame.Api.Tests/LiarGame.Api.Tests.csproj --configuration Release
  ```
- Run one test class or test method with xUnit filters:
  ```powershell
  dotnet test LiarGame.Api.Tests/LiarGame.Api.Tests.csproj --filter "FullyQualifiedName~GameServiceTests"
  dotnet test LiarGame.Api.Tests/LiarGame.Api.Tests.csproj --filter "FullyQualifiedName~GameServiceTests.CastVote_CatchesLiarWhenAllPlayersVoteForLiar"
  ```
- The workflow runs `dotnet test Liargame.sln --configuration Release`.
- No separate formatter or linter configuration is present. Release build and publish are the relevant CI checks.
- Publish the Linux deployment artifacts with the same shape used in CI:
  ```powershell
  dotnet publish LiarGame.Api/LiarGame.Api.csproj --configuration Release --runtime linux-x64 --self-contained true --output publish/api
  dotnet publish LiarGame.Web/LiarGame.Web.csproj --configuration Release --runtime linux-x64 --self-contained true --output publish/web
  ```

## Architecture

- `Liargame.sln` contains two ASP.NET Core projects:
  - `LiarGame.Api` is the stateful game and room API. Controllers delegate room lookup and game operations to singleton in-memory services.
  - `LiarGame.Web` is an interactive-server Blazor app. It communicates with the API only through `GameApiClient`; UI state is mostly concentrated in `Components/Pages/Home.razor`.
- `Program.cs` in the API registers `GameWordCatalog` and `GameRoomManager` as singletons. `Program.cs` in the web app registers `GameApiClient` as an HTTP client and reads `ApiBaseUrl` from configuration.
- `GameRoomManager` normalizes room codes, owns the room dictionary, expires idle rooms after 24 hours, and creates one `GameService` per room.
- `GameService` owns a room's players and complete round/voting state. It is guarded by a lock for all state transitions and removes inactive players after 15 minutes.
- `GameWordCatalog` owns the shared starter/custom word catalog. Changes through the API reset whenever the API process restarts, as do all rooms.
- The API routes are centered on `api/rooms/{roomCode}/game` for game operations and `api/rooms/{roomCode}/players` for join/create. `api/words` lists and adds words.
- The web app polls the game snapshot every 2 seconds and sends heartbeats every 30 seconds. Browser JavaScript in `wwwroot/liargame.js` persists a device ID and player session between reloads.
- Production is loopback-only: systemd serves API port 5090 and web port 5080 on `127.0.0.1`; Caddy terminates HTTPS and reverse-proxies the public host to the web process. Deployment scripts and artifacts live in `ops/`, and `.github/workflows/deploy.yml` publishes and deploys through Google Cloud IAP.

## Repository conventions

- Room codes are trimmed, uppercased, limited to 32 ASCII letters/digits, and used as case-insensitive keys.
- Player/device identity is enforced by a 32-character GUID string for the browser device ID and a random opaque token for the joined player. The API returns a conflict response for domain rule failures; `GameRuleException` is the shared domain-validation mechanism.
- State-changing game operations receive a token in the request body and return `GameSnapshot` or a specific result DTO. Preserve this pattern instead of passing player identity in query parameters or trusting a player name alone.
- `GameService` methods hold `_gate` and call helpers that assume the lock is held. Keep new state mutations inside that lock and inspect `GetEligiblePlayers`, vote thresholds, eliminated players, and inactivity removal together when changing round logic.
- Majority checks use a strict majority (`eligiblePlayerCount / 2 + 1`). Voting rules distinguish word-skipping before player voting from round voting, and a tie clears the vote without expelling a player.
- The word catalog validates length and normalized hint content. Custom hints must not contain the word, and starter clues are validated at catalog initialization.
- Use immutable records/DTOs for API and cross-project payload shapes. API response records are mirrored in `LiarGame.Web/GameApiClient.cs`; update both sides when changing a payload contract.
- Keep API mutations in controllers thin: normalize rule failures through `GameRuleException` and conflict responses. Client-facing HTTP errors are parsed into `HttpRequestException` by `GameApiClient`.
- The main Razor page uses interactive-server rendering and JavaScript interop for browser storage and clipboard operations. Session and assignment state should account for the 2-second polling loop, 30-second heartbeat, and round-end/expired-session transitions.
- Production environment assumptions are documented in `README.md`, including the required GitHub production variables and IAP/Workload Identity setup. Caddy and systemd configuration are intentionally loopback-only and should remain that way.
