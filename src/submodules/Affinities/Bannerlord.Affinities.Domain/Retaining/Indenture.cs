namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// A retainer house bound to a lord's house for a yearly fee. A house serves one lord at a time.
/// </summary>
public record Indenture(string RetainerClanId, string LordClanId, int AnnualFee, float SealedDay);
