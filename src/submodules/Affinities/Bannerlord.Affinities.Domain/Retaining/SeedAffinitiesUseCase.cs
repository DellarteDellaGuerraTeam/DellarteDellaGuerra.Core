using Bannerlord.Affinities.Domain.Retaining.Port;

namespace Bannerlord.Affinities.Domain.Retaining;

/// <summary>
/// Opens a campaign with the affinities already standing: every house the host says looks to a
/// greater house is retained by it.
/// </summary>
public sealed class SeedAffinitiesUseCase
{
    private readonly IOverlords _overlords;
    private readonly SealIndentureUseCase _sealIndentureUseCase;

    public SeedAffinitiesUseCase(IOverlords overlords, SealIndentureUseCase sealIndentureUseCase)
    {
        _overlords = overlords;
        _sealIndentureUseCase = sealIndentureUseCase;
    }

    /// <summary>Returns how many indentures were sealed.</summary>
    public int Execute(float day)
    {
        int sealedCount = 0;

        foreach (string clanId in _overlords.GetHouses())
        {
            string? overlordClanId = _overlords.OverlordOf(clanId);

            if (overlordClanId is null)
            {
                continue;
            }

            if (_sealIndentureUseCase.Execute(clanId, overlordClanId, day) == IndentureResult.Sealed)
            {
                sealedCount++;
            }
        }

        return sealedCount;
    }
}
