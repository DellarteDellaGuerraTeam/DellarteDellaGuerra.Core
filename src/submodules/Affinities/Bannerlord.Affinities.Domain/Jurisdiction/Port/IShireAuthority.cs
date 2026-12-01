namespace Bannerlord.Affinities.Domain.Jurisdiction.Port;

/// <summary>
/// Whether the shires as drawn are all the map yields. A host that could not read what it draws
/// them from, and drew them plain in its place, says no: an office missing from such a drawing
/// may only be missing from the drawing, and is not withdrawn.
/// </summary>
public interface IShireAuthority
{
    bool IsAuthoritative();
}
