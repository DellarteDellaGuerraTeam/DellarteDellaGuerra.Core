namespace Bannerlord.Affinities.Domain.Talk;

/// <summary>
/// The numbers of the talk of the shire. Kept is how many rumours are remembered, the newest.
/// MostOfAKindADay is how many of one kind are spread on one day: a weekly round that fills a
/// score of bailiwicks would otherwise push every other kind of news out of the log.
/// MostADay is how many of all kinds are spread on one day, well under Kept, so that one busy day
/// never pushes out all the news of the days before it.
/// </summary>
public record RumourRules(int Kept = 60, int MostOfAKindADay = 4, int MostADay = 20);
