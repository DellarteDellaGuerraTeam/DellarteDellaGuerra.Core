using System.Collections.Generic;
using Bannerlord.Affinities.Domain.Accounts;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Localization;

namespace Bannerlord.Affinities.GameModels;

/// <summary>
/// Adds the day's feudal accounts to a house's gold: manor rents, retaining fees, office fees, the
/// shire farm and douceurs. Everything else is left to the model it wraps.
/// </summary>
public sealed class AffinitiesClanFinanceModel : ClanFinanceModel
{
    private static readonly Dictionary<AccountKind, TextObject> Labels = new()
    {
        [AccountKind.ManorRents] = new TextObject("{=!}Manor rents"),
        [AccountKind.ManorRentsPaid] = new TextObject("{=!}Rents due to manor holders"),
        [AccountKind.RetainingFees] = new TextObject("{=!}Retaining fee"),
        [AccountKind.RetainingFeesPaid] = new TextObject("{=!}Fees to retainers"),
        [AccountKind.OfficeFees] = new TextObject("{=!}Fees of office"),
        [AccountKind.OfficeFeesPaid] = new TextObject("{=!}Fees to officers"),
        [AccountKind.ShireFarm] = new TextObject("{=!}Farm of the shire"),
        [AccountKind.ShireFarmPaid] = new TextObject("{=!}Farm paid to the shire's governor"),
        [AccountKind.SheriffProfits] = new TextObject("{=!}Profits of the shrievalty"),
        [AccountKind.Douceurs] = new TextObject("{=!}Douceurs"),
        [AccountKind.DouceursPaid] = new TextObject("{=!}Douceurs paid")
    };

    private readonly AccountBook _accountBook;

    public AffinitiesClanFinanceModel(AccountBook accountBook)
    {
        _accountBook = accountBook;
    }

    public override int PartyGoldLowerThreshold => BaseModel.PartyGoldLowerThreshold;

    public override ExplainedNumber CalculateClanGoldChange(
        Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        ExplainedNumber goldChange = BaseModel.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
        Enter(ref goldChange, clan, takeIncome: true, takeExpenses: true);

        return goldChange;
    }

    public override ExplainedNumber CalculateClanIncome(
        Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        ExplainedNumber income = BaseModel.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);
        Enter(ref income, clan, takeIncome: true, takeExpenses: false);

        return income;
    }

    public override ExplainedNumber CalculateClanExpenses(
        Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        ExplainedNumber expenses = BaseModel.CalculateClanExpenses(clan, includeDescriptions, applyWithdrawals, includeDetails);
        Enter(ref expenses, clan, takeIncome: false, takeExpenses: true);

        return expenses;
    }

    public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false) =>
        BaseModel.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);

    public override int CalculateTownIncomeFromProjects(Town town) => BaseModel.CalculateTownIncomeFromProjects(town);

    public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals) =>
        BaseModel.CalculateNotableDailyGoldChange(hero, applyWithdrawals);

    public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false) =>
        BaseModel.CalculateVillageIncome(clan, village, applyWithdrawals);

    public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan) =>
        BaseModel.CalculateOwnerIncomeFromCaravan(caravan);

    public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop) =>
        BaseModel.CalculateOwnerIncomeFromWorkshop(workshop);

    public override float RevenueSmoothenFraction() => BaseModel.RevenueSmoothenFraction();

    private void Enter(ref ExplainedNumber number, Clan clan, bool takeIncome, bool takeExpenses)
    {
        foreach (AccountLine line in _accountBook.LinesOf(clan.StringId))
        {
            bool wanted = line.Amount > 0 ? takeIncome : takeExpenses;

            if (wanted)
            {
                number.Add(line.Amount, Labels[line.Kind]);
            }
        }
    }
}
