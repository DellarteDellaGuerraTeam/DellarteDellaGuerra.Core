using Bannerlord.Affinities.Domain.Quarrels;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// A house that would take the player's fee sends to say so. "Take ... into your livery" retains it
/// as the Affinity page's button does, with the same refusals, and is greyed with the reason when
/// one stands (a retaining refused leaves the messenger waiting); "Refuse" sends it away for four
/// weeks; "Let ... wait" leaves it on the page, and it does not send again for four weeks. A house
/// that would no longer take his fee when the messenger is heard goes unheard.
/// </summary>
public sealed class SuitorMessengers : IMessengerMatter
{
    public const string Take = "Take";
    public const string Refuse = "Refuse";
    public const string Wait = "Wait";

    private readonly SuitorMessengerUseCase _suitorMessengerUseCase;
    private readonly LordshipAffairs _lordshipAffairs;
    private readonly Names _names;

    public SuitorMessengers(SuitorMessengerUseCase suitorMessengerUseCase, LordshipAffairs lordshipAffairs, Names names)
    {
        _suitorMessengerUseCase = suitorMessengerUseCase;
        _lordshipAffairs = lordshipAffairs;
        _names = names;
    }

    public bool Handles(MessengerKind kind) => kind == MessengerKind.SuitorSeeksFee;

    public MessengerShown? Show(Messenger messenger, string playerClanId, float day)
    {
        string suitorId = messenger.SubjectId;

        if (!_suitorMessengerUseCase.StillSeeks(suitorId, playerClanId))
        {
            return null;
        }

        string suitor = _names.Patron(suitorId);
        string? whyNot = _lordshipAffairs.WhyNotRetain(suitorId, playerClanId);
        string text = suitor + " sends to say they would wear your livery, for a fee of " + _lordshipAffairs.FeeOf(suitorId)
                      + " denars a year. To retain them you must show them a season's fee in gold.";
        var choices = new[]
        {
            new MessengerChoice(Take, "Take " + suitor + " into your livery", whyNot is null, whyNot ?? ""),
            new MessengerChoice(Refuse, "Refuse " + suitor, true, ""),
            new MessengerChoice(Wait, "Let " + suitor + " wait: they stay among the houses that would take your fee", true, "")
        };

        return new MessengerShown("A house seeks your fee", text, choices, "Not yet");
    }

    public MessengerAnswer Answer(Messenger messenger, string choiceId, string playerClanId, float day)
    {
        string suitorId = messenger.SubjectId;
        string suitor = _names.Patron(suitorId);

        if (choiceId == Refuse)
        {
            _suitorMessengerUseCase.Refuse(suitorId, day);

            return new MessengerAnswer(new Outcome(true, "You refuse " + suitor + "."), true);
        }

        if (choiceId == Wait)
        {
            _suitorMessengerUseCase.LetWait(suitorId, day);

            return new MessengerAnswer(new Outcome(true, suitor + " waits on your answer. Your ledger lists them among the houses that would take your fee."), true);
        }

        Outcome retained = _lordshipAffairs.Retain(suitorId);

        return new MessengerAnswer(retained, retained.Succeeded);
    }
}
