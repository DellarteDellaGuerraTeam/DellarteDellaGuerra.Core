using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Accounts;
using Bannerlord.Affinities.Domain.Estates;
using Bannerlord.Affinities.Domain.Jurisdiction;
using Bannerlord.Affinities.Domain.Jurisdiction.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Retaining;
using Bannerlord.Affinities.Domain.Standing;
using Bannerlord.Affinities.Registry;
using Bannerlord.Affinities.Spi;
using Microsoft.Extensions.Logging;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Sets the world up once the campaign and the host are both ready: surveys the manors and the
/// offices, enrols the player on the ladder and, the first time only, places the lesser gentry,
/// seeds the affinities and fills the offices. It does nothing until the shires are known, so it is safe to call early
/// and often.
/// </summary>
public sealed class Muster : ISavedState
{
    private readonly CampaignLookup _campaignLookup;
    private readonly ShireMap _shireMap;
    private readonly IShireAuthority _shireAuthority;
    private readonly HostChurchLands _hostChurchLands;
    private readonly ManorSurvey _manorSurvey;
    private readonly OfficeSurvey _officeSurvey;
    private readonly SeesKeepOfficersUseCase _seesKeepOfficersUseCase;
    private readonly SeedStandingsUseCase _seedStandingsUseCase;
    private readonly SeedAffinitiesUseCase _seedAffinitiesUseCase;
    private readonly FillVacanciesUseCase _fillVacanciesUseCase;
    private readonly CloseDayUseCase _closeDayUseCase;
    private readonly LadderAffairs _ladderAffairs;
    private readonly OfficeTidings _officeTidings;
    private readonly ILogger<Muster> _logger;

    private bool _seeded;
    private bool _surveyedThisSession;

    public Muster(
        CampaignLookup campaignLookup,
        ShireMap shireMap,
        IShireAuthority shireAuthority,
        HostChurchLands hostChurchLands,
        ManorSurvey manorSurvey,
        OfficeSurvey officeSurvey,
        SeesKeepOfficersUseCase seesKeepOfficersUseCase,
        SeedStandingsUseCase seedStandingsUseCase,
        SeedAffinitiesUseCase seedAffinitiesUseCase,
        FillVacanciesUseCase fillVacanciesUseCase,
        CloseDayUseCase closeDayUseCase,
        LadderAffairs ladderAffairs,
        OfficeTidings officeTidings,
        ILogger<Muster> logger)
    {
        _campaignLookup = campaignLookup;
        _shireMap = shireMap;
        _shireAuthority = shireAuthority;
        _hostChurchLands = hostChurchLands;
        _manorSurvey = manorSurvey;
        _officeSurvey = officeSurvey;
        _seesKeepOfficersUseCase = seesKeepOfficersUseCase;
        _seedStandingsUseCase = seedStandingsUseCase;
        _seedAffinitiesUseCase = seedAffinitiesUseCase;
        _fillVacanciesUseCase = fillVacanciesUseCase;
        _closeDayUseCase = closeDayUseCase;
        _ladderAffairs = ladderAffairs;
        _officeTidings = officeTidings;
        _logger = logger;
    }

    public string Key => "AffinitiesMuster";

    public bool IsReady => _surveyedThisSession;

    public void Run()
    {
        IReadOnlyList<Shire> shires = _shireMap.All();

        if (_surveyedThisSession || shires.Count == 0)
        {
            return;
        }

        _ladderAffairs.EnrolPlayer();
        int manors = _manorSurvey.Execute(Villages());
        int offices = _officeSurvey.Execute(shires);
        IReadOnlyList<Office> withdrawn = _officeSurvey.Withdraw(shires);
        int kept = _seesKeepOfficersUseCase.Execute();
        _surveyedThisSession = true;

        foreach (Office office in withdrawn)
        {
            _officeTidings.Tell(new Vacancy(office, VacancyReason.Withdrawn));
        }

        if (!_shireAuthority.IsAuthoritative())
        {
            _logger.LogWarning(
                "Affinities: no office is withdrawn. The host could not read what it draws the shires from, "
                + "so an office missing from this drawing may not be missing from the map.");
        }

        if (!_seeded)
        {
            // The esquires are placed first, so that the indentures are sealed at an esquire's fee.
            int esquires = _seedStandingsUseCase.Execute(_campaignLookup.PlayerClanId, _campaignLookup.Today);
            int indentures = _seedAffinitiesUseCase.Execute(_campaignLookup.Today);
            int filled = _fillVacanciesUseCase.Execute(_campaignLookup.Today, _campaignLookup.PlayerClanId).Count;
            _seeded = true;
            _logger.LogInformation(
                "Affinities seeded: {Esquires} houses placed as esquire's houses, {Indentures} indentures sealed, "
                + "{Filled} offices filled.",
                esquires, indentures, filled);
        }

        _closeDayUseCase.DrawUp(_campaignLookup.Today);
        _logger.LogInformation(
            "Affinities mustered: {Shires} shires, {Manors} new manors, {Offices} new offices, "
            + "{Kept} officers kept by the sees their offices passed to, "
            + "{Withdrawn} offices withdrawn that no shire yields any more.",
            shires.Count, manors, offices, kept, withdrawn.Count);
    }

    public List<string> Write() => new() { _seeded ? "1" : "0" };

    public void Read(List<string> lines)
    {
        _seeded = lines.Count > 0 && lines[0] == "1";
        _surveyedThisSession = false;
    }

    private List<VillageFacts> Villages() =>
        Settlement.All
            .Where(settlement => settlement.IsVillage)
            .Select(settlement => new VillageFacts(
                settlement.StringId,
                settlement.Name.ToString(),
                (int)settlement.Village.Hearth,
                _hostChurchLands.IsChurchLand(settlement.StringId)))
            .ToList();
}
