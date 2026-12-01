namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>A battle a retained house won at the side of the lord whose livery it wore that day.</summary>
public record SharedVictory(string RetainerClanId, string LordClanId, float Day);
