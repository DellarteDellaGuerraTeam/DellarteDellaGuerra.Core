namespace Bannerlord.Affinities.Domain.Patronage;

public enum PromiseStatus
{
    Open,
    Kept,
    Broken,
    Void
}

/// <summary>
/// A patron's word that a barony will be the hero's once a private war is won. A patron who wins
/// and keeps his word makes a baron; one who wins and breaks it leaves the hero with a claim; one
/// who loses has nothing to give, and the promise is void.
/// </summary>
public record Promise(
    string Id,
    string PatronClanId,
    string HeroId,
    string ClanId,
    string TitleId,
    string WarId,
    float MadeDay,
    PromiseStatus Status = PromiseStatus.Open);
