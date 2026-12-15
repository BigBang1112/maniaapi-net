# ManiaAPI.NadeoAPI

[![NuGet](https://img.shields.io/nuget/vpre/ManiaAPI.NadeoAPI?style=for-the-badge&logo=nuget)](https://www.nuget.org/packages/ManiaAPI.NadeoAPI/)

Wraps the official Nadeo API used in the latest Trackmania (2020). **This API requires authentication.**

After initial authentication, the connectivity is managed by the library, so you don't have to worry about refreshing the token.

The game provides 3 domains, and they are split into 3 separate services:

- `NadeoServices` for the core functionality
- `NadeoLiveServices` for leaderboards, clubs, and other live content
- `NadeoMeetServices` for getting the current Cup of the Day

The library spaces request starts at least 500 milliseconds apart across all three services in the process, including authentication and token refreshes. Concurrent callers wait asynchronously and can cancel while waiting. For sustained work, increase the shared interval before sending requests, for example:

```cs
NadeoAPI.RequestInterval = TimeSpan.FromSeconds(2);
```

The interval cannot be less than 500 milliseconds.

Add a `User-Agent` identifying your application. The library appends its own identity and preserves yours:

```cs
using var ns = new NadeoServices("MyLeaderboard/1.0 (by @myhandle; contact: me@example.com)");
```

## Features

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

## Setup for a single service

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

## Setup for multiple services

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

For DI, consider using the `ManiaAPI.NadeoAPI.Extensions.Hosting` package. It also handles the authorization for you without additional startup code.
