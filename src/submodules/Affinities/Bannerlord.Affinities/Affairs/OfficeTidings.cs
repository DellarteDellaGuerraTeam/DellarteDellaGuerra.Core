using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Offices;

namespace Bannerlord.Affinities.Affairs;

/// <summary>Tells the player of an office he has lost before its term ran out, and why.</summary>
public sealed class OfficeTidings
{
    private readonly CampaignLookup _campaignLookup;
    private readonly Notifier _notifier;
    private readonly Names _names;

    public OfficeTidings(CampaignLookup campaignLookup, Notifier notifier, Names names)
    {
        _campaignLookup = campaignLookup;
        _notifier = notifier;
        _names = names;
    }

    /// <summary>Says nothing when the office was another's.</summary>
    public void Tell(Vacancy vacancy)
    {
        if (vacancy.Office.HolderClanId != _campaignLookup.PlayerClanId)
        {
            return;
        }

        _notifier.Announce("You are no longer " + _names.Office(vacancy.Office) + ": " + Why(vacancy.Reason));
    }

    private string Why(VacancyReason reason) =>
        reason == VacancyReason.NewPatron ? "the office is in another's gift now." :
        reason == VacancyReason.AtWarWithPatron ? "you are at war with its patron." :
        reason == VacancyReason.DegreeLost ? "your house is no longer of the degree it asks." :
        reason == VacancyReason.Withdrawn ? "the office is no more." :
        "your house is no more.";
}
