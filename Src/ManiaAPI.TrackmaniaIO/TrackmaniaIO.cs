using System.Collections.Immutable;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ManiaAPI.TrackmaniaIO;

public interface ITrackmaniaIO : IDisposable
{
    HttpClient Client { get; }

    Task<CampaignCollection> GetSeasonalCampaignsAsync(int page = 0, CancellationToken cancellationToken = default);
    Task<CampaignCollection> GetClubCampaignsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default);
    [Obsolete("Use GetWeeklyShortCampaignsAsync instead.")]
    Task<CampaignCollection> GetWeeklyCampaignsAsync(int page = 0, CancellationToken cancellationToken = default);
    Task<CampaignCollection> GetWeeklyShortCampaignsAsync(int page = 0, CancellationToken cancellationToken = default);
    Task<CampaignCollection> GetWeeklyGrandCampaignsAsync(int page = 0, CancellationToken cancellationToken = default);
    Task<Campaign> GetSeasonalCampaignAsync(int campaignId, CancellationToken cancellationToken = default);
    Task<Campaign> GetClubCampaignAsync(int clubId, int campaignId, CancellationToken cancellationToken = default);
    [Obsolete("Use GetWeeklyShortCampaignsAsync instead.")]
    Task<Campaign> GetWeeklyCampaignAsync(int campaignId, CancellationToken cancellationToken = default);
    Task<Campaign> GetWeeklyShortCampaignAsync(int campaignId, CancellationToken cancellationToken = default);
    Task<Campaign> GetWeeklyGrandCampaignAsync(int campaignId, CancellationToken cancellationToken = default);
    Task<Campaign> GetLearnCampaignAsync(int campaignId = 166687, CancellationToken cancellationToken = default);
    Task<Leaderboard> GetLeaderboardAsync(string leaderboardUid, string mapUid, CancellationToken cancellationToken = default);
    Task<Leaderboard> GetLeaderboardAsync(string mapUid, int offset = 0, int length = 15, CancellationToken cancellationToken = default);
    Task<ImmutableList<WorldRecord>> GetRecentWorldRecordsAsync(string leaderboardUid, CancellationToken cancellationToken = default);
    Task<Map> GetMapInfoAsync(string mapUid, CancellationToken cancellationToken = default);
    Task<ClubCollection> GetClubsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default);
    Task<Club> GetClubAsync(int clubId, CancellationToken cancellationToken = default);
    Task<ClubMemberCollection> GetClubMembersAsync(int clubId, int page = 0, CancellationToken cancellationToken = default);
    Task<ClubActivityCollection> GetClubActivitiesAsync(int clubId, int page = 0, CancellationToken cancellationToken = default);
    Task<ClubRoomCollection> GetClubRoomsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default);
    Task<ClubRoom> GetClubRoomAsync(int clubId, int roomId, CancellationToken cancellationToken = default);
    Task<TrackOfTheDayMonth> GetTrackOfTheDaysAsync(int page = 0, CancellationToken cancellationToken = default);
    Task<AdCollection> GetAdsAsync(CancellationToken cancellationToken = default);
    Task<CompetitionCollection> GetCompetitionsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default);
    Task<Competition> GetCompetitionAsync(int competitionId, CancellationToken cancellationToken = default);
}

public class TrackmaniaIO : ITrackmaniaIO
{
    public const string BaseAddress = "https://trackmania.io/api";

    private readonly RateLimiter rateLimiter;

    public HttpClient Client { get; }

    /// <summary>
    /// How many times a request is retried after a 429 Too Many Requests response, waiting as long as the response asks each time. Set to 0 to throw on the first 429. Default is 3.
    /// </summary>
    /// <remarks>
    /// Requests are already held back when the rate limit is used up, so a 429 only happens when something else uses the same rate limit, like another process.
    /// </remarks>
    public int MaxRateLimitRetries { get; set; } = 3;

    /// <summary>
    /// Make sure your user agent is descriptive enough, otherwise you might receive 403 Forbidden responses in the future.
    /// </summary>
    /// <param name="client">HTTP client.</param>
    /// <param name="userAgent">Custom user agent as explained here: https://openplanet.dev/tmio/api</param>
    public TrackmaniaIO(HttpClient client, string userAgent) : this(client, userAgent, RateLimiter.Shared)
    {
    }

    internal TrackmaniaIO(HttpClient client, string userAgent, RateLimiter rateLimiter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userAgent);

        Client = client ?? throw new ArgumentNullException(nameof(client));
        this.rateLimiter = rateLimiter;

        var headers = Client.DefaultRequestHeaders;

        headers.UserAgent.Clear();
        headers.UserAgent.ParseAdd(userAgent);

        const string product = "ManiaAPI.NET";
        const string version = PackageInfo.Version;

        var libraryExists = headers.UserAgent.Any(h => h.Product?.Name == product && h.Product?.Version == version);

        if (!libraryExists)
        {
            headers.UserAgent.Add(new ProductInfoHeaderValue(product, version));
            headers.UserAgent.Add(new ProductInfoHeaderValue("(TrackmaniaIO; Discord=bigbang1112)"));
        }
    }

    /// <summary>
    /// Make sure your user agent is descriptive enough, otherwise you might receive 403 Forbidden responses in the future.
    /// </summary>
    /// <param name="userAgent">Custom user agent as explained here: https://openplanet.dev/tmio/api</param>
    public TrackmaniaIO(string userAgent) : this(new HttpClient(), userAgent)
    {
        
    }

    public virtual async Task<CampaignCollection> GetSeasonalCampaignsAsync(int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaigns/seasonal/{page}", TrackmaniaIOJsonContext.Default.CampaignCollection, cancellationToken);
    }

    public virtual async Task<CampaignCollection> GetClubCampaignsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaigns/club/{page}{SearchQuery(search)}", TrackmaniaIOJsonContext.Default.CampaignCollection, cancellationToken);
    }

    [Obsolete("Use GetWeeklyShortCampaignsAsync instead.")]
    public virtual async Task<CampaignCollection> GetWeeklyCampaignsAsync(int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetWeeklyShortCampaignsAsync(page, cancellationToken);
    }

    public virtual async Task<CampaignCollection> GetWeeklyShortCampaignsAsync(int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaigns/weeklyshorts/{page}", TrackmaniaIOJsonContext.Default.CampaignCollection, cancellationToken);
    }

    public virtual async Task<CampaignCollection> GetWeeklyGrandCampaignsAsync(int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaigns/weeklygrands/{page}", TrackmaniaIOJsonContext.Default.CampaignCollection, cancellationToken);
    }

    public virtual async Task<Campaign> GetSeasonalCampaignAsync(int campaignId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaign/seasonal/{campaignId}", TrackmaniaIOJsonContext.Default.Campaign, cancellationToken);
    }

    public virtual async Task<Campaign> GetClubCampaignAsync(int clubId, int campaignId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaign/{clubId}/{campaignId}", TrackmaniaIOJsonContext.Default.Campaign, cancellationToken);
    }

    [Obsolete("Use GetWeeklyShortCampaignAsync instead.")]
    public virtual async Task<Campaign> GetWeeklyCampaignAsync(int campaignId, CancellationToken cancellationToken = default)
    {
        return await GetWeeklyShortCampaignAsync(campaignId, cancellationToken);
    }

    public virtual async Task<Campaign> GetWeeklyShortCampaignAsync(int campaignId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaign/weeklyshorts/{campaignId}", TrackmaniaIOJsonContext.Default.Campaign, cancellationToken);
    }

    public virtual async Task<Campaign> GetWeeklyGrandCampaignAsync(int campaignId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaign/weeklygrands/{campaignId}", TrackmaniaIOJsonContext.Default.Campaign, cancellationToken);
    }

    public virtual async Task<Campaign> GetLearnCampaignAsync(int campaignId = 166687, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"campaign/learn/{campaignId}", TrackmaniaIOJsonContext.Default.Campaign, cancellationToken);
    }

    public virtual async Task<Leaderboard> GetLeaderboardAsync(string leaderboardUid, string mapUid, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(leaderboardUid);
        ArgumentException.ThrowIfNullOrEmpty(mapUid);

        return await GetJsonAsync($"leaderboard/{UrlHelper.EscapePathSegment(leaderboardUid)}/{UrlHelper.EscapePathSegment(mapUid)}", TrackmaniaIOJsonContext.Default.Leaderboard, cancellationToken);
    }

    public virtual async Task<Leaderboard> GetLeaderboardAsync(string mapUid, int offset = 0, int length = 15, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(mapUid);

        return await GetJsonAsync($"leaderboard/map/{UrlHelper.EscapePathSegment(mapUid)}?offset={offset}&length={length}", TrackmaniaIOJsonContext.Default.Leaderboard, cancellationToken);
    }

    public virtual async Task<ImmutableList<WorldRecord>> GetRecentWorldRecordsAsync(string leaderboardUid, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(leaderboardUid);

        return await GetJsonAsync($"leaderboard/track/{UrlHelper.EscapePathSegment(leaderboardUid)}", TrackmaniaIOJsonContext.Default.ImmutableListWorldRecord, cancellationToken);
    }

    public virtual async Task<Map> GetMapInfoAsync(string mapUid, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(mapUid);

        return await GetJsonAsync($"map/{UrlHelper.EscapePathSegment(mapUid)}", TrackmaniaIOJsonContext.Default.Map, cancellationToken);
    }

    public virtual async Task<ClubCollection> GetClubsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"clubs/{page}{SearchQuery(search)}", TrackmaniaIOJsonContext.Default.ClubCollection, cancellationToken);
    }

    public virtual async Task<Club> GetClubAsync(int clubId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"club/{clubId}", TrackmaniaIOJsonContext.Default.Club, cancellationToken);
    }

    public virtual async Task<ClubMemberCollection> GetClubMembersAsync(int clubId, int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"club/{clubId}/members/{page}", TrackmaniaIOJsonContext.Default.ClubMemberCollection, cancellationToken);
    }

    public virtual async Task<ClubActivityCollection> GetClubActivitiesAsync(int clubId, int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"club/{clubId}/activities/{page}", TrackmaniaIOJsonContext.Default.ClubActivityCollection, cancellationToken);
    }

    public virtual async Task<ClubRoomCollection> GetClubRoomsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"rooms/{page}{SearchQuery(search)}", TrackmaniaIOJsonContext.Default.ClubRoomCollection, cancellationToken);
    }

    public virtual async Task<ClubRoom> GetClubRoomAsync(int clubId, int roomId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"room/{clubId}/{roomId}", TrackmaniaIOJsonContext.Default.ClubRoom, cancellationToken);
    }

    public virtual async Task<TrackOfTheDayMonth> GetTrackOfTheDaysAsync(int page = 0, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"totd/{page}", TrackmaniaIOJsonContext.Default.TrackOfTheDayMonth, cancellationToken);
    }

    public virtual async Task<AdCollection> GetAdsAsync(CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync("ads", TrackmaniaIOJsonContext.Default.AdCollection, cancellationToken);
    }

    public virtual async Task<CompetitionCollection> GetCompetitionsAsync(int page = 0, string search = "", CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"competitions/{page}{SearchQuery(search)}", TrackmaniaIOJsonContext.Default.CompetitionCollection, cancellationToken);
    }

    public virtual async Task<Competition> GetCompetitionAsync(int competitionId, CancellationToken cancellationToken = default)
    {
        return await GetJsonAsync($"comp/{competitionId}", TrackmaniaIOJsonContext.Default.Competition, cancellationToken);
    }

    protected internal async Task<T> GetJsonAsync<T>(string? endpoint, JsonTypeInfo<T> jsonTypeInfo, CancellationToken cancellationToken = default)
    {
        for (var retry = 0; ; retry++)
        {
            await rateLimiter.AcquireAsync(cancellationToken);

            HttpResponseMessage response;

            try
            {
                response = await Client.GetAsync($"{BaseAddress}/{endpoint}", cancellationToken);
            }
            catch
            {
                rateLimiter.Cancel();
                throw;
            }

            using (response)
            {
                // Read the rate limit before the status, so that error responses update it too.
                var retryDelay = rateLimiter.Complete(response);

                if (retryDelay.HasValue && retry < MaxRateLimitRetries)
                {
                    // The rate limiter now holds every request back until the delay passes, including this retry.
                    continue;
                }

                response.EnsureSuccessStatusCode();

                Debug.WriteLine($"Route: {endpoint}{Environment.NewLine}Response: {await response.Content.ReadAsStringAsync(cancellationToken)}");

                return await response.Content.ReadFromJsonAsync(jsonTypeInfo, cancellationToken) ?? throw new JsonException("The response body is null.");
            }
        }
    }

    private static string SearchQuery(string? search)
    {
        return string.IsNullOrEmpty(search) ? "" : $"?search={Uri.EscapeDataString(search)}";
    }

    public virtual void Dispose()
    {
        Client.Dispose();
        GC.SuppressFinalize(this);
    }
}
