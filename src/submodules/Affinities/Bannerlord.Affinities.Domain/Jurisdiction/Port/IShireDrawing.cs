namespace Bannerlord.Affinities.Domain.Jurisdiction.Port;

/// <summary>
/// A drawing of the shires that is kept between askings. It is thrown away when another campaign
/// is taken up, so that the shires are drawn afresh from the world as it is there.
/// </summary>
public interface IShireDrawing
{
    void Forget();
}
