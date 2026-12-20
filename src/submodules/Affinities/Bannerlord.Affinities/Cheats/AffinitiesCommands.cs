using System;
using System.Collections.Generic;
using Bannerlord.Affinities.Behaviours;
using Bannerlord.Affinities.DI;
using Microsoft.Extensions.DependencyInjection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.Cheats;

/// <summary>
/// The <c>affinities.*</c> console commands, for testing. Each is a thin shell over a console class
/// from the container: <c>affinities.page</c> and <c>affinities.press</c> read and work the ledger
/// as the screen does, the rest set the stage or list the world.
/// </summary>
public static class AffinitiesCommands
{
    [CommandLineFunctionality.CommandLineArgumentFunction("status", "affinities")]
    public static string Status(List<string> args) => With<LedgerConsole>(console => console.Status());

    [CommandLineFunctionality.CommandLineArgumentFunction("page", "affinities")]
    public static string Page(List<string> args) => With<LedgerConsole>(console => console.Page(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("press", "affinities")]
    public static string Press(List<string> args) => With<LedgerConsole>(console => console.Press(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("open_ledger", "affinities")]
    public static string OpenLedger(List<string> args) => With<LedgerConsole>(console => console.Open(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("lord", "affinities")]
    public static string Lord(List<string> args) => With<LordConsole>(console => console.Ask(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("set_rank", "affinities")]
    public static string SetRank(List<string> args) => With<HouseConsole>(console => console.SetRank(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("set_house_rank", "affinities")]
    public static string SetHouseRank(List<string> args) => With<HouseConsole>(console => console.SetHouseRank(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("house_victory", "affinities")]
    public static string HouseVictory(List<string> args) => With<HouseConsole>(console => console.HouseVictory(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("houses", "affinities")]
    public static string Houses(List<string> args) => With<HouseConsole>(console => console.Houses(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("add_days_served", "affinities")]
    public static string AddDaysServed(List<string> args) => With<ServiceConsole>(console => console.AddDaysServed(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("set_favour", "affinities")]
    public static string SetFavour(List<string> args) => With<FavourConsole>(console => console.SetFavour(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("set_good_lordship", "affinities")]
    public static string SetGoodLordship(List<string> args) => With<FavourConsole>(console => console.SetGoodLordship(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("grant_manor", "affinities")]
    public static string GrantManor(List<string> args) => With<FixtureConsole>(console => console.GrantManor(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("deed", "affinities")]
    public static string Deed(List<string> args) => With<FavourConsole>(console => console.Deed(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("victory", "affinities")]
    public static string Victory(List<string> args) => With<FavourConsole>(console => console.Victory(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("draw_accounts", "affinities")]
    public static string DrawAccounts(List<string> args) => With<FixtureConsole>(console => console.DrawAccounts());

    [CommandLineFunctionality.CommandLineArgumentFunction("settle_war", "affinities")]
    public static string SettleWar(List<string> args) => With<FixtureConsole>(console => console.SettleWar(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("succession", "affinities")]
    public static string Succession(List<string> args) => With<FixtureConsole>(console => console.Succession(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("shires", "affinities")]
    public static string Shires(List<string> args) => With<SurveyConsole>(console => console.Shires());

    [CommandLineFunctionality.CommandLineArgumentFunction("manors", "affinities")]
    public static string Manors(List<string> args) => With<SurveyConsole>(console => console.Manors(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("offices", "affinities")]
    public static string Offices(List<string> args) => With<SurveyConsole>(console => console.Offices(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("affinities", "affinities")]
    public static string Affinities(List<string> args) => With<SurveyConsole>(console => console.Affinities(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("accounts", "affinities")]
    public static string Accounts(List<string> args) => With<SurveyConsole>(console => console.Accounts(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("battles", "affinities")]
    public static string Battles(List<string> args) => With<FieldConsole>(console => console.Battles());

    [CommandLineFunctionality.CommandLineArgumentFunction("go_to", "affinities")]
    public static string GoTo(List<string> args) => With<FieldConsole>(console => console.GoTo(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("bring", "affinities")]
    public static string Bring(List<string> args) => With<FieldConsole>(console => console.Bring(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("to_main_menu", "affinities")]
    public static string ToMainMenu(List<string> args) => With<FieldConsole>(console => console.ToMainMenu());

    [CommandLineFunctionality.CommandLineArgumentFunction("rumours", "affinities")]
    public static string Rumours(List<string> args) => With<TalkConsole>(console => console.Rumours());

    [CommandLineFunctionality.CommandLineArgumentFunction("rumour_add", "affinities")]
    public static string RumourAdd(List<string> args) => With<TalkConsole>(console => console.Add(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("talk", "affinities")]
    public static string Talk(List<string> args) => With<TalkConsole>(console => console.Talk(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("party_lines", "affinities")]
    public static string PartyLines(List<string> args) => With<SeenConsole>(console => console.PartyLines(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("seat_lines", "affinities")]
    public static string SeatLines(List<string> args) => With<SeenConsole>(console => console.SeatLines(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("who_holds", "affinities")]
    public static string WhoHolds(List<string> args) => With<SeenConsole>(console => console.WhoHolds(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("duty_lay", "affinities")]
    public static string DutyLay(List<string> args) => With<DutyConsole>(console => console.Lay(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("duties", "affinities")]
    public static string Duties(List<string> args) => With<DutyConsole>(console => console.Duties());

    [CommandLineFunctionality.CommandLineArgumentFunction("duty_do", "affinities")]
    public static string DutyDo(List<string> args) => With<DutyConsole>(console => console.Do(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("duty_lapse", "affinities")]
    public static string DutyLapse(List<string> args) => With<DutyConsole>(console => console.Lapse(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("muster_call", "affinities")]
    public static string CallMuster(List<string> args) => With<MusterConsole>(console => console.Call(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("muster_end", "affinities")]
    public static string EndMuster(List<string> args) => With<MusterConsole>(console => console.End(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("musters", "affinities")]
    public static string Musters(List<string> args) => With<MusterConsole>(console => console.Musters());

    [CommandLineFunctionality.CommandLineArgumentFunction("quarrel_start", "affinities")]
    public static string QuarrelStart(List<string> args) => With<QuarrelConsole>(console => console.Start(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("quarrel_draw", "affinities")]
    public static string QuarrelDraw(List<string> args) => With<QuarrelConsole>(console => console.Draw());

    [CommandLineFunctionality.CommandLineArgumentFunction("quarrels", "affinities")]
    public static string Quarrels(List<string> args) => With<QuarrelConsole>(console => console.Quarrels());

    [CommandLineFunctionality.CommandLineArgumentFunction("quarrel_settle", "affinities")]
    public static string QuarrelSettle(List<string> args) => With<QuarrelConsole>(console => console.Settle(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("offer_now", "affinities")]
    public static string OfferNow(List<string> args) => With<MessengerConsole>(console => console.OfferNow(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("messengers", "affinities")]
    public static string Messengers(List<string> args) => With<MessengerConsole>(console => console.Messengers());

    [CommandLineFunctionality.CommandLineArgumentFunction("messenger_answer", "affinities")]
    public static string MessengerAnswer(List<string> args) => With<MessengerConsole>(console => console.Answer(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("messenger_recall", "affinities")]
    public static string MessengerRecall(List<string> args) => With<MessengerConsole>(console => console.Recall(args));

    [CommandLineFunctionality.CommandLineArgumentFunction("window", "affinities")]
    public static string Window(List<string> args) => With<WindowConsole>(console => console.Window());

    [CommandLineFunctionality.CommandLineArgumentFunction("window_answer", "affinities")]
    public static string WindowAnswer(List<string> args) => With<WindowConsole>(console => console.Answer(args));

    private static string With<TConsole>(Func<TConsole, string> command) where TConsole : class
    {
        IServiceProvider? services = AffinitiesRuntimeServices.Current;

        if (services is null || Campaign.Current is null || Hero.MainHero is null)
        {
            return "Load a campaign first.";
        }

        if (!services.GetRequiredService<Muster>().IsReady)
        {
            return "The shires have not been mustered yet. Let a moment of campaign time pass.";
        }

        try
        {
            return command(services.GetRequiredService<TConsole>());
        }
        catch (Exception exception)
        {
            return "FAILED: " + exception;
        }
    }
}
