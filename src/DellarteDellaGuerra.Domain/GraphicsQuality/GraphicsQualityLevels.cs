using System.Collections.Generic;

namespace DellarteDellaGuerra.Domain.GraphicsQuality
{
    /// <summary>
    /// The texture, terrain and shader quality options, as the game stores them: 0 is Low, 1 is Medium, 2 is High.
    /// </summary>
    public readonly struct GraphicsQualityLevels
    {
        public int Texture { get; }
        public int Terrain { get; }
        public int Shader { get; }

        public GraphicsQualityLevels(int texture, int terrain, int shader)
        {
            Texture = texture;
            Terrain = terrain;
            Shader = shader;
        }

        /// <summary>The settings below <paramref name="minimum"/>, in the Options screen's order.</summary>
        public IReadOnlyList<GraphicsSetting> SettingsBelow(int minimum)
        {
            List<GraphicsSetting> settings = new List<GraphicsSetting>();

            if (Texture < minimum)
            {
                settings.Add(GraphicsSetting.Texture);
            }

            if (Terrain < minimum)
            {
                settings.Add(GraphicsSetting.Terrain);
            }

            if (Shader < minimum)
            {
                settings.Add(GraphicsSetting.Shader);
            }

            return settings;
        }
    }
}
