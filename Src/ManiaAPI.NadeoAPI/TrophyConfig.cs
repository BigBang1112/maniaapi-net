namespace ManiaAPI.NadeoAPI;

/// <summary>
/// The current trophy configuration.
/// </summary>
/// <param name="CurrentTrophyId">The ID of the current trophy configuration.</param>
/// <param name="RefreshIn">Seconds until the configuration should be requested again.</param>
public sealed record TrophyConfig(Guid CurrentTrophyId, int RefreshIn);
