namespace Bannerlord.Affinities.Domain.Duties.Port;

/// <summary>
/// The food in a hero's baggage and the men of his party who can be spared: his healthy common
/// soldiers, never his companions or any other hero. Handing over puts them in the settlement's
/// stores or garrison.
/// </summary>
public interface IProvisions
{
    int FoodOf(string heroId);
    int MenOf(string heroId);
    void HandOverFood(string heroId, string settlementId, int amount);
    void HandOverMen(string heroId, string settlementId, int amount);
}
