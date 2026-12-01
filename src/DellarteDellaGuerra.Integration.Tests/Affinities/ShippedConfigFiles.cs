using System.Runtime.CompilerServices;

namespace DellarteDellaGuerra.Integration.Tests.Affinities;

/// <summary>
/// Finds the configuration files that ship with the mod, in this repository, and the map module's
/// settlements, which live beside it.
/// </summary>
public sealed class ShippedConfigFiles
{
    private const string ModulesRootVariable = "DADG_MODULES_ROOT";

    private readonly string _sourceFolder;

    public ShippedConfigFiles([CallerFilePath] string sourcePath = "")
    {
        _sourceFolder = Path.GetDirectoryName(sourcePath) ?? string.Empty;
    }

    /// <summary>The jurisdictions file as it is edited, under "technical-config".</summary>
    public string Jurisdictions() => Find("technical-config", "jurisdictions.config.xml");

    /// <summary>The copy of the jurisdictions file the game reads, under "config".</summary>
    public string DeployedJurisdictions() => Find("config", "jurisdictions.config.xml");

    public string Titles() => Find("config", "titles.config.xml");

    /// <summary>
    /// The settlements of the map module, which is not part of this repository. It is looked for
    /// under the Modules folder the environment names, or else the one this repository sits in.
    /// </summary>
    public string MapSettlements()
    {
        string? configured = Environment.GetEnvironmentVariable(ModulesRootVariable);
        string? modulesRoot = string.IsNullOrWhiteSpace(configured) ? AncestorNamed("Modules") : configured;
        string path = Path.Combine(modulesRoot ?? string.Empty, "DellarteDellaGuerraMap", "ModuleData", "settlements.xml");

        return File.Exists(path)
            ? path
            : throw new FileNotFoundException(
                $"The map module's settlements were not found. Point {ModulesRootVariable} at the Bannerlord Modules folder.",
                path);
    }

    private string Find(string folder, string fileName)
    {
        // The build may write its binaries outside the repository; the source file's own folder is a sure anchor.
        string? found = WalkUpTo(AppContext.BaseDirectory, folder, fileName) ?? WalkUpTo(_sourceFolder, folder, fileName);

        return found ?? throw new FileNotFoundException($"{folder}/{fileName} was not found");
    }

    private string? WalkUpTo(string start, string folder, string fileName)
    {
        for (DirectoryInfo? directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, folder, fileName);

            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private string? AncestorNamed(string name)
    {
        for (DirectoryInfo? directory = new DirectoryInfo(_sourceFolder); directory is not null; directory = directory.Parent)
        {
            if (string.Equals(directory.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return directory.FullName;
            }
        }

        return null;
    }
}
