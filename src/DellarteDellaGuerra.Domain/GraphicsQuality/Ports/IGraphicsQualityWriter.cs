namespace DellarteDellaGuerra.Domain.GraphicsQuality.Ports
{
    public interface IGraphicsQualityWriter
    {
        /// <summary>Applies the levels and saves them to the player's engine config.</summary>
        void ApplyQualityLevels(GraphicsQualityLevels levels);
    }
}
