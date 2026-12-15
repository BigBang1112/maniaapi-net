namespace ManiaAPI.NadeoAPI.Tests;

public class NadeoLiveServicesTests
{
    private const string LiveUrl = "https://live-services.trackmania.nadeo.live/api";
    private const string MapUid = "UidOfTheMap";
    private const string PersonalBest = "Personal_Best";
    private const int ClubId = 114118;
    private const int ActivityId = 1166614;
    private const string ServerLogin = "tmfast_8";

    private static readonly Guid ZoneId = Guid.Parse("301ff90f-7e13-11e8-8060-e284abfd2bc4");

    private static readonly string EmptyLeaderboardJson = $$"""{"groupUid":"{{PersonalBest}}","mapUid":"{{MapUid}}","tops":[]}""";

    private static readonly string ClubRoomFromServerJson = $$"""
        {
          "creationTimestamp": 1789164080,
          "clubName": "TMFAST",
          "id": {{ActivityId}},
          "activityId": {{ActivityId}},
          "campaignId": null,
          "name": "Test Room",
          "clubId": {{ClubId}},
          "roomId": null,
          "password": false,
          "room": {
            "id": null,
            "scalable": false,
            "serverInfo": null,
            "scriptSettings": [],
            "playerCount": 0,
            "serverAccountId": "86b1f036-bb94-4561-8f30-be8d44c19ecc",
            "name": "",
            "shufflePlaylist": false,
            "region": null,
            "maps": [],
            "script": "TM_Rounds_Online",
            "maxPlayers": 32
          },
          "mediaUrlPngSmall": "",
          "mediaUrl": "",
          "latestEditorAccountId": "3c1505cd-8a53-4e4e-817c-d808c277e64c",
          "nadeo": false,
          "mediaUrlPngLarge": "",
          "mediaTheme": "",
          "popularityLevel": 0,
          "creatorAccountId": "3c1505cd-8a53-4e4e-817c-d808c277e64c",
          "playerServerLogin": "{{ServerLogin}}",
          "mediaUrlDds": "",
          "mediaUrlPngMedium": ""
        }
        """;

    [Test]
    public async Task GetLearnCampaignsAsync_ReturnsLearnCampaign()
    {
        var fake = FakeHttpMessageHandler.Json("""
            {
              "itemCount": 1,
              "campaignList": [
                {
                  "id": 166687, "seasonUid": "NLS-MaQdRgl4AG0ma4JkEXAstrU7x52nDJhpTnL", "name": "Learn", "useCase": 8, "clubId": 0,
                  "startTimestamp": 1796134922, "endTimestamp": 0, "rankingSentTimestamp": null,
                  "year": -1, "week": -1, "day": -1, "monthYear": -1, "month": -1, "monthDay": -1,
                  "playlist": [
                    { "id": 2086094, "position": 0, "mapUid": "lbSrQkBuCdvIg5jzkzRacE79Aci" },
                    { "id": 2086095, "position": 1, "mapUid": "ei0C_a2Pt5b4YNzx874FvekmbZk" }
                  ],
                  "editionTimestamp": 1796134922, "mediaUrl": "", "video": false
                }
              ],
              "nextRequestTimestamp": -1,
              "relativeNextRequest": -1
            }
            """);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        var learn = await nls.GetLearnCampaignsAsync(length: 5, offset: 2);

        await Assert.That(fake.Request.Url).IsEqualTo($"{LiveUrl}/campaign/learn?offset=2&length=5");
        await Assert.That(learn.ItemCount).IsEqualTo(1);
        await Assert.That(learn.CampaignList[0].Name).IsEqualTo("Learn");
        await Assert.That(learn.CampaignList[0].Year).IsNull();
        await Assert.That(learn.CampaignList[0].Playlist.Select(x => x.MapUid)).IsEquivalentTo(["lbSrQkBuCdvIg5jzkzRacE79Aci", "ei0C_a2Pt5b4YNzx874FvekmbZk"]);
    }

    [Test]
    public async Task GetTopLeaderboardAsync_RequestsPersonalBestTopFromLiveServices()
    {
        var fake = FakeHttpMessageHandler.Json(EmptyLeaderboardJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetTopLeaderboardAsync(MapUid, length: 5, offset: 10);

        await Assert.That(fake.Request.Url).StartsWith($"{LiveUrl}/token/leaderboard/group/{PersonalBest}/map/{MapUid}/top?length=5&offset=10&onlyWorld=");
    }

    [Test]
    public async Task GetTopLeaderboardAsync_MapUidWithUrlCharacters_StaysInItsSegment()
    {
        var fake = FakeHttpMessageHandler.Json(EmptyLeaderboardJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetTopLeaderboardAsync("../club/1?x=#", length: 5, offset: 10);

        await Assert.That(fake.Request.Uri.AbsoluteUri).StartsWith($"{LiveUrl}/token/leaderboard/group/{PersonalBest}/map/..%2Fclub%2F1%3Fx%3D%23/top?length=5&offset=10&onlyWorld=");
    }

    [Test]
    [Arguments("")]
    [Arguments(".")]
    [Arguments("..")]
    public async Task GetTopLeaderboardAsync_MapUidNotASegment_ThrowsWithoutRequest(string mapUid)
    {
        var fake = FakeHttpMessageHandler.Json(EmptyLeaderboardJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await Assert.ThrowsAsync<ArgumentException>(() => nls.GetTopLeaderboardAsync(mapUid));

        await Assert.That(fake.Requests).IsEmpty();
    }

    [Test]
    public async Task GetTopLeaderboardAsync_ReturnsLeaderboard()
    {
        var fake = FakeHttpMessageHandler.Json(EmptyLeaderboardJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        var leaderboard = await nls.GetTopLeaderboardAsync(MapUid);

        await Assert.That(leaderboard.MapUid).IsEqualTo(MapUid);
        await Assert.That(leaderboard.Tops).IsEmpty();
    }

    [Test]
    public async Task GetTopLeaderboardAsync_EmptyUid_ThrowsWithoutRequest()
    {
        var fake = FakeHttpMessageHandler.Json("{}");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await Assert.ThrowsAsync<ArgumentException>(() => nls.GetTopLeaderboardAsync(""));

        await Assert.That(fake.Requests).IsEmpty();
    }

    [Test]
    public async Task GetTopLeaderboardAsync_WithZone_RequestsZoneTop()
    {
        var fake = FakeHttpMessageHandler.Json(EmptyLeaderboardJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetTopLeaderboardAsync(MapUid, PersonalBest, zoneId: ZoneId);

        await Assert.That(fake.Request.Url).IsEqualTo($"{LiveUrl}/token/leaderboard/group/{PersonalBest}/map/{MapUid}/top?onlyWorld=false&zoneId={ZoneId}");
    }

    [Test]
    public async Task GetLeaderboardPositionsByTimeAsync_WithoutGroups_SendsEveryMapWithPersonalBest()
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetLeaderboardPositionsByTimeAsync(["MapA", "MapB", "MapC"], [1000, 2000, 3000]);

        await Assert.That(fake.Request.Uri.AbsoluteUri).IsEqualTo(
            $"{LiveUrl}/token/leaderboard/group/map?scores[MapA]=1000&scores[MapB]=2000&scores[MapC]=3000");
        await Assert.That(fake.Request.Body).IsEqualTo(
            $$"""{"maps":[{"mapUid":"MapA","groupUid":"{{PersonalBest}}"},{"mapUid":"MapB","groupUid":"{{PersonalBest}}"},{"mapUid":"MapC","groupUid":"{{PersonalBest}}"}]}""");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GetLeaderboardPositionsByTimeAsync_ConflictingScores_ThrowsWithoutRequest(bool withGroups)
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => withGroups
            ? nls.GetLeaderboardPositionsByTimeAsync(["MapA", "MapB", "MapA"], [PersonalBest, PersonalBest, "SeasonA"], [1000, 1500, 2000])
            : nls.GetLeaderboardPositionsByTimeAsync(["MapA", "MapB", "MapA"], [1000, 1500, 2000]));

        await Assert.That(exception?.ParamName).IsEqualTo("scores");
        await Assert.That(fake.Requests).IsEmpty();
    }

    [Test]
    public async Task GetLeaderboardPositionsByTimeAsync_RepeatedMapWithSameScore_SendsOneScoreAndEveryGroup()
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetLeaderboardPositionsByTimeAsync(["MapA", "mapa", "MapA"], [PersonalBest, PersonalBest, "SeasonA"], [1000, 2000, 1000]);

        await Assert.That(fake.Request.Uri.AbsoluteUri).IsEqualTo(
            $"{LiveUrl}/token/leaderboard/group/map?scores[MapA]=1000&scores[mapa]=2000");
        await Assert.That(fake.Request.Body).IsEqualTo(
            $$"""{"maps":[{"mapUid":"MapA","groupUid":"{{PersonalBest}}"},{"mapUid":"mapa","groupUid":"{{PersonalBest}}"},{"mapUid":"MapA","groupUid":"SeasonA"}]}""");
    }

    [Test]
    public async Task GetLeaderboardPositionsByTimeAsync_NoMaps_ReturnsEmptyWithoutRequest()
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        var positions = await nls.GetLeaderboardPositionsByTimeAsync([], []);

        await Assert.That(positions).IsEmpty();
        await Assert.That(fake.Requests).IsEmpty();
    }

    [Test]
    public async Task GetLeaderboardPositionsByTimeAsync_LengthsDiffer_ThrowsWithoutRequest()
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await Assert.ThrowsAsync<ArgumentException>(() => nls.GetLeaderboardPositionsByTimeAsync(["MapA", "MapB"], [PersonalBest], [1000, 2000]));

        await Assert.That(fake.Requests).IsEmpty();
    }

    [Test]
    [Arguments(2, 1)]
    [Arguments(1, 2)]
    [Arguments(0, 1)]
    [Arguments(1, 0)]
    public async Task GetPlayerRecordsAsync_LengthsDiffer_ThrowsWithoutRequest(int mapCount, int groupCount)
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        var mapUids = Enumerable.Range(0, mapCount).Select(i => $"Map{i}");
        var groupUids = Enumerable.Repeat(PersonalBest, groupCount);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => nls.GetPlayerRecordsAsync(mapUids, groupUids));

        await Assert.That(exception?.ParamName).IsEqualTo("groupUids");
        await Assert.That(fake.Requests).IsEmpty();
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GetPlayerRecordsAsync_MatchingLengths_SendsEveryMapWithItsGroup(bool withGroups)
    {
        var fake = FakeHttpMessageHandler.Json("[]");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        if (withGroups)
        {
            await nls.GetPlayerRecordsAsync(["MapA", "MapB"], [PersonalBest, "SeasonA"]);
        }
        else
        {
            await nls.GetPlayerRecordsAsync(["MapA", "MapB"]);
        }

        var secondGroup = withGroups ? "SeasonA" : PersonalBest;
        await Assert.That(fake.Request.Method).IsEqualTo(HttpMethod.Post);
        await Assert.That(fake.Request.Uri.AbsoluteUri).IsEqualTo($"{LiveUrl}/token/leaderboard/group/map");
        await Assert.That(fake.Request.Body).IsEqualTo(
            $$"""{"maps":[{"mapUid":"MapA","groupUid":"{{PersonalBest}}"},{"mapUid":"MapB","groupUid":"{{secondGroup}}"}]}""");
    }

    [Test]
    public async Task GetMapInfosAsync_UidsWithUrlCharacters_StayInTheList()
    {
        var fake = FakeHttpMessageHandler.Json("""{"mapList":[],"itemCount":0}""");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetMapInfosAsync(["a&b", "c#d"]);

        await Assert.That(fake.Request.Uri.AbsoluteUri).IsEqualTo($"{LiveUrl}/token/map/get-multiple?mapUidList=a%26b,c%23d");
    }

    [Test]
    public async Task GetSurroundingRecordsAsync_ZoneWithUrlCharacters_StaysInItsParameter()
    {
        var fake = FakeHttpMessageHandler.Json(EmptyLeaderboardJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetSurroundingRecordsAsync(PersonalBest, MapUid, 1, 1, zoneId: "x&onlyWorld=true#");

        await Assert.That(fake.Request.Uri.AbsoluteUri).IsEqualTo(
            $"{LiveUrl}/token/leaderboard/group/{PersonalBest}/map/{MapUid}/surround/1/1?zoneId=x%26onlyWorld%3Dtrue%23");
    }

    [Test]
    public async Task GetClubActivitiesAsync_WithFolder_SendsFolderId()
    {
        var fake = FakeHttpMessageHandler.Json("""{"activityList":[],"maxPage":0,"itemCount":0}""");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetClubActivitiesAsync(clubId: 42, length: 10, offset: 0, active: true, folderId: 7);

        await Assert.That(fake.Request.Url).IsEqualTo($"{LiveUrl}/token/club/42/activity?length=10&offset=0&active=True&folderId=7");
    }

    [Test]
    public async Task GetClubCampaignsByClubAsync_RequestsCampaignsOfClub()
    {
        var fake = FakeHttpMessageHandler.Json("""{"clubCampaignList":[],"maxPage":0,"itemCount":0}""");
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.GetClubCampaignsByClubAsync(42175, length: 1, offset: 5);

        await Assert.That(fake.Request.Url).IsEqualTo($"{LiveUrl}/token/club/42175/campaign?length=1&offset=5");
    }

    [Test]
    public async Task CreateClubRoomFromServerAsync_PostsServerLogin()
    {
        var fake = FakeHttpMessageHandler.Json(ClubRoomFromServerJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.CreateClubRoomFromServerAsync(ClubId, new ClubRoomFromServerCreation { Name = "Test Room", Login = ServerLogin, FolderId = 0 });

        await Assert.That(fake.Request.Method).IsEqualTo(HttpMethod.Post);
        await Assert.That(fake.Request.Url).IsEqualTo($"{LiveUrl}/token/club/{ClubId}/room/create-from-server");
        await Assert.That(fake.Request.Body).IsEqualTo($$"""{"name":"Test Room","login":"{{ServerLogin}}","folderId":0}""");
    }

    [Test]
    public async Task CreateClubRoomFromServerAsync_ReturnsCreatedRoom()
    {
        var fake = FakeHttpMessageHandler.Json(ClubRoomFromServerJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        var room = await nls.CreateClubRoomFromServerAsync(ClubId, new ClubRoomFromServerCreation { Name = "Test Room", Login = ServerLogin });

        await Assert.That(room.ActivityId).IsEqualTo(ActivityId);
        await Assert.That(room.PlayerServerLogin).IsEqualTo(ServerLogin);
        await Assert.That(room.Room.Script).IsEqualTo("TM_Rounds_Online");
    }

    [Test]
    public async Task EditClubRoomFromServerAsync_PostsOnlySetFields()
    {
        var fake = FakeHttpMessageHandler.Json(ClubRoomFromServerJson);
        using var nls = new NadeoLiveServices(fake.CreateClient());

        await nls.EditClubRoomFromServerAsync(ClubId, ActivityId, new ClubRoomFromServerEdition { Login = "tmfast_7" });

        await Assert.That(fake.Request.Method).IsEqualTo(HttpMethod.Post);
        await Assert.That(fake.Request.Url).IsEqualTo($"{LiveUrl}/token/club/{ClubId}/room/{ActivityId}/edit-from-server");
        await Assert.That(fake.Request.Body).IsEqualTo("""{"login":"tmfast_7"}""");
    }
}
