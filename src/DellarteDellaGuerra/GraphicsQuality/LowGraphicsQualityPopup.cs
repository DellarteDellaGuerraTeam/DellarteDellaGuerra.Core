using System;
using System.Collections.Generic;
using System.Linq;
using DellarteDellaGuerra.Domain.GraphicsQuality;
using DellarteDellaGuerra.Domain.GraphicsQuality.Ports;
using TaleWorlds.Core;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.GraphicsQuality
{
    /// <summary>
    /// The brown inquiry popup that names the settings below the minimum and offers to raise them.
    /// </summary>
    public class LowGraphicsQualityPopup : ILowGraphicsQualityWarning
    {
        public void ShowLowQualityWarning(IReadOnlyList<GraphicsSetting> lowSettings, Action raiseToMinimum,
            Action keepSettings)
        {
            // "Texture Quality", "Texture Quality and Shader Quality", "A, B and C".
            TextObject text = FindText("str_dadg_low_graphics_text");
            text.SetTextVariable("SETTINGS",
                GameTexts.GameTextHelper.MergeTextObjectsWithComma(lowSettings.Select(OptionName).ToList(), true));

            // No title, like vanilla's own short yes/no questions.
            InformationManager.ShowInquiry(new InquiryData(string.Empty,
                text + "\n\n" + FindText("str_dadg_low_graphics_question"),
                true, true,
                FindText("str_dadg_low_graphics_raise").ToString(),
                FindText("str_dadg_low_graphics_keep").ToString(),
                raiseToMinimum, keepSettings));
        }

        // The strings live in the content module's global_strings.xml.
        private static TextObject FindText(string id) => Module.CurrentModule.GlobalTextManager.FindText(id);

        // The Options screen's own names, so they match what the player sees there.
        private static TextObject OptionName(GraphicsSetting setting) =>
            Module.CurrentModule.GlobalTextManager.FindText("str_options_type", OptionType(setting).ToString());

        private static NativeOptions.NativeOptionsType OptionType(GraphicsSetting setting) => setting switch
        {
            GraphicsSetting.Texture => NativeOptions.NativeOptionsType.TextureQuality,
            GraphicsSetting.Terrain => NativeOptions.NativeOptionsType.TerrainQuality,
            GraphicsSetting.Shader => NativeOptions.NativeOptionsType.ShaderQuality,
            _ => throw new ArgumentOutOfRangeException(nameof(setting))
        };
    }
}
