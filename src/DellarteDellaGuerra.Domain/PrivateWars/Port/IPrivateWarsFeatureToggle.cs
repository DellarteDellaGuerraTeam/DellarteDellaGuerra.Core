namespace DellarteDellaGuerra.Domain.PrivateWars.Port
{
    public interface IPrivateWarsFeatureToggle
    {
        bool IsPrivateWarsEnabled { get; }
    }
}
