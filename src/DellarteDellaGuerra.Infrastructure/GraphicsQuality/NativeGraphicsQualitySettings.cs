using DellarteDellaGuerra.Domain.Common.Logging.Port;
using DellarteDellaGuerra.Domain.GraphicsQuality;
using DellarteDellaGuerra.Domain.GraphicsQuality.Ports;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;

namespace DellarteDellaGuerra.Infrastructure.GraphicsQuality;

/// <summary>
/// Reads and writes texture, terrain and shader quality in the engine config, the same way the Options screen does.
/// </summary>
public sealed class NativeGraphicsQualitySettings : IGraphicsQualityReader, IGraphicsQualityWriter
{
    private readonly ILogger _logger;

    public NativeGraphicsQualitySettings(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<NativeGraphicsQualitySettings>();
    }

    public GraphicsQualityLevels ReadQualityLevels() =>
        new((int)NativeOptions.GetConfig(NativeOptions.NativeOptionsType.TextureQuality),
            (int)NativeOptions.GetConfig(NativeOptions.NativeOptionsType.TerrainQuality),
            (int)NativeOptions.GetConfig(NativeOptions.NativeOptionsType.ShaderQuality));

    public void ApplyQualityLevels(GraphicsQualityLevels levels)
    {
        NativeOptions.SetConfig(NativeOptions.NativeOptionsType.TextureQuality, levels.Texture);
        NativeOptions.SetConfig(NativeOptions.NativeOptionsType.TerrainQuality, levels.Terrain);
        NativeOptions.SetConfig(NativeOptions.NativeOptionsType.ShaderQuality, levels.Shader);

        // The Options screen marks the overall preset Custom once one setting departs from it.
        NativeOptions.SetConfig(NativeOptions.NativeOptionsType.OverAll, (float)NativeOptions.ConfigQuality.GFXCustom);

        NativeOptions.Apply(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        SaveResult saveResult = NativeOptions.SaveConfig();

        GraphicsQualityLevels saved = ReadQualityLevels();
        _logger.Info($"Graphics quality raised: asked texture={levels.Texture} terrain={levels.Terrain} " +
                     $"shader={levels.Shader}, now texture={saved.Texture} terrain={saved.Terrain} " +
                     $"shader={saved.Shader}, save={saveResult}");
    }
}
