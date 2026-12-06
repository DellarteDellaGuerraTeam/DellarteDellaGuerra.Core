using DellarteDellaGuerra.Infrastructure.Configuration.Models;
using DellarteDellaGuerra.Infrastructure.Configuration.Providers;

namespace DellarteDellaGuerra.Infrastructure.Tests.Configuration;

public sealed class FixedConfiguration : IConfigurationProvider<DadgConfig>
{
    public FixedConfiguration(DadgConfig? config)
    {
        Config = config;
    }

    public DadgConfig? Config { get; }
}
