<p align="center">
    <img src="logo_icon.png" width="300" height="300" />
</p>

[![GitHub release (latest by date including pre-releases)](https://img.shields.io/github/v/release/BigBang1112/maniaapi-net?include_prereleases&style=for-the-badge&logo=github)](https://github.com/BigBang1112/maniaapi-net/releases)
[![GitHub last commit (branch)](https://img.shields.io/github/last-commit/bigbang1112/maniaapi-net/main?style=for-the-badge&logo=github)](#)

A wrapper for these web APIs:

- [Nadeo API](https://webservices.openplanet.dev/) (official TM2020 ingame API)
- [Trackmania web API](https://doc.trackmania.com/web/web-services/)
- [ManiaPlanet web API](https://doc.maniaplanet.com/web-services)
- [ManiaPlanet Channel Record API](https://records.prod.live.maniaplanet.com/) (channel map leaderboards)
- [ManiaPlanet Channel Feedback API](https://feedback.prod.live.maniaplanet.com/) (channel map feedback totals)
- [Trackmania.io](https://openplanet.dev/tmio/api)
- [Trackmania Web Services](http://developers.trackmania.com/webservices/) (old TMF web API)
- [Trackmania Exchange](https://api2.mania.exchange/), including Item Exchange
- [UnitedLadder](https://ul.unitedascenders.xyz/)
- [Dedimania](http://dedimania.net/) (records of TMF and TM2 servers)
- Master server APIs using XML (for TMF, TMT, and ManiaPlanet)
- GBXRemote protocol using XML-RPC (for TMF, ManiaPlanet, and TM2020)

This set of libraries was made to be very easy and straightforward to use, but also easily mocked, so that it can be integrated into the real world in no time.

### Packages

Anything you can imagine!

- [ManiaAPI.NadeoAPI](#maniaapinadeoapi)
- [ManiaAPI.NadeoAPI.Extensions.Hosting](#maniaapinadeoapiextensionshosting)
- [ManiaAPI.NadeoAPI.Extensions.Gbx](#maniaapinadeoapiextensionsgbx)
- [ManiaAPI.TrackmaniaAPI](#maniaapitrackmaniaapi)
- [ManiaAPI.TrackmaniaAPI.Extensions.Hosting](#maniaapitrackmaniaapiextensionshosting)
- [ManiaAPI.ManiaPlanetAPI](#maniaapimaniaplanetapi)
- [ManiaAPI.ManiaPlanetAPI.Extensions.Hosting](#maniaapimaniaplanetapiextensionshosting)
- [ManiaAPI.TrackmaniaIO](#maniaapitrackmaniaio)
- [ManiaAPI.TrackmaniaWS](#maniaapitrackmaniaws)
- [ManiaAPI.TrackmaniaWS.Extensions.Hosting](#maniaapitrackmaniawsextensionshosting)
- [ManiaAPI.TMX](#maniaapitmx)
- [ManiaAPI.TMX.Extensions.Hosting](#maniaapitmxextensionshosting)
- [ManiaAPI.TMX.Extensions.Gbx](#maniaapitmxextensionsgbx)
- [ManiaAPI.MasterServer](#maniaapimasterserver)
- [ManiaAPI.MasterServer.Extensions.Hosting](#maniaapimasterserverextensionshosting)
- [ManiaAPI.GBXRemote](#maniaapigbxremote)
- [ManiaAPI.UnitedLadder](#maniaapiunitedladder)
- [ManiaAPI.Dedimania](#maniaapidedimania)

### Samples

- [WebAppMasterServerExample](Samples/WebAppMasterServerExample) - Blazor Server web application that demonstrates the use of the ManiaAPI.MasterServer API, currently only TMTurbo.
- [WebAppTmxExample](Samples/WebAppTmxExample) - Blazor Server web application that demonstrates the use of the ManiaAPI.TMX API.
- [WebAppAuthorizationExample](Samples/WebAppAuthorizationExample) - Simple ASP.NET Core web application to show how to conveniently use the OAuth2 from `ManiaAPI.TrackmaniaAPI.Extensions.Hosting` and `ManiaAPI.ManiaPlanetAPI.Extensions.Hosting`.

See the [Samples](Samples) folder for more.

### MCP server

[ManiaAPI.MCP](Src/ManiaAPI.MCP) lets AI assistants use ManiaAPI libraries effectively. Install it with `dotnet tool install -g ManiaAPI.MCP` and see [how to connect it](Src/ManiaAPI.MCP/README.md).

## ManiaAPI.NadeoAPI

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.NadeoAPI?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.NadeoAPI/)

Wraps the official Nadeo API used in the latest Trackmania (2020). **This API requires authorization.**

After initial authentication, the connectivity is managed by the library, so you don't have to worry about refreshing the token.

The game provides 3 domains, and they are split into 3 separate services:

- `NadeoServices` for the core functionality
- `NadeoLiveServices` for leaderboards, clubs, and other live content
- `NadeoMeetServices` for getting the current Cup of the Day

### Features

For `NadeoServices`:

- Get map records
- Get account records
- Get player zones
- Get API routes
- Get all available zones
- Get player club tags
- Get map info
- Get player trophy history and summary
- Get the current trophy configuration
- Get, add, and remove favorite maps
- Get and set map votes
- Get submitted maps
- Get favorited skins

For `NadeoLiveServices`:

- **Edit club campaigns**
- **Edit club activities**
- Get map info
- Get map leaderboards
- Get leaderboard positions by time
- Get map medal records
- Get seasonal campaigns
- Get weekly shorts and grands
- Get Learn campaigns
- Get TOTDs
- Get club campaigns
- Get club info
- Get club members
- Get club activities
- Get club rooms
- Get player season rankings
- Get active advertisements
- Join daily channel (COTD)
- Get dedicated server accounts
- Get cup of the week campaigns
- Get campaign and club leaderboards/rankings
- Get player records across multiple maps
- Get surrounding leaderboard records
- Get player trophy rankings
- Get, add, and remove favorite maps
- Get uploaded maps
- Create, edit, and delete clubs, campaigns, rooms, news, rankings, and map reviews
- Manage club members, VIPs, and upload activities
- Get and submit map review activities

For `NadeoMeetServices`:

- Get the current Cup of the Day
- Get various Cups of the Day
- Get competitions, challenges, and their leaderboards/participants/rounds/teams
- Get matches and competition match results
- Matchmaking rankings, progressions, divisions, and heartbeat
- Get Super Royal status and statistics

### Setup for a single service

Make sure you have created your service account [here](https://www.trackmania.com/player/service-account).

```cs
using ManiaAPI.NadeoAPI;

var ns = new NadeoServices("MyApp/1.0 (contact: me@example.com)");

await ns.AuthorizeAsync("service_name", "ls>97jO>e3>>D/Ce");

// Ready to use
var zones = await ns.GetZonesAsync();
```

You can also use a dedicated server authentication. Just be aware it has some limitations.

For other services, just replace `NadeoServices` with `NadeoLiveServices` or `NadeoMeetServices`.

### Setup for multiple services

```cs
using ManiaAPI.NadeoAPI;

var login = "service_name";
var password = "ls>97jO>e3>>D/Ce";

var ns = new NadeoServices("MyApp/1.0 (contact: me@example.com)");
await ns.AuthorizeAsync(login, password);

var nls = new NadeoLiveServices("MyApp/1.0 (contact: me@example.com)");
await nls.AuthorizeAsync(login, password);

// Ready to use combined

// With NadeoLiveServices
var weeklyCampaigns = await nls.GetSeasonalCampaignsAsync(1);
var campaignMap = weeklyCampaigns.CampaignList.First().Playlist.First();
var mapInfo = await nls.GetMapInfoAsync(campaignMap.MapUid);
var mapLeaderboard = await nls.GetTopLeaderboardAsync(campaignMap.MapUid);

// With NadeoServices
var records = await ns.GetMapRecordsAsync(mapLeaderboard.Top.Top.Select(x => x.AccountId), mapInfo.MapId);
```

For DI, consider using the `ManiaAPI.NadeoAPI.Extensions.Hosting` package. It handles the authorization for you without additional startup code.

## ManiaAPI.NadeoAPI.Extensions.Hosting

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.NadeoAPI.Extensions.Hosting?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.NadeoAPI.Extensions.Hosting/)

Provides an efficient way to inject all Nadeo services into your application.

### Setup

Providing `options.Credentials` is optional, but setting it will automatically authorize on the first request and maintain that connection, so you don't have to call `AuthorizeAsync`.

```cs
using ManiaAPI.TrackmaniaAPI.Extensions.Hosting;

builder.Services.AddNadeoAPI(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.Credentials = new NadeoAPICredentials(
        builder.Configuration["NadeoAPI:Login"]!,
        builder.Configuration["NadeoAPI:Password"]!);
});
```

Features this setup brings:
- `NadeoServices`, `NadeoLiveServices`, and `NadeoMeetServices` will be available as transients
- HTTP client will be handled properly
- Credentials will be handled as a singleton

### Resilience

HTTP requests can transiently fail, so it's a good idea to add some retry logic.

Since the setup exposes each service's `IHttpClientBuilder` through `configureNadeoServices`, `configureNadeoLiveServices`, and `configureNadeoMeetServices`, you can add [`Microsoft.Extensions.Http.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience) to automatically retry requests, apply timeouts, and use circuit breakers:

```cs
using ManiaAPI.NadeoAPI.Extensions.Hosting;

builder.Services.AddNadeoAPI(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.Credentials = new NadeoAPICredentials(
        builder.Configuration["NadeoAPI:Login"]!,
        builder.Configuration["NadeoAPI:Password"]!);
},
configureNadeoServices: http => http.AddStandardResilienceHandler(),
configureNadeoLiveServices: http => http.AddStandardResilienceHandler(),
configureNadeoMeetServices: http => http.AddStandardResilienceHandler());
```

## ManiaAPI.NadeoAPI.Extensions.Gbx

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.NadeoAPI.Extensions.Gbx?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.NadeoAPI.Extensions.Gbx/)

Connects `ManiaAPI.NadeoAPI` with [GBX.NET](https://github.com/BigBang1112/gbx-net) features to provide convenient map upload and **map update**.

### Features

- Upload a map
- Update a map

### Example

A simple example to show how you can update a map without having to manually specify the map ID:

```cs
using ManiaAPI.NadeoAPI;
using ManiaAPI.NadeoAPI.Extensions.Gbx;

var ns = new NadeoServices("MyApp/1.0 (contact: me@example.com)");
await ns.AuthorizeAsync("service_name", "ls>97jO>e3>>D/Ce");

// Update the map (no leaderboard lost!)
await ns.UpdateMapAsync("Path/To/Map.Map.Gbx");
```

Map ID is required to update a map, but you don't have to specify it manually. The extension will check the map UID and fetch the map ID from NadeoServices.

You can also pass the `CGameCtnChallenge` instance directly, but it is not recommended as the object is re-serialized and some data might change or corrupt (rarely, but still possible).

## ManiaAPI.TrackmaniaAPI

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TrackmaniaAPI?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TrackmaniaAPI/)

Wraps https://api.trackmania.com/doc (Trackmania web API). **This API requires authorization.**

### Features

- Get display names
- Get account IDs from display names
- Get user's map records
- Get clubs the user is an admin of
- Get, add, and remove user's favorite maps

More will be added in the future.

### Setup

For the list of scopes, see [the API docs](https://api.trackmania.com/doc). Generate your credentials [here](https://api.trackmania.com/manager).

```cs
using ManiaAPI.TrackmaniaAPI;

var tm = new TrackmaniaAPI("MyApp/1.0 (contact: me@example.com)");

await tm.AuthorizeAsync("clientId", "clientSecret", ["clubs", "read_favorite"]);

// Ready to use
```

For DI, consider using the `ManiaAPI.TrackmaniaAPI.Extensions.Hosting` package.

## ManiaAPI.TrackmaniaAPI.Extensions.Hosting

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TrackmaniaAPI.Extensions.Hosting?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TrackmaniaAPI.Extensions.Hosting/)

Provides Trackmania OAuth2 authorization for ASP.NET Core applications and an efficient way to inject `TrackmaniaAPI` into your application.

### Setup `TrackmaniaAPI` injection

`TrackmaniaAPI` will be available as a transient, with a singleton handling of credentials. This will make sure the `HttpClient` beneath is handled properly.

Providing `options.Credentials` is optional, but setting it will automatically authorize on the first request and maintain that connection, so you don't have to call `AuthorizeAsync`.

```cs
using ManiaAPI.TrackmaniaAPI.Extensions.Hosting;

builder.Services.AddTrackmaniaAPI(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.Credentials = new TrackmaniaAPICredentials(
        builder.Configuration["Trackmania:ClientId"]!,
        builder.Configuration["Trackmania:ClientSecret"]!);
});
```

### Setup OAuth2

For the list of scopes, see [the API docs](https://api.trackmania.com/doc). Generate your credentials [here](https://api.trackmania.com/manager). **The redirect URL is the `/signin-trackmania` relative to the web root**, for example: `https://localhost:7864/signin-trackmania`.

```cs
using ManiaAPI.TrackmaniaAPI.Extensions.Hosting;
using ManiaAPI.TrackmaniaAPI.Extensions.Hosting.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie()
    .AddTrackmania(options =>
    {
        options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
        options.ClientId = builder.Configuration["OAuth2:Trackmania:ClientId"]!;
        options.ClientSecret = builder.Configuration["OAuth2:Trackmania:ClientSecret"]!;
        
        options.Scope.Add("clubs");
    });

var app = builder.Build();

app.MapGet("/login", () =>
{
    return TypedResults.Challenge(new() { RedirectUri = "/" }, [TrackmaniaAuthenticationDefaults.AuthenticationScheme]);
});

app.Run();
```

You can inject `TrackmaniaAPI` if you create a special HTTP client handler to provide the token from `HttpContext.GetTokenAsync("access_token")` and use that to get more information from the authorized user. Don't forget to set `SaveTokens = true` in options - see the [sample](Samples/WebAppAuthorizationExample).

### Resilience

HTTP requests can transiently fail, so it's a good idea to add some retry logic.

`AddTrackmaniaAPI` returns an `IHttpClientBuilder`, so you can chain [`Microsoft.Extensions.Http.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience) directly onto it to add retries, timeouts, and circuit breakers:

```cs
using ManiaAPI.TrackmaniaAPI.Extensions.Hosting;

builder.Services.AddTrackmaniaAPI(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.Credentials = new TrackmaniaAPICredentials(
        builder.Configuration["Trackmania:ClientId"]!,
        builder.Configuration["Trackmania:ClientSecret"]!);
})
.AddStandardResilienceHandler();
```

## ManiaAPI.ManiaPlanetAPI

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.ManiaPlanetAPI?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.ManiaPlanetAPI/)

Wraps https://maniaplanet.com/swagger (ManiaPlanet web API). This API does not require authorization, but you can authorize to have more methods available.

### Features

- [All available on Swagger](https://maniaplanet.com/swagger)
- Couple of ingame requests:
  - Authenticating a ManiaPlanet user via login and token
  - Search title packs (contains more info than from WebServices)
  - Get title pack info (contains more info than from WebServices)
  - Search online servers (if you have login and token, allows filtering by favorites)
  - Downloading a title pack
- Channel map leaderboards from the [Channel Record API](https://records.prod.live.maniaplanet.com/):
  - Top 10 records with the ranks of chosen players
  - Pages of records, up to 101 at once
  - A player's record and rank
- Channel map feedback totals (yes/no votes and star ratings) from the [Channel Feedback API](https://feedback.prod.live.maniaplanet.com/)

### Setup

For the list of scopes, see [here at the bottom](https://doc.maniaplanet.com/web-services/oauth2). Generate your credentials [here](https://maniaplanet.com/web-services-manager).

```cs
using ManiaAPI.ManiaPlanetAPI;

var mp = new ManiaPlanetAPI("MyApp/1.0 (contact: me@example.com)");

// You can optionally authorize to do more things, and possibly be less limited
await mp.AuthorizeAsync("clientId", "clientSecret", ["basic", "dedicated", "maps"]);

// Ready to use
```

For ingame API, use the `ManiaPlanetIngameAPI`. This is not an authenticated API, but you can use it to authenticate logins of users or servers by their token.

```cs
using ManiaAPI.ManiaPlanetAPI;

var mpIngame = new ManiaPlanetIngameAPI("MyApp/1.0 (contact: me@example.com)");

// Authenticate a user
var user = await mpIngame.AuthenticateAsync("username", "token");

if (user.Login != "username")
{
	throw new Exception("Invalid token");
}
```

For leaderboards of channel maps, use the `ManiaPlanetChannelRecordAPI`. It doesn't need authorization.

```cs
using ManiaAPI.ManiaPlanetAPI;

var channel = new ManiaPlanetChannelRecordAPI("MyApp/1.0 (contact: me@example.com)");

// Top 10, the number of records, and the ranks of the given players
var leaderboard = await channel.GetLeaderboardAsync("9W_9qjV56i67CWpYDclFyOhz5g", ["lbt76240"]);

// Records 101 to 200
var page = await channel.GetRecordsAsync("9W_9qjV56i67CWpYDclFyOhz5g", offset: 100, length: 100);

// A player's record, or null Record when they have none
var player = await channel.GetPlayerRecordAsync("9W_9qjV56i67CWpYDclFyOhz5g", "lbt76240");
```

For feedback of channel maps, use the `ManiaPlanetChannelFeedbackAPI`. Only the totals are public; votes and ratings of single maps need the game servers' credentials.

```cs
using ManiaAPI.ManiaPlanetAPI;

var feedback = new ManiaPlanetChannelFeedbackAPI("MyApp/1.0 (contact: me@example.com)");

var status = await feedback.GetStatusAsync();

Console.WriteLine($"{status.YesNo.VotesYes} yes, {status.YesNo.VotesNo} no, {status.Stars.Notes5Star} five-star ratings");
```

For DI, consider using the `ManiaAPI.ManiaPlanetAPI.Extensions.Hosting` package.

## ManiaAPI.ManiaPlanetAPI.Extensions.Hosting

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.ManiaPlanetAPI.Extensions.Hosting?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.ManiaPlanetAPI.Extensions.Hosting/)

Provides ManiaPlanet OAuth2 authorization for ASP.NET Core applications and an efficient way to inject `ManiaPlanetAPI` into your application.

### Setup `ManiaPlanetAPI` injection

`ManiaPlanetAPI` will be available as a transient, with a singleton handling of credentials. This will make sure the `HttpClient` beneath is handled properly.

Providing `options.Credentials` is optional, but setting it will automatically authorize on the first request and maintain that connection, so you don't have to call `AuthorizeAsync`.

```cs
using ManiaAPI.ManiaPlanetAPI.Extensions.Hosting;

builder.Services.AddManiaPlanetAPI(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.Credentials = new ManiaPlanetAPICredentials(
        builder.Configuration["ManiaPlanet:ClientId"]!,
        builder.Configuration["ManiaPlanet:ClientSecret"]!);
});
```

### Setup `ManiaPlanetIngameAPI` injection

`ManiaPlanetIngameAPI` will be available as a transient. This will make sure the `HttpClient` beneath is handled properly.

```cs
using ManiaAPI.ManiaPlanetAPI.Extensions.Hosting;

builder.Services.AddManiaPlanetIngameAPI(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");
```

### Setup OAuth2

For the list of scopes, see [here at the bottom](https://doc.maniaplanet.com/web-services/oauth2). Generate your credentials [here](https://maniaplanet.com/web-services-manager). **The redirect URL is the `/signin-maniaplanet` relative to the web root**, for example: `https://localhost:7864/signin-maniaplanet`.

```cs
using ManiaAPI.ManiaPlanetAPI.Extensions.Hosting;
using ManiaAPI.ManiaPlanetAPI.Extensions.Hosting.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie()
    .AddManiaPlanet(options =>
    {
        options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
        options.ClientId = builder.Configuration["OAuth2:ManiaPlanet:ClientId"]!;
        options.ClientSecret = builder.Configuration["OAuth2:ManiaPlanet:ClientSecret"]!;

        Array.ForEach(["basic", "dedicated", "titles"], options.Scope.Add);
    });

var app = builder.Build();

app.MapGet("/login", () =>
{
    return TypedResults.Challenge(new() { RedirectUri = "/" }, [ManiaPlanetAuthenticationDefaults.AuthenticationScheme]);
});

app.Run();
```

You can inject `ManiaPlanetAPI` if you create a special HTTP client handler to provide the token from `HttpContext.GetTokenAsync("access_token")` and use that to get more information from the authorized user. Don't forget to set `SaveTokens = true` in options - see the [sample](Samples/WebAppAuthorizationExample).

### Resilience

HTTP requests can transiently fail, so it's a good idea to add some retry logic.

Both `AddManiaPlanetAPI` and `AddManiaPlanetIngameAPI` return an `IHttpClientBuilder`, so you can chain [`Microsoft.Extensions.Http.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience) directly onto them to add retries, timeouts, and circuit breakers:

```cs
using ManiaAPI.ManiaPlanetAPI.Extensions.Hosting;

builder.Services.AddManiaPlanetAPI(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.Credentials = new ManiaPlanetAPICredentials(
        builder.Configuration["ManiaPlanet:ClientId"]!,
        builder.Configuration["ManiaPlanet:ClientSecret"]!);
})
.AddStandardResilienceHandler();

builder.Services.AddManiaPlanetIngameAPI(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)")
    .AddStandardResilienceHandler();
```

## ManiaAPI.TrackmaniaIO

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TrackmaniaIO?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TrackmaniaIO/)

Wraps the https://trackmania.io/ API which provides services around the Nadeo API.

This API is more moderated and cached, but doesn't require you to authorize with it.

### Features

- Get various campaigns (including weekly shorts, grands, and the Learn campaign)
- Get leaderboards
- Get recent world records
- Get map info
- Get clubs, including their members and activities
- Get club rooms
- Get track of the days
- Get advertisements
- Get competitions

### Setup

```cs
using ManiaAPI.TrackmaniaIO;

var tmio = new TrackmaniaIO("MyApp/1.0 (contact: me@example.com)"); // User agent to comply with https://openplanet.dev/tmio/api
```

or with DI, using an injected `HttpClient`:

```cs
using ManiaAPI.TrackmaniaIO;

builder.Services.AddHttpClient(nameof(TrackmaniaIO));
builder.Services.AddTransient(provider => new TrackmaniaIO(
    provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(TrackmaniaIO)),
    "MyApp/1.0 (contact: me@example.com)"));
```

## ManiaAPI.TrackmaniaWS

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TrackmaniaWS?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TrackmaniaWS/)

Wraps https://ws.trackmania.com/ (old TMF web API). **This API requires authorization (via constructor).**

### Features

- Players
  - Info (registration ID from login for example)
  - Nickname as HTML
  - Tags
  - Multiplayer (ladder) and solo (skill points) ranking, with the rank in each zone
- Zones
  - By ID or path, ID from path
  - All zones and child zones, with paging and sorting
- Rankings
  - Solo leaderboard of players, overall or on a challenge (map), in any zone
  - Multiplayer leaderboard of players in any zone and environment
  - Multiplayer leaderboard of zones
- Number of registered accounts
- Short manialink codes
- ManiaHome notifications from a manialink
- Check that the service is up, without needing credentials

Errors throw `TrackmaniaWSResponseException` (an `HttpRequestException`) with the message of the response, like `Invalid environment "Foo"`.

### Setup

```cs
using ManiaAPI.TrackmaniaWS;

var ws = new TrackmaniaWS("tmf_yourapp", "password", "MyApp/1.0 (contact: me@example.com)");

// Ready to use
```

To check that the service is up, `PingAsync` uses its public test route, which ignores the credentials:

```cs
bool up = await ws.PingAsync();
```

For DI, consider using the `ManiaAPI.TrackmaniaWS.Extensions.Hosting` package.

## ManiaAPI.TrackmaniaWS.Extensions.Hosting

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TrackmaniaWS.Extensions.Hosting?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TrackmaniaWS.Extensions.Hosting/)

Provides an efficient way to inject `TrackmaniaWS` into your application.

### Setup

```cs
using ManiaAPI.TrackmaniaWS.Extensions.Hosting;

builder.Services.AddTrackmaniaWS(new TrackmaniaWSOptions
{
    UserAgent = "MyApp/1.0 (contact: me@example.com)",
    Credentials = new("tmf_yourapp", "password")
});
```

### Resilience

HTTP requests can transiently fail, so it's a good idea to add some retry logic.

`AddTrackmaniaWS` returns an `IHttpClientBuilder`, so you can chain [`Microsoft.Extensions.Http.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience) directly onto it to add retries, timeouts, and circuit breakers:

```cs
using ManiaAPI.TrackmaniaWS.Extensions.Hosting;

builder.Services.AddTrackmaniaWS(new TrackmaniaWSOptions
{
    UserAgent = "MyApp/1.0 (contact: me@example.com)",
    Credentials = new("tmf_yourapp", "password")
})
.AddStandardResilienceHandler();
```

## ManiaAPI.TMX

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TMX?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TMX/)

Wraps:
- https://tm.mania.exchange
- https://trackmania.exchange
- https://sm.mania.exchange
- https://tmuf.exchange
- https://tmnf.exchange
- https://original.tm-exchange.com
- https://sunrise.tm-exchange.com
- https://nations.tm-exchange.com
- https://item.exchange (as `IX`)

### Features

- Get replays
- Search leaderboards
- Search trackpacks
- Search tracks/maps
- Search users
- Get Gbx URLs and HTTP responses
- Get image URLs and HTTP responses
- Item Exchange: search and get items and item sets, user baskets, downloads and images

### Setup


> [!WARNING]
> Note that `TMX` and `MX` are classes for covering different sets of games. Examples below will mostly use `TMX`. But you can use them with `MX` too.

```cs
using ManiaAPI.TMX;

// Pick one from TMUF, TMNF, Nations, Sunrise, Original
var tmx = new TMX(TmxSite.TMUF, "MyApp/1.0 (contact: me@example.com)");

// or one from Trackmania, Maniaplanet, Shootmania
var tmx = new MX(MxSite.Trackmania, "MyApp/1.0 (contact: me@example.com)");
```

or with DI, for a specific site, using an injected `HttpClient`:

```cs
using ManiaAPI.TMX;

builder.Services.AddHttpClient("TMX_TMNF");
builder.Services.AddScoped<TMX>(provider => new TMX(
    provider.GetRequiredService<IHttpClientFactory>().CreateClient("TMX_TMNF"), TmxSite.TMNF, "MyApp/1.0 (contact: me@example.com)"));
```

For Item Exchange, use `IX`:

```cs
using ManiaAPI.TMX;

var ix = new IX("MyApp/1.0 (contact: me@example.com)");

var result = await ix.SearchItemsAsync(new() { ItemName = ["rock"], Limit = 20 });
```

For advanced DI, consider using the `ManiaAPI.TMX.Extensions.Hosting` package.

## ManiaAPI.TMX.Extensions.Hosting

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TMX.Extensions.Hosting?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TMX.Extensions.Hosting/)

Provides an efficient way to inject all TMX services into your application.

### Setup

```cs
using ManiaAPI.TMX.Extensions.Hosting;

builder.Services.AddTMX(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");
```

Features this setup brings:

- You can inject `ImmutableDictionary<TmxSite, TMX>` to get all TMX sites as individual instances
- If you don't need specific site context, you can inject `IEnumerable<TMX>` to get all TMX sites
- Specific `TMX` can be injected using `[FromKeyedServices(TmxSite.TMNF)]`

> [!WARNING]
> If you just inject `TMX` alone, it will give the last-registered one (in this case, Original). If you need a specific site, use `[FromKeyedServices(...)]`.

### Resilience

HTTP requests can transiently fail, so it's a good idea to add some retry logic.

`TmxOptions.ConfigureHttpClient` gives you access to each site's `IHttpClientBuilder`, so you can add [`Microsoft.Extensions.Http.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience) to automatically retry requests, apply timeouts, and use circuit breakers:

```cs
using ManiaAPI.TMX.Extensions.Hosting;

builder.Services.AddTMX(options =>
{
    options.UserAgent = "MyApp/1.0 (contact: me@example.com)";
    options.ConfigureHttpClient = http => http.AddStandardResilienceHandler();
});
```

## ManiaAPI.TMX.Extensions.Gbx

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.TMX.Extensions.Gbx?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.TMX.Extensions.Gbx/)

Connects `ManiaAPI.TMX` with [GBX.NET](https://github.com/BigBang1112/gbx-net) features.

### Features

- Get track Gbx header
- Get track Gbx object
- Get replay Gbx header
- Get replay Gbx object

### Example

```cs
using ManiaAPI.TMX;
using ManiaAPI.TMX.Extensions.Gbx;

// Pick one from TMUF, TMNF, Nations, Sunrise, Original
var tmx = new TMX(TmxSite.TMUF, "MyApp/1.0 (contact: me@example.com)");

// Get the track object
var map = await tmx.GetTrackGbxNodeAsync(12345);

Console.WriteLine("Number of blocks: " + map.GetBlocks().Count());
```

## ManiaAPI.MasterServer

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.MasterServer?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.MasterServer/)

Wraps the TMF, TMT, and ManiaPlanet master server APIs, which communicate using XML.

Previously named `ManiaAPI.Xml`. To migrate, replace the package reference and change `using ManiaAPI.Xml` to `using ManiaAPI.MasterServer`, including game-specific namespaces such as `.MP4` and `.TMT`. The client and model names are unchanged.

It currently **does not support any authentication** for its complexity and security reasons. If some of the leaderboard methods will become secured with authentication though, this will be considered. For authenticated functionality in TMUF, use the [TMF.NET](https://github.com/Laiteux/TMF.NET) library.

For dedicated server XML-RPC communication, see `ManiaAPI.GBXRemote` (lightweight, all Nadeo servers) or [GbxRemote.Net](https://github.com/EvoEsports/GbxRemote.Net) (TM2020-focused) library.

### Features

For TMUF:

- Get scores
  - Top 10 leaderboards
  - All records (without identities)
  - Skillpoints
  - Medals
- Get ladder zone rankings
- Get ladder player rankings
- Get player achievements

For ManiaPlanet:

- Get campaign and map leaderboard from multiple campaigns/maps at once
  - Top 10 leaderboards
  - All records (without identities)
  - Skillpoints
  - Medals
- Get campaign and map leaderboards
 - **Any range of records**
 - Skillpoints
 - Medals
- Get multiplayer leaderboards (without identities)
- Get login from Steam64 ID
- Get available master servers (GetWaitingParams)

For ManiaPlanet 3

- Get multiplayer leaderboards (without identities)
- Get login from Steam64 ID
- Get available master servers (GetWaitingParams)

For TMT:

- Get all map records (without identities)
- Get campaign medal rankings (without identities)
- Get available master servers (GetWaitingParams)

For all games:

- Get player nickname, zone, creation/zone timestamp
- Get all available zones
- Check if login exists
- Run Test request

### Setup for TMUF and TMNF

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.TMF;

// TrackMania United Forever
var tmuf = new MasterServerTMUF(MasterServerTMUF.DefaultUrl, "MyApp/1.0 (contact: me@example.com)");

// TrackMania Nations Forever
var tmnf = new MasterServerTMNF(MasterServerTMNF.DefaultUrl, "MyApp/1.0 (contact: me@example.com)");
```

Both share their requests through `MasterServerTMF`.

### Setup for ManiaPlanet

First examples assume `Maniaplanet relay 1` master server is still running.

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.MP4;

var masterServer = new MasterServerMP4(MasterServerMP4.DefaultUrl, "MyApp/1.0 (contact: me@example.com)");
```

Because the responses can be quite large sometimes, it's **recommended to accept compression** on the client.

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.MP4;

var httpClient = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip })
{
    BaseAddress = new Uri(MasterServerMP4.DefaultUrl)
};
var masterServer = new MasterServerMP4(httpClient, "MyApp/1.0 (contact: me@example.com)");
```

In case `Maniaplanet relay 1` shuts down / errors out, you have to reach out to the init server with `GetWaitingParams` and retrieve an available relay. That's how the game client does it (thanks Mystixor for figuring this out).

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.MP4;

var initServer = new InitServerMP4(InitServerMP4.DefaultUrl, "MyApp/1.0 (contact: me@example.com)");
var waitingParams = await initServer.GetWaitingParamsAsync();

var masterServer = new MasterServerMP4(waitingParams.MasterServers.First(), "MyApp/1.0 (contact: me@example.com)");

// The master server is now ready to use
```

Example with enabled compression:

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.MP4;

var initServer = new InitServerMP4(InitServerMP4.DefaultUrl, "MyApp/1.0 (contact: me@example.com)");
var waitingParams = await initServer.GetWaitingParamsAsync();

var httpClient = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip })
{
    BaseAddress = waitingParams.MasterServers.First().GetUri()
};
var masterServer = new MasterServerMP4(httpClient, "MyApp/1.0 (contact: me@example.com)");

// The master server is now ready to use
```

The same idea works for ManiaPlanet 3 with `MasterServerMP3`, which uses `Maniaplanet relay 5` by default.

### Setup for TMT

TMT handles 3 platforms: PC, XB1, and PS4. Each have their own init server and master server. Nadeo still tends to change these master servers, so it's recommended to first go through the init server.

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.TMT;

var initServer = new InitServerTMT(Platform.PC, "MyApp/1.0 (contact: me@example.com)");
var waitingParams = await initServer.GetWaitingParamsAsync();

var masterServer = new MasterServerTMT(waitingParams.MasterServers.First(), "MyApp/1.0 (contact: me@example.com)");

// You can repeat this exact setup for XB1 and PS4 as well if you want to work with those platforms, with something like Dictionary<Platform, MasterServerTMT> ...
```

Because the responses can be quite large sometimes, it's **recommended to accept compression** on the client for the **master server**. Init server does not return large responses, so it's not necessary for that one.

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.TMT;

var initServer = new InitServerTMT(Platform.PC, "MyApp/1.0 (contact: me@example.com)");
var waitingParams = await initServer.GetWaitingParamsAsync();

var httpClient = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip })
{
    BaseAddress = waitingParams.MasterServers.First().GetUri()
};
var masterServer = new MasterServerTMT(httpClient, "MyApp/1.0 (contact: me@example.com)");

// You can repeat this exact setup for XB1 and PS4 as well if you want to work with those platforms, with something like Dictionary<Platform, MasterServerTMT> ...
```

**For a simple setup with multiple platforms, the `AggregatedMasterServerTMT` is recommended:**

```cs
using ManiaAPI.MasterServer;
using ManiaAPI.MasterServer.TMT;

var waitingParams = Enum.GetValues<Platform>().ToDictionary(
    platform => platform, 
    platform => new InitServerTMT(platform, "MyApp/1.0 (contact: me@example.com)").GetWaitingParamsAsync(cancellationToken));

await Task.WhenAll(waitingParams.Values);

var aggregatedMasterServer = new AggregatedMasterServerTMT(waitingParams.ToDictionary(
    pair => pair.Key,
    pair => new MasterServerTMT(new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip })
    {
        BaseAddress = pair.Value.Result.MasterServers.First().GetUri()
    }, "MyApp/1.0 (contact: me@example.com)")));

// You can now use aggregatedMasterServer to work with all master servers at once
```

### Errors

When the master server rejects a request, a `MasterServerResponseException` is thrown. `Value` holds the raw error code, `Error` holds it as `MasterServerError` (codes recovered from the game executables), and `ErrorMessage` holds the message sent by the server. The same exception is thrown when a response can't be read, with these three properties set to `null`.

```cs
try
{
    var player = await masterServer.GetPlayerInfosAsync("bigbang1112");
}
catch (MasterServerResponseException ex) when (ex.Error is MasterServerError.PlayerUnknown or MasterServerError.LoginUnknown)
{
    // ...
}
```

`AggregatedMasterServerTMT` doesn't throw for a failing platform. It sets `ErrorMessage` and `Error` in `AggregatedSummaryInfo` of that platform instead.

## ManiaAPI.MasterServer.Extensions.Hosting

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.MasterServer.Extensions.Hosting?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.MasterServer.Extensions.Hosting/)

Provides an efficient way to inject master server services into your application.

Previously named `ManiaAPI.Xml.Extensions.Hosting`. To migrate, replace the package reference and use `ManiaAPI.MasterServer.Extensions.Hosting`. The service registration methods are unchanged.

### Setup for TMUF and TMNF

```cs
using ManiaAPI.MasterServer.Extensions.Hosting;

builder.Services.AddMasterServerTMUF(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");
builder.Services.AddMasterServerTMNF(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");
```

### Setup for ManiaPlanet

```cs
using ManiaAPI.MasterServer.Extensions.Hosting;

builder.Services.AddMasterServerMP4(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");
```

You can now inject `MasterServerMP4`, as long as you're fine relying on `Maniaplanet relay 1` to continue running, and use it without additional steps. Compression is enabled.

If you want to have better control over the selection of master servers, use this setup:

```cs
using ManiaAPI.MasterServer.Extensions.Hosting;

builder.Services.AddMasterServerMP4(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");

// --------------------
// Do the setup
var factory = provider.GetRequiredService<IMasterServerMP4Factory>();

// RequestWaitingParamsAsync should run at the start of your application, and when you need to refresh the master servers
var waitingParams = await factory.RequestWaitingParamsAsync();

// For example selects the first available master server (more overloads are available)
var masterServer = factory.CreateClient();
```

Features this setup brings:
- You can inject `IMasterServerMP4Factory` to create multiple instances of `MasterServerMP4` with different master servers and refresh them
- You can inject `MasterServerMP4` to get a default instance using `Maniaplanet relay 1`
- You can inject `InitServerMP4` to get the init server
- All `MasterServerMP4` handle GZIP compression

The same idea works for ManiaPlanet 3 with `AddMasterServerMP3()`, which uses `Maniaplanet relay 5` by default.

### Setup for TMT

```cs
using ManiaAPI.MasterServer.Extensions.Hosting;

// Register the services
builder.Services.AddMasterServerTMT(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)");

// --------------------
// Do the setup
var factory = provider.GetRequiredService<IMasterServerTMTFactory>();

// RequestWaitingParamsAsync should run at the start of your application, and when you need to refresh the master servers
await factory.RequestWaitingParamsAsync();

// For example selects the PC master server
var masterServerPC = factory.CreateClient(Platform.PC);
```

Features this last setup brings:

- **You can inject `AggregatedMasterServerTMT` to conveniently work with all master servers**
- You can inject `IMasterServerTMTFactory` to create multiple instances of `MasterServerTMT` with different master servers
- You can inject `ImmutableDictionary<Platform, MasterServerTMT>` to get all master servers as individual instances
- If you don't need specific platform context, you can inject `IEnumerable<MasterServerTMT>` to get all master servers
- Specific `InitServerTMT` and `MasterServerTMT` can be injected using `[FromKeyedServices(Platform.PC)]`
- All `MasterServerTMT` handle GZIP compression

> [!WARNING]
> If you just inject `MasterServerTMT` alone, it will give the last-registered one (in this case, PS4). If you need a specific platform, use `[FromKeyedServices(...)]`.

### Resilience

HTTP requests can transiently fail, so it's a good idea to add some retry logic.

`AddMasterServerTMUF` and `AddMasterServerTMNF` return an `IHttpClientBuilder` directly, while `AddMasterServerMP4`, `AddMasterServerMP3`, and `AddMasterServerTMT` expose `configureInitServer` and `configureMasterServer` callbacks, so you can add [`Microsoft.Extensions.Http.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Http.Resilience) to automatically retry requests, apply timeouts, and use circuit breakers:

```cs
using ManiaAPI.MasterServer.Extensions.Hosting;

builder.Services.AddMasterServerTMUF(options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)")
    .AddStandardResilienceHandler();

builder.Services.AddMasterServerMP4(
    options: options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)",
    configureInitServer: http => http.AddStandardResilienceHandler(),
    configureMasterServer: http => http.AddStandardResilienceHandler());

builder.Services.AddMasterServerTMT(
    options: options => options.UserAgent = "MyApp/1.0 (contact: me@example.com)",
    configureInitServer: http => http.AddStandardResilienceHandler(),
    configureMasterServer: http => http.AddStandardResilienceHandler());
```

## ManiaAPI.GBXRemote

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.GBXRemote?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.GBXRemote/)

Integrates the GBXRemote (XML-RPC) communication used between controllers and servers.

Both versions (`GBXRemote 2` and `GBXRemote 1`) are supported.

This solution tries to be lightweight and compatible with as many Nadeo games as possible. For a better strongly-typed GBXRemote, use the [GbxRemote.Net](https://github.com/EvoEsports/GbxRemote.Net) library.

**This package is still experimental, the API can change drastically.**

### Usage

```cs
using ManiaAPI.GBXRemote;

await using var client = await GBXRemoteClient.ConnectAsync("127.0.0.1");

object authenticationResult = await client.CallAsync("Authenticate", ["SuperAdmin", "SuperAdmin"]);

if (authenticationResult is not true)
{
    throw new Exception("Authentication failed.");
}

string gameDataDirectory = await client.CallAsync<string>("GameDataDirectory");

Console.WriteLine($"Game data directory: {gameDataDirectory}");
```

For callbacks:

```cs
bool enableCallbacksResult = await client.CallAsync<bool>("EnableCallbacks", true);

if (!enableCallbacksResult)
{
    throw new Exception("Failed to enable callbacks.");
}

// Subscribe to callbacks
client.Callback += async (methodName, methodParams, cancellationToken) =>
{
    Console.WriteLine($"{methodName}: {string.Join(", ", methodParams)}");
};

client.On("TrackMania.PlayerConnect", async (methodParams, cancellationToken) => 
{
    // ...
});

// Keep the connection until the server closes it
await client.WaitForCloseAsync();
```

### Resilience

`GBXRemoteClient` communicates over a raw TCP connection. Add [`Microsoft.Extensions.Resilience`](https://www.nuget.org/packages/Microsoft.Extensions.Resilience) and wrap `ConnectAsync` in a retry pipeline to handle transient connection failures:

```cs
using ManiaAPI.GBXRemote;
using Polly;
using Polly.Retry;

var pipeline = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 5,
        BackoffType = DelayBackoffType.Exponential
    })
    .Build();

await using var client = await pipeline.ExecuteAsync(async token =>
    await GBXRemoteClient.ConnectAsync("127.0.0.1", 5000, cancellationToken: token));
```

### Migration from ManiaAPI.XmlRpc

Replace the package reference with `ManiaAPI.GBXRemote` and use the `ManiaAPI.GBXRemote` namespace. Types use the `GBXRemote` prefix in place of `XmlRpc`:

| Previous name | New name |
| --- | --- |
| `XmlRpcClient` | `GBXRemoteClient` |
| `XmlRpcCall` | `GBXRemoteCall` |
| `XmlRpcCallResult` | `GBXRemoteCallResult` |
| `XmlRpcCallback` | `GBXRemoteCallback` |
| `XmlRpcCallbackMessage` | `GBXRemoteCallbackMessage` |

Method names and the wire protocol are unchanged.

## ManiaAPI.UnitedLadder

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.UnitedLadder?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.UnitedLadder/)

Wraps the [UnitedLadder API](https://api.ul.unitedascenders.xyz/docs) for **TrackMania Nations Forever (TMNF) and TrackMania United Forever (TMUF) only**. Combines player profiles, rankings, statistics, and historical data from the TrackMania Forever services. Authentication is not required.

### Features

- Player profiles, including solo and multiplayer statistics, zone ranks, tags, and metadata
- Force a profile refresh through TMF Web Services
- Solo and multiplayer rankings by zone and environment
- Track leaderboards, record scores, and ghost links
- Official map results and player statistics by environment and campaign
- Login registration and United account status
- Player history and progression of skill points, ladder points, or nicknames
- Leaderboard snapshots with collection and expiry times
- Ghost replay downloads by track UID and numeric player ID

### Setup

```cs
using ManiaAPI.UnitedLadder;

using var ul = new UnitedLadder("MyApp/1.0 (contact: me@example.com)");

var player = await ul.GetPlayerAsync("bigbang1112");
var refreshed = await ul.GetPlayerAsync("bigbang1112", forceWebServices: true);
var solo = await ul.GetSoloRankingsAsync(zone: "World|France", page: 0);
var multiplayer = await ul.GetMultiplayerRankingsAsync(environment: "Stadium");
var leaderboard = await ul.GetTrackLeaderboardAsync("BeySZdnfuSh4nHY5xztiXLmlrXe");
```

or with DI, using an injected `HttpClient`:

```cs
using ManiaAPI.UnitedLadder;

builder.Services.AddHttpClient<UnitedLadder>();
```

## ManiaAPI.Dedimania

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.Dedimania?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.Dedimania/)

Wraps the Dedimania records API, the records database of TMF (http://dedimania.net:8000/MAP) and TM2 (http://dedimania.net:8080/MAP) servers.

### Features

- Get a map with its records, optionally only of Rounds or Time Attack

### Setup

```cs
using ManiaAPI.Dedimania;

var dedimania = new Dedimania(DedimaniaGame.TMF, "MyApp/1.0 (contact: me@example.com)");
```

or with DI, using an injected `HttpClient`:

```cs
using ManiaAPI.Dedimania;

builder.Services.AddHttpClient(nameof(Dedimania))
    .AddTypedClient(client => new Dedimania(client, DedimaniaGame.TMF));
```

### Usage

```cs
var map = await dedimania.GetMapAsync("BeySZdnfuSh4nHY5xztiXLmlrXe"); // A01-Race (TMNF)

if (map is not null)
{
    foreach (var record in map.Records)
    {
        Console.WriteLine($"{record.Time}: {record.Login} ({record.Mode})");
    }
}
```

`GetMapAsync` returns null when Dedimania doesn't know the map, and at most 100 records. Use `DedimaniaGame.TMF` for TMUF and TMNF maps, and `DedimaniaGame.TM2` for TM2 maps. Pass `GameMode.Rounds` or `GameMode.TimeAttack` to get records of one mode only.

## Build

> [!NOTE]
> You don't need to build the solution/repository to use ManiaAPI.NET, **NuGet packages have been made for you**. This is only for internal development purposes.

Make sure you have .NET 11 SDK available.

In .NET CLI, run `dotnet build` on the solution (`.slnx`) level.

## Contributing

Contributions are welcome! Please fork the repository and submit a pull request with your changes.

## License

ManiaAPI.NET is entirely MIT Licensed.

## PLEASE do not use this library to spam the APIs!

Respect the rate limits and cache the responses where possible. Caching is not done internally to give you better control.

If you need to make a lot of requests, do so in a way that doesn't overwhelm the APIs.
