namespace Bannerlord.Affinities.Domain.Common.Port;

/// <summary>Who heads a house, and which house a hero belongs to.</summary>
public interface IHouseholds
{
    string? HeadOf(string clanId);
    string? ClanOf(string heroId);
}
