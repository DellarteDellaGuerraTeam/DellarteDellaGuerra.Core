namespace DellarteDellaGuerra.Infrastructure.Tests.Titles;

/// <summary>
/// Serves <see cref="DadgContentSource.Module"/>: the genealogy read straight out of the sibling
/// DellarteDellaGuerraMap module, which is not part of this repository. Running the same
/// assertions against the live files is what proves the embedded snapshot still matches the
/// shipped content. If this provider fails where <see cref="EmbeddedContentProvider"/> passes,
/// the two have drifted apart and the snapshot needs regenerating.
/// </summary>
/// <remarks>
/// The title structure is not in that module. It lives in this repository, and the embedded copy
/// is linked from it at build time, so it is the same document either way and is taken from the
/// snapshot here rather than resolved a second way.
/// </remarks>
internal sealed class MapModuleContentProvider : IDadgContentProvider
{
    public const string ModulesRootVariable = "DADG_MODULES_ROOT";

    private const string GameFolderVariable = "BANNERLORD_GAME_DIR";

    private readonly EmbeddedContentProvider _titles = new();

    public MapModuleContentProvider()
    {
        DirectoryInfo modulesRoot = FindModulesRoot();

        MapDataRoot = Path.Combine(modulesRoot.FullName, "DellarteDellaGuerraMap", "ModuleData");
    }

    /// <summary>The module folder these tests ended up reading, which the run logs.</summary>
    public string MapDataRoot { get; }

    public Stream OpenTitles() => _titles.OpenTitles();

    public Stream OpenHeroes() => Open("heroes", "dadg_heroes.xml");

    public Stream OpenCharacters() => Open("characters", "dadg_lords.xml");

    public Stream OpenClans() => Open("clans", "dadg_clans.xml");

    private Stream Open(string folder, string fileName)
    {
        string path = Path.Combine(MapDataRoot, folder, fileName);

        return File.Exists(path)
            ? File.OpenRead(path)
            : throw new FileNotFoundException(
                "The sibling DellarteDellaGuerraMap module is not where this test expected it. "
                + $"Point {ModulesRootVariable} at the Bannerlord Modules directory, or set "
                + $"{DadgContent.SourceVariable}={DadgContentSource.Embedded} to run against the "
                + "embedded snapshot instead.",
                path);
    }

    /// <summary>
    /// <see cref="ModulesRootVariable"/> first, then the install the checkout sits in, then the
    /// install named by <see cref="GameFolderVariable"/> for a checkout cloned outside the game.
    /// </summary>
    private static DirectoryInfo FindModulesRoot()
    {
        string? configuredModulesRoot = Environment.GetEnvironmentVariable(ModulesRootVariable);
        if (!string.IsNullOrWhiteSpace(configuredModulesRoot))
        {
            return new DirectoryInfo(configuredModulesRoot);
        }

        DirectoryInfo start = new(AppContext.BaseDirectory);
        DirectoryInfo? enclosingModules = FindAncestorNamed(start, "Modules");
        if (enclosingModules is not null)
        {
            return enclosingModules;
        }

        string? gameFolder = Environment.GetEnvironmentVariable(GameFolderVariable);
        if (!string.IsNullOrWhiteSpace(gameFolder))
        {
            return new DirectoryInfo(Path.Combine(gameFolder, "Modules"));
        }

        throw new DirectoryNotFoundException(
            $"Could not locate a 'Modules' directory above '{start.FullName}'. "
            + $"Set {GameFolderVariable} to the Bannerlord install, or {ModulesRootVariable} to its Modules directory.");
    }

    private static DirectoryInfo? FindAncestorNamed(DirectoryInfo start, string name)
    {
        for (DirectoryInfo? directory = start; directory is not null; directory = directory.Parent)
        {
            if (string.Equals(directory.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return directory;
            }
        }

        return null;
    }
}
