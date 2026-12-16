using System;
using System.Collections.Generic;
using DellarteDellaGuerra.Domain.GraphicsQuality.Ports;

namespace DellarteDellaGuerra.Domain.GraphicsQuality
{
    /// <summary>
    /// DADG needs at least Medium texture, terrain and shader quality.
    /// Before a campaign starts or a save loads, warns the player when any is lower and offers to raise it.
    /// </summary>
    public sealed class WarnLowGraphicsQuality
    {
        public const int MinimumQuality = 1;

        private readonly IGraphicsQualityReader _graphicsQualityReader;
        private readonly IGraphicsQualityWriter _graphicsQualityWriter;
        private readonly ILowGraphicsQualityWarning _lowGraphicsQualityWarning;
        private bool _declined;

        public WarnLowGraphicsQuality(IGraphicsQualityReader graphicsQualityReader,
            IGraphicsQualityWriter graphicsQualityWriter, ILowGraphicsQualityWarning lowGraphicsQualityWarning)
        {
            _graphicsQualityReader = graphicsQualityReader;
            _graphicsQualityWriter = graphicsQualityWriter;
            _lowGraphicsQualityWarning = lowGraphicsQualityWarning;
        }

        /// <summary>
        /// Runs <paramref name="startCampaign"/> at once when the quality is high enough, otherwise after the
        /// player answers the warning, whichever answer they give. Once the player says No, the warning stays
        /// away until the game is restarted.
        /// </summary>
        public void StartAfterQualityCheck(Action startCampaign)
        {
            GraphicsQualityLevels current = _graphicsQualityReader.ReadQualityLevels();
            IReadOnlyList<GraphicsSetting> lowSettings = current.SettingsBelow(MinimumQuality);

            if (_declined || lowSettings.Count == 0)
            {
                startCampaign();
                return;
            }

            // Only the settings below the minimum change; a High setting stays High.
            GraphicsQualityLevels raised = new GraphicsQualityLevels(
                Math.Max(current.Texture, MinimumQuality),
                Math.Max(current.Terrain, MinimumQuality),
                Math.Max(current.Shader, MinimumQuality));
            _lowGraphicsQualityWarning.ShowLowQualityWarning(lowSettings,
                () =>
                {
                    _graphicsQualityWriter.ApplyQualityLevels(raised);
                    startCampaign();
                },
                () =>
                {
                    _declined = true;
                    startCampaign();
                });
        }
    }
}
