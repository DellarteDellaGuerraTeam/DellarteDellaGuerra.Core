using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Domain.Duties;
using Bannerlord.Affinities.Domain.Duties.Port;
using Bannerlord.Affinities.Domain.Offices;
using Bannerlord.Affinities.Domain.Offices.Port;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// One way of doing a duty as a window lists it: its id, its words (the act, then what it costs and
/// earns), whether it is open, why not, and why not in a few words.
/// </summary>
public readonly struct DutyChoiceShown
{
    public DutyChoiceShown(string id, string label, bool isOpen, string hint, string shortReason = "")
    {
        Id = id;
        Label = label;
        IsOpen = isOpen;
        Hint = hint;
        ShortReason = shortReason;
    }

    public string Id { get; }
    public string Label { get; }
    public bool IsOpen { get; }
    public string Hint { get; }
    public string ShortReason { get; }

    public WindowChoice InWindow => new(Id, Label, IsOpen, Hint, ShortReason);
}

/// <summary>
/// The player's duties as he meets them: the duty waiting at the settlement he is in, the window
/// that offers its ways with their costs and rewards, and doing it. A lord spoken of is "she" when
/// the lord is a lady.
/// </summary>
public sealed class DutyAffairs
{
    private readonly CampaignLookup _campaignLookup;
    private readonly IDutyRepository _dutyRepository;
    private readonly IOfficeRepository _officeRepository;
    private readonly DutyOptions _dutyOptions;
    private readonly DoDutyUseCase _doDutyUseCase;
    private readonly JudgeCaseUseCase _judgeCaseUseCase;
    private readonly DutyDischarge _dutyDischarge;
    private readonly DutyChoiceWords _dutyChoiceWords;
    private readonly DutyWords _dutyWords;
    private readonly Pronouns _pronouns;

    public DutyAffairs(
        CampaignLookup campaignLookup,
        IDutyRepository dutyRepository,
        IOfficeRepository officeRepository,
        DutyOptions dutyOptions,
        DoDutyUseCase doDutyUseCase,
        JudgeCaseUseCase judgeCaseUseCase,
        DutyDischarge dutyDischarge,
        DutyChoiceWords dutyChoiceWords,
        DutyWords dutyWords,
        Pronouns pronouns)
    {
        _campaignLookup = campaignLookup;
        _dutyRepository = dutyRepository;
        _officeRepository = officeRepository;
        _dutyOptions = dutyOptions;
        _doDutyUseCase = doDutyUseCase;
        _judgeCaseUseCase = judgeCaseUseCase;
        _dutyDischarge = dutyDischarge;
        _dutyChoiceWords = dutyChoiceWords;
        _dutyWords = dutyWords;
        _pronouns = pronouns;
    }

    /// <summary>The open duties of the offices the player still holds, with their offices.</summary>
    public IReadOnlyList<(Duty Duty, Office Office)> Open() => OpenOf(_campaignLookup.PlayerClanId);

    /// <summary>The open duties of the offices the house holds, with their offices, the soonest due first.</summary>
    public IReadOnlyList<(Duty Duty, Office Office)> OpenOf(string? clanId) =>
        _dutyRepository.All()
            .Select(duty => (Duty: duty, Office: _officeRepository.Find(duty.OfficeId)))
            .Where(pair => pair.Office is not null && pair.Office.HolderClanId == clanId)
            .Select(pair => (pair.Duty, pair.Office!))
            .OrderBy(pair => pair.Duty.DueDay)
            .ToList();

    /// <summary>
    /// The duty to be done at the settlement in the given place of those due there (0 for the
    /// soonest due, 1 for the next: one office lays one duty, and a house holds two offices at
    /// most), or null when there is none in that place.
    /// </summary>
    public (Duty Duty, Office Office)? DueAt(string settlementId, int place = 0)
    {
        IReadOnlyList<(Duty Duty, Office Office)> due = DueAtFor(_campaignLookup.PlayerClanId, settlementId);

        return place >= 0 && place < due.Count ? due[place] : null;
    }

    /// <summary>Every open duty of the house's offices to be done at the settlement, the soonest due first.</summary>
    public IReadOnlyList<(Duty Duty, Office Office)> DueAtFor(string? clanId, string settlementId) =>
        OpenOf(clanId).Where(pair => pair.Duty.PlaceId == settlementId).ToList();

    public string MenuOption(Duty duty, Office office) => _dutyWords.MenuOption(duty, office);

    public string Title(Duty duty, Office office) => _dutyChoiceWords.Title(office, duty);

    public string Text(Duty duty, Office office) =>
        Turned(duty, _dutyChoiceWords.Text(office, duty, duty.Case is not null && _judgeCaseUseCase.Leans(duty.Case, _campaignLookup.PlayerClanId!)));

    public IReadOnlyList<DutyChoiceShown> Choices(Duty duty, Office office)
    {
        string? patronId = _dutyDischarge.PatronOf(office, _campaignLookup.PlayerClanId!);

        return _dutyOptions.Of(duty, office, _campaignLookup.PlayerHeroId!)
            .Where(option => option.Choice != DutyChoice.Fight)
            .Select(option => new DutyChoiceShown(
                option.Choice.ToString(), Turned(duty, _dutyChoiceWords.Label(option, duty, patronId)), option.IsOpen,
                _dutyChoiceWords.Hint(option, duty), _dutyChoiceWords.ShortReason(option, duty)))
            .ToList();
    }

    public Outcome Do(string officeId, DutyChoice choice)
    {
        Duty? duty = _dutyRepository.Find(officeId);
        DutyResult result = _doDutyUseCase.Execute(
            _campaignLookup.PlayerHeroId!, _campaignLookup.PlayerClanId!, officeId, choice, _campaignLookup.Today);

        return result.Kind == DutyResultKind.Done
            ? new Outcome(true, duty is null ? _dutyChoiceWords.Done(result) : Turned(duty, _dutyChoiceWords.Done(result)))
            : new Outcome(false, _dutyChoiceWords.Refusal(result));
    }

    /// <summary>
    /// Does the duty of the field a fight the player won answers, and returns its words, or null
    /// when it answered none: then the fight is left to earn what any fight earns.
    /// </summary>
    public string? FoughtIn(FightWon? fight)
    {
        if (fight is not { Shire: { } shire } won || _campaignLookup.PlayerHeroId is null || _campaignLookup.PlayerClanId is null)
        {
            return null;
        }

        DutyResult? done = _doDutyUseCase.FoughtIn(
            _campaignLookup.PlayerHeroId, _campaignLookup.PlayerClanId, shire.Id, won.OverBandits, won.OverEnemies,
            _campaignLookup.Today, won.BeatenAtStart);

        return done is null ? null : _dutyChoiceWords.Done(done.Value);
    }

    /// <summary>Turns "he" and "his" to a lady's words when the lord the case speaks of is a lady.</summary>
    public string Turned(Duty duty, string text) =>
        duty.Case?.LordId is null ? text : _pronouns.For(_campaignLookup.Clan(duty.Case.LordId)?.Leader?.IsFemale == true, text);
}
