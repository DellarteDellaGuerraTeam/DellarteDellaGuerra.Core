using System;
using Bannerlord.Affinities.Api;
using Bannerlord.PrivateWars.Api;
using Bannerlord.PrivateWars.Domain.Port;

namespace DellarteDellaGuerra.Integration.Affinities;

/// <summary>
/// Describes DADG's world to the affinities module when a campaign starts: its shires and who
/// governs them, its peerage, its lesser gentry, its feudal allegiances, the baronies a lord can
/// promise, and its private wars. In return the affinities are laid over the feudal hierarchy the
/// private wars use.
/// </summary>
public sealed class AffinitiesFeatureInstaller
{
    private readonly IAffinitiesApi _affinitiesApi;
    private readonly IPrivateWarsApi _privateWarsApi;
    private readonly DadgShireProvider _dadgShireProvider;
    private readonly DadgPeerage _dadgPeerage;
    private readonly DadgLesserGentry _dadgLesserGentry;
    private readonly DadgBaronies _dadgBaronies;
    private readonly DadgFeuds _dadgFeuds;

    private bool _isListeningForWarsEnding;

    public AffinitiesFeatureInstaller(
        IAffinitiesApi affinitiesApi,
        IPrivateWarsApi privateWarsApi,
        DadgShireProvider dadgShireProvider,
        DadgPeerage dadgPeerage,
        DadgLesserGentry dadgLesserGentry,
        DadgBaronies dadgBaronies,
        DadgFeuds dadgFeuds)
    {
        _affinitiesApi = affinitiesApi;
        _privateWarsApi = privateWarsApi;
        _dadgShireProvider = dadgShireProvider;
        _dadgPeerage = dadgPeerage;
        _dadgLesserGentry = dadgLesserGentry;
        _dadgBaronies = dadgBaronies;
        _dadgFeuds = dadgFeuds;
    }

    /// <summary>Returns the hierarchy private wars should resolve their sides with.</summary>
    public IVersionedSuzerainProvider InstallCampaign(IVersionedSuzerainProvider feudalHierarchy)
    {
        _affinitiesApi.SetShires(_dadgShireProvider);
        _affinitiesApi.SetChurchLands(_dadgShireProvider.IsChurchLand);
        _affinitiesApi.SetPeerage(_dadgPeerage);
        _affinitiesApi.SetLesserGentry(_dadgLesserGentry);
        _affinitiesApi.SetOverlords(new DadgOverlords(feudalHierarchy));
        _affinitiesApi.SetBaronies(_dadgBaronies);
        _affinitiesApi.SetFeuds(_dadgFeuds);
        _affinitiesApi.SetPrivateHostilities(_privateWarsApi.AreEnemies);

        // The API outlives a campaign, so it is subscribed to once however many campaigns start.
        if (!_isListeningForWarsEnding)
        {
            _privateWarsApi.WarResolved += OnWarResolved;
            _isListeningForWarsEnding = true;
        }

        return new AffinitySuzerainProvider(feudalHierarchy, _affinitiesApi);
    }

    private void OnWarResolved(PrivateWarInfo war, PrivateWarOutcome outcome)
    {
        if (outcome == PrivateWarOutcome.WhitePeace)
        {
            _affinitiesApi.NotifyWarEnded(war.Id, Array.Empty<string>(), Array.Empty<string>());
            return;
        }

        bool attackerWon = outcome == PrivateWarOutcome.AttackerVictory;
        _affinitiesApi.NotifyWarEnded(
            war.Id,
            new[] { attackerWon ? war.AttackerClanId : war.DefenderClanId },
            new[] { attackerWon ? war.DefenderClanId : war.AttackerClanId });
    }
}
