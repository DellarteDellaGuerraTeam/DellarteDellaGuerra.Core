using DellarteDellaGuerra.Domain.GraphicsQuality;
using DellarteDellaGuerra.Domain.GraphicsQuality.Ports;

namespace DellarteDellaGuerra.Domain.Tests.GraphicsQuality
{
    public class WarnLowGraphicsQualityTests
    {
        private const int Low = 0;
        private const int Medium = 1;
        private const int High = 2;

        [Theory]
        [InlineData(Medium, Medium, Medium)]
        [InlineData(High, Medium, Medium)]
        [InlineData(Medium, High, Medium)]
        [InlineData(Medium, Medium, High)]
        public void StartAfterQualityCheck_AtLeastMedium_StartsWithoutWarning(int texture, int terrain, int shader)
        {
            FakeWarning warning = new FakeWarning();
            int starts = 0;
            WarnLowGraphicsQuality useCase = CreateUseCase(new GraphicsQualityLevels(texture, terrain, shader),
                new FakeWriter(), warning);

            useCase.StartAfterQualityCheck(() => starts++);

            Assert.Equal(1, starts);
            Assert.Null(warning.Shown);
        }

        [Fact]
        public void StartAfterQualityCheck_AnyLow_WarnsBeforeStarting()
        {
            FakeWarning warning = new FakeWarning();
            int starts = 0;
            WarnLowGraphicsQuality useCase = CreateUseCase(new GraphicsQualityLevels(Low, Medium, Medium),
                new FakeWriter(), warning);

            useCase.StartAfterQualityCheck(() => starts++);

            Assert.NotNull(warning.Shown);
            Assert.Equal(0, starts);
        }

        public static TheoryData<int, int, int, GraphicsSetting[]> LowSettingsCases => new()
        {
            { Low, Medium, Medium, new[] { GraphicsSetting.Texture } },
            { High, Low, Medium, new[] { GraphicsSetting.Terrain } },
            { Medium, High, Low, new[] { GraphicsSetting.Shader } },
            { Low, High, Low, new[] { GraphicsSetting.Texture, GraphicsSetting.Shader } },
            { Low, Low, Low, new[] { GraphicsSetting.Texture, GraphicsSetting.Terrain, GraphicsSetting.Shader } },
        };

        [Theory]
        [MemberData(nameof(LowSettingsCases))]
        public void StartAfterQualityCheck_SomeLow_NamesOnlyTheLowSettings(int texture, int terrain, int shader,
            GraphicsSetting[] expected)
        {
            FakeWarning warning = new FakeWarning();
            WarnLowGraphicsQuality useCase = CreateUseCase(new GraphicsQualityLevels(texture, terrain, shader),
                new FakeWriter(), warning);

            useCase.StartAfterQualityCheck(() => { });

            Assert.Equal(expected, warning.Shown);
        }

        [Fact]
        public void StartAfterQualityCheck_PlayerKeepsSettings_StartsWithoutWriting()
        {
            FakeWriter writer = new FakeWriter();
            FakeWarning warning = new FakeWarning();
            int starts = 0;
            WarnLowGraphicsQuality useCase = CreateUseCase(new GraphicsQualityLevels(Low, Low, Low), writer, warning);

            useCase.StartAfterQualityCheck(() => starts++);
            warning.KeepSettings!();

            Assert.Null(writer.Applied);
            Assert.Equal(1, starts);
        }

        [Fact]
        public void StartAfterQualityCheck_PlayerKeptSettingsBefore_StartsWithoutWarningAgain()
        {
            FakeWarning warning = new FakeWarning();
            int starts = 0;
            WarnLowGraphicsQuality useCase = CreateUseCase(new GraphicsQualityLevels(Low, Low, Low), new FakeWriter(),
                warning);
            useCase.StartAfterQualityCheck(() => starts++);
            warning.KeepSettings!();

            useCase.StartAfterQualityCheck(() => starts++);

            Assert.Equal(1, warning.ShownCount);
            Assert.Equal(2, starts);
        }

        [Theory]
        [InlineData(Low, Low, Low, Medium, Medium, Medium)]
        [InlineData(Low, High, High, Medium, High, High)]
        [InlineData(High, Low, Medium, High, Medium, Medium)]
        [InlineData(High, High, Low, High, High, Medium)]
        public void StartAfterQualityCheck_PlayerRaises_RaisesOnlyLowSettingsThenStarts(int texture, int terrain,
            int shader, int expectedTexture, int expectedTerrain, int expectedShader)
        {
            FakeWriter writer = new FakeWriter();
            FakeWarning warning = new FakeWarning();
            GraphicsQualityLevels? appliedAtStart = null;
            WarnLowGraphicsQuality useCase = CreateUseCase(new GraphicsQualityLevels(texture, terrain, shader),
                writer, warning);

            useCase.StartAfterQualityCheck(() => appliedAtStart = writer.Applied);
            warning.RaiseToMinimum!();

            Assert.Equal(new GraphicsQualityLevels(expectedTexture, expectedTerrain, expectedShader),
                appliedAtStart);
        }

        private static WarnLowGraphicsQuality CreateUseCase(GraphicsQualityLevels current, FakeWriter writer,
            FakeWarning warning) =>
            new WarnLowGraphicsQuality(new FakeReader(current), writer, warning);

        private sealed class FakeReader : IGraphicsQualityReader
        {
            private readonly GraphicsQualityLevels _levels;

            public FakeReader(GraphicsQualityLevels levels)
            {
                _levels = levels;
            }

            public GraphicsQualityLevels ReadQualityLevels() => _levels;
        }

        private sealed class FakeWriter : IGraphicsQualityWriter
        {
            public GraphicsQualityLevels? Applied { get; private set; }

            public void ApplyQualityLevels(GraphicsQualityLevels levels)
            {
                Applied = levels;
            }
        }

        private sealed class FakeWarning : ILowGraphicsQualityWarning
        {
            public IReadOnlyList<GraphicsSetting>? Shown { get; private set; }
            public Action? RaiseToMinimum { get; private set; }
            public Action? KeepSettings { get; private set; }
            public int ShownCount { get; private set; }

            public void ShowLowQualityWarning(IReadOnlyList<GraphicsSetting> lowSettings, Action raiseToMinimum,
                Action keepSettings)
            {
                ShownCount++;
                Shown = lowSettings;
                RaiseToMinimum = raiseToMinimum;
                KeepSettings = keepSettings;
            }
        }
    }
}
