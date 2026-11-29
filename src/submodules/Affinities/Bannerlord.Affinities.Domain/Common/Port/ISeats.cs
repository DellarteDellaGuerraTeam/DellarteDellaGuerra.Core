namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>The house that lords over a town, a castle or a village.</summary>
public interface ISeats
{
    string? LordClanOf(string settlementId);
}
