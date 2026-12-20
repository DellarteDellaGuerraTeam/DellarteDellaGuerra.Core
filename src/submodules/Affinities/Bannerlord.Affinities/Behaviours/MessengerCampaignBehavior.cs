using System.Collections.Generic;
using System.Linq;
using Bannerlord.Affinities.Adapters;
using Bannerlord.Affinities.Affairs;
using Bannerlord.Affinities.Domain.Quarrels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace Bannerlord.Affinities.Behaviours;

/// <summary>
/// Brings the waiting messengers to the player, one at a time, at an hour when he can hear them:
/// on the open map or in the menu of a settlement he is in, never in a battle, a conversation or
/// over another question (see <see cref="MessengerMoment"/>). The hour only marks that one may be
/// heard; he is raised at the next application frame, outside the campaign tick, and only if the
/// moment still serves then. A messenger is kept, and saved, until he is answered or his matter
/// lapses; sent away with "Not yet" he comes back after a day, or after the days his matter says.
/// Each week a house that would take the player's fee may send to say so.
/// </summary>
public sealed class MessengerCampaignBehavior : CampaignBehaviorBase
{
    private readonly Muster _muster;
    private readonly CampaignLookup _campaignLookup;
    private readonly MessengerMoment _messengerMoment;
    private readonly MessengerDesk _messengerDesk;
    private readonly SuitorMessengerUseCase _suitorMessengerUseCase;
    private readonly Notifier _notifier;

    private int? _showingId;
    private bool _suitorDue;
    private bool _raiseHeld;

    public MessengerCampaignBehavior(
        Muster muster,
        CampaignLookup campaignLookup,
        MessengerMoment messengerMoment,
        MessengerDesk messengerDesk,
        SuitorMessengerUseCase suitorMessengerUseCase,
        Notifier notifier)
    {
        _muster = muster;
        _campaignLookup = campaignLookup;
        _messengerMoment = messengerMoment;
        _messengerDesk = messengerDesk;
        _suitorMessengerUseCase = suitorMessengerUseCase;
        _notifier = notifier;
    }

    public override void RegisterEvents()
    {
        CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, () => _suitorDue = true);
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    private void OnHourlyTick()
    {
        string? playerClanId = _campaignLookup.PlayerClanId;

        if (!_muster.IsReady || playerClanId is null)
        {
            return;
        }

        // Asked an hour after the weekly round, when houses have changed lords and the Affinity page lists its suitors anew.
        if (_suitorDue)
        {
            _suitorDue = false;
            _suitorMessengerUseCase.Send(playerClanId, _campaignLookup.Today);
        }

        // A messenger whose window closed without an answer (a load, a scene change) waits to be shown again.
        if (_showingId is not null && !InformationManager.IsAnyInquiryActive())
        {
            _showingId = null;
        }

        if (_showingId is null && !_raiseHeld)
        {
            _raiseHeld = true;
            _notifier.AtNextFrame(() => RaiseIfNow(playerClanId));
        }
    }

    private void RaiseIfNow(string playerClanId)
    {
        _raiseHeld = false;

        if (_showingId is null && _messengerMoment.IsNow())
        {
            ShowNext(playerClanId);
        }
    }

    private void ShowNext(string playerClanId)
    {
        (Messenger Messenger, MessengerShown Shown)? next = _messengerDesk.Next(playerClanId, _campaignLookup.Today);

        if (next is null)
        {
            return;
        }

        (Messenger messenger, MessengerShown shown) = next.Value;
        List<(string Id, string Label, bool IsOpen, string Hint)> choices = shown.Choices
            .Select(choice => (choice.Id, choice.Label, choice.IsOpen, choice.Hint))
            .ToList();
        _showingId = messenger.Id;

        _notifier.Choose(
            shown.Title, shown.Text, choices, "So be it", shown.Leave,
            choiceId => Answer(messenger.Id, choiceId, playerClanId),
            () => Hold(messenger.Id, shown.LeaveHoldDays));
    }

    private void Answer(int messengerId, string choiceId, string playerClanId)
    {
        _showingId = null;
        MessengerAnswer? answer = _messengerDesk.Answer(messengerId, choiceId, playerClanId, _campaignLookup.Today);

        if (answer is not null)
        {
            _notifier.Show(answer.Value.Outcome);
        }
    }

    private void Hold(int messengerId, float? days)
    {
        _showingId = null;
        _messengerDesk.Hold(messengerId, _campaignLookup.Today, days);
        _notifier.Log(days is null ? "The messenger will wait on your answer, and come again tomorrow."
            : "The messenger will wait on your answer, and come again in " + days.Value.ToString("0") + " days.");
    }
}
