using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Tests.Fakes;

namespace Bannerlord.Affinities.Tests.JurisdictionTests;

/// <summary>Builders for the shires, houses and account lines the jurisdiction, office and account tests share.</summary>
public static class ShireFixtures
{
    public static ShireSeat Town(string settlementId) => new(settlementId, SeatKind.Town);

    public static ShireSeat Castle(string settlementId) => new(settlementId, SeatKind.Castle);

    public static ShireSeat Village(string settlementId) => new(settlementId, SeatKind.Village);

    public static Shire Royal(string id, string? crownClanId, params ShireSeat[] seats) =>
        new(id, id, JurisdictionKind.Royal, seats, crownClanId);

    public static Shire Palatine(string id, string? crownClanId, string? palatineClanId, params ShireSeat[] seats) =>
        new(id, id, JurisdictionKind.Palatine, seats, crownClanId, palatineClanId);

    public static Shire Ecclesiastical(
        string id, string? crownClanId, string? seeId, string? seeName, params ShireSeat[] seats) =>
        new(id, id, JurisdictionKind.Ecclesiastical, seats, crownClanId, null, seeId, seeName);

    public static Shire March(string id, string? crownClanId, params ShireSeat[] seats) =>
        new(id, id, JurisdictionKind.Royal, seats, crownClanId, IsMarch: true);

    public static void Govern(Rig rig, params Shire[] shires) => rig.World.Shires = shires.ToList();

    /// <summary>Adds the house with its head, and puts the head on the given rung of the gentry ladder.</summary>
    public static void AddHouseOfRank(Rig rig, string clanId, Dignity rank)
    {
        string heroId = "hero_" + clanId;

        rig.World.AddHouse(clanId, heroId);
        rig.StandingLadder.Place(heroId, rank, 0f);
    }

    public static int Amount(IEnumerable<AccountLine> lines, string partyId, AccountKind kind) =>
        lines.Where(line => line.PartyId == partyId && line.Kind == kind).Sum(line => line.Amount);

    public static int CountOf(IEnumerable<AccountLine> lines, AccountKind kind) =>
        lines.Count(line => line.Kind == kind);
}
