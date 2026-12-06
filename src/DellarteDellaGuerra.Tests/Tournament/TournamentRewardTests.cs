using System.Reflection;
using System.Runtime.CompilerServices;
using DellarteDellaGuerra.Domain.Tournament.Reward;
using DellarteDellaGuerra.Domain.Tournament.Reward.Model;
using DellarteDellaGuerra.Tournament.Api;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using Town = TaleWorlds.CampaignSystem.Settlements.Town;

namespace DellarteDellaGuerra.Tests.Tournament;

// Only the item list, clock and town owner are needed; no engine or running campaign is started.
public sealed class TournamentRewardTests : IDisposable
{
    private readonly Campaign? _previousCampaign = Campaign.Current;
    private readonly ItemObject _fish = new("fish") { Type = ItemObject.ItemTypeEnum.Goods };
    private readonly ItemObject _banner = new("prize_banner") { Type = ItemObject.ItemTypeEnum.Banner };
    private readonly ItemObject _otherBanner = new("other_banner") { Type = ItemObject.ItemTypeEnum.Banner };

    public TournamentRewardTests()
    {
        var campaign = Uninitialized<Campaign>();
        var clock = typeof(Campaign).GetProperty("MapTimeTracker", BindingFlags.Instance | BindingFlags.NonPublic)!;
        clock.SetValue(campaign, RuntimeHelpers.GetUninitializedObject(clock.PropertyType));
        SetProperty(campaign, "AllItems", new MBReadOnlyList<ItemObject>(new List<ItemObject> { _fish, _banner, _otherBanner }));
        SetCampaign(campaign);
    }

    [Fact]
    public void ConstructorReplacesProvisionalPrizeWithSelectedReward()
    {
        var selector = new RewardSelector(_banner.StringId);
        var town = Uninitialized<Town>();
        var owner = Uninitialized<PartyBase>();
        SetProperty(owner, "Settlement", new Settlement());
        typeof(SettlementComponent).GetField("_owner", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(town, owner);

        var tournament = new TestTournament(town, selector);

        Assert.Same(_banner, tournament.Prize);
        Assert.Equal(1, selector.Calls);
        tournament.UpdateTournamentPrize(includePlayer: true);
        Assert.Same(_banner, tournament.Prize);
        Assert.Equal(1, selector.Calls);
    }

    [Fact]
    public void LoadedTournamentPreservesSavedRewardWithoutInjectedSelector()
    {
        var tournament = Uninitialized<DadgFightingTournament>();
        SetProperty(tournament, "Prize", _fish);
        SetSavedReward(tournament, _otherBanner.StringId);

        tournament.UpdateTournamentPrize(includePlayer: true);

        Assert.Same(_otherBanner, tournament.Prize);
    }

    public void Dispose() => SetCampaign(_previousCampaign);

    private static T Uninitialized<T>() => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

    private static void SetCampaign(Campaign? campaign) =>
        typeof(Campaign).GetProperty(nameof(Campaign.Current))!.SetValue(null, campaign);

    private static void SetProperty(object target, string name, object value)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var property = target.GetType().GetProperty(name, flags)!;
        property.DeclaringType!.GetProperty(name, flags)!.SetValue(target, value);
    }

    private static void SetSavedReward(DadgFightingTournament tournament, string? itemId)
    {
        if (itemId == null) return;
        var field = typeof(DadgFightingTournament).GetField("_savedReward", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var reward = RuntimeHelpers.GetUninitializedObject(field.FieldType);
        SetProperty(reward, "ItemId", itemId);
        field.SetValue(tournament, reward);
    }

    private sealed class TestTournament(Town town, IGetTournamentRewardUseCase selector) : DadgFightingTournament(town, selector)
    {
        public override MBList<CharacterObject> GetParticipantCharacters(Settlement settlement, bool includePlayer = true) => new();
    }

    private sealed class RewardSelector(string itemId) : IGetTournamentRewardUseCase
    {
        public int Calls { get; private set; }

        public TournamentReward GetTournamentReward(string townId, List<string> participantTroopIds)
        {
            Calls++;
            return new TournamentReward(itemId);
        }
    }

}
