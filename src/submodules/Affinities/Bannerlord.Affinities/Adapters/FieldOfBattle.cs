using Bannerlord.Affinities.Domain.Jurisdiction;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;

namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// A fight the player won, as the rules of the shire read it: the shire it was fought in, if any,
/// whether the beaten side was outlaws or a realm at war with the player's, and how many healthy
/// men it counted when the fight began.
/// </summary>
public readonly record struct FightWon(Shire? Shire, bool OverBandits, bool OverEnemies, int BeatenAtStart = 0);

/// <summary>
/// Reads a fight the player won off the game, the one place for it: the "peace kept" deed and the
/// duties done in the field both ask where it was fought and whom it beat.
/// </summary>
public sealed class FieldOfBattle
{
    private readonly Whereabouts _whereabouts;

    public FieldOfBattle(Whereabouts whereabouts)
    {
        _whereabouts = whereabouts;
    }

    public BattleSideEnum EnemySideOf(MapEvent mapEvent) =>
        mapEvent.PlayerSide == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker;

    /// <summary>The fight, when the player's side won it; null otherwise.</summary>
    public FightWon? WonByThePlayer(MapEvent mapEvent)
    {
        if (!mapEvent.HasWinner || mapEvent.WinningSide != mapEvent.PlayerSide)
        {
            return null;
        }

        MapEventSide beaten = mapEvent.GetMapEventSide(EnemySideOf(mapEvent));
        IFaction? enemy = beaten.MapFaction;
        bool bandits = enemy?.IsBanditFaction == true;
        bool enemies = enemy is not null && !bandits && Hero.MainHero.MapFaction is { } own
                       && FactionManager.IsAtWarAgainstFaction(own, enemy);

        return new FightWon(
            _whereabouts.ShireAt(mapEvent.Position.ToVec2()), bandits, enemies, beaten.HealthyTroopCountAtMapEventStart);
    }
}
