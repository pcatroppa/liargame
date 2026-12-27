# Liar Game

A small .NET 10 Blazor app and ASP.NET Core API for playing Liar Game (Imposter). Everyone joins the same in-memory game, the captain starts a round, and the API randomly chooses a word and one liar. Players reveal their own assignment one at a time.

Before the first player vote, a strict majority of eligible players can skip the word without changing the liar. During a round, a strict majority of eligible players can call a vote. Each eligible player gets one private ballot (self-votes are allowed). A tie expels nobody; an innocent player voted out spectates until the next round, and the remaining players can vote again. If the liar gets the most votes, or fewer than three eligible players remain, the round ends and the liar and word are revealed.

## Run locally

Start the API:

```powershell
dotnet run --project LiarGame.Api
```

Start the Blazor app in another terminal:

```powershell
dotnet run --project LiarGame.Web
```

Open the web URL printed by the frontend. The API Swagger UI is at <http://localhost:5090/swagger>. The frontend expects the API at `http://localhost:5090/`; change `ApiBaseUrl` in `LiarGame.Web/appsettings.json` if needed.

Use `POST /api/words` in Swagger to add a word, category, and broad hint shown to the liar if they go first. `GET /api/words` lists word/category pairs without exposing hints:

```json
{
  "word": "Pineapple",
  "category": "Food",
  "hint": "tropical"
}
```

The player roster, rounds, and word list are held in memory and reset when the API restarts.

Players can use **Leave game** to remove themselves immediately. Players who stop sending heartbeats are removed after 15 minutes; if someone leaves or times out during a round, that round ends so remaining assignments stay valid.

The app saves a random device ID and player name in browser storage, so a new tab or browser session in the same browser profile reconnects to the existing player instead of adding another seat. Different browsers or browser profiles on the same physical device have separate IDs.
