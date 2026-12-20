using System.Collections.Generic;

namespace Bannerlord.Affinities.Domain.Quarrels.Port;

/// <summary>The quarrels open now, when the player was last drawn into one, and the seasons of the holdings he lost.</summary>
public interface IQuarrelRoll
{
    Quarrel? Find(int quarrelId);

    IReadOnlyList<Quarrel> All();

    /// <summary>A number no quarrel has had yet.</summary>
    int NextId();

    void Save(Quarrel quarrel);

    void Remove(int quarrelId);

    float? LastTouchingThePlayer();

    void NoteTouchingThePlayer(float day);

    /// <summary>Lets another house keep a holding's income for a season; a later season of the same holding replaces it.</summary>
    void Forfeit(ForfeitSeason season);

    IReadOnlyList<ForfeitSeason> Seasons();

    void EndSeason(string holdingId);

    /// <summary>The thing the last quarrel begun in the shire was over, or null when none was.</summary>
    string? LastThingIn(string shireId);

    void NoteThing(string shireId, string thingId);
}

/// <summary>Chance, for the quarrels: a whole number from 0 to below the count, so a test can say which.</summary>
public interface IQuarrelDraw
{
    int Below(int count);
}

/// <summary>Takes renown from a house, as when the player lets a quarrel over his land lie.</summary>
public interface IRenownLoss
{
    void Lose(string clanId, float renown);
}
