using System;
using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.GraphicsQuality.Ports
{
    public interface ILowGraphicsQualityWarning
    {
        /// <summary>
        /// Tells the player which settings are too low. <paramref name="raiseToMinimum"/> runs if they accept the
        /// fix, <paramref name="keepSettings"/> if they decline it.
        /// </summary>
        void ShowLowQualityWarning(IReadOnlyList<GraphicsSetting> lowSettings, Action raiseToMinimum,
            Action keepSettings);
    }
}
