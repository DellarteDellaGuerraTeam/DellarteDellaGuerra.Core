using System.Collections.Generic;

namespace Bannerlord.Affinities.Affairs;

/// <summary>
/// Every question the player may put to the head of a house in the talk of the shire, with the
/// answer he would give now, in the order the talk offers them. The news is only looked at, not
/// heard. For the console, so a test can read the talk without clicking through it.
/// </summary>
public sealed class LordTalkQuestions
{
    private readonly HouseQuestion _houseQuestion;
    private readonly MannerQuestion _mannerQuestion;
    private readonly ShireQuestion _shireQuestion;
    private readonly PlacesQuestion _placesQuestion;
    private readonly NewsQuestion _newsQuestion;
    private readonly OwnLordQuestion _ownLordQuestion;
    private readonly OwnManQuestion _ownManQuestion;

    public LordTalkQuestions(
        HouseQuestion houseQuestion,
        MannerQuestion mannerQuestion,
        ShireQuestion shireQuestion,
        PlacesQuestion placesQuestion,
        NewsQuestion newsQuestion,
        OwnLordQuestion ownLordQuestion,
        OwnManQuestion ownManQuestion)
    {
        _houseQuestion = houseQuestion;
        _mannerQuestion = mannerQuestion;
        _shireQuestion = shireQuestion;
        _placesQuestion = placesQuestion;
        _newsQuestion = newsQuestion;
        _ownLordQuestion = ownLordQuestion;
        _ownManQuestion = ownManQuestion;
    }

    public IReadOnlyList<(string Question, string Answer)> Asked(string clanId, bool lordIsFemale)
    {
        var asked = new List<(string Question, string Answer)>
        {
            (_houseQuestion.Line, _houseQuestion.Answer(clanId)),
            (_mannerQuestion.Line(clanId), _mannerQuestion.Answer(clanId)),
            (_shireQuestion.Line, _shireQuestion.Answer(clanId)),
            (_placesQuestion.Line, _placesQuestion.Answer(clanId)),
            (_newsQuestion.Line, _newsQuestion.Answer(clanId, hear: false))
        };

        if (_ownLordQuestion.Answer(clanId) is { } fromYourLord)
        {
            asked.Add((_ownLordQuestion.LineTo(lordIsFemale), fromYourLord));
        }

        if (_ownManQuestion.Answer(clanId) is { } fromYourMan)
        {
            asked.Add((_ownManQuestion.Line, fromYourMan));
        }

        return asked;
    }
}
