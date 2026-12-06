# Developer Setup

## 1. Clone at a short path

```powershell
git clone --recurse-submodules https://github.com/DellarteDellaGuerraTeam/DellarteDellaGuerra.Core.git C:\dev\dadg
```

Any short folder works. The examples below use `C:\dev\dadg`.

## 2. Tell the build where the game is

Set `BANNERLORD_GAME_DIR` to the folder that contains `bin\Win64_Shipping_Client\Bannerlord.exe`:

```powershell
[Environment]::SetEnvironmentVariable('BANNERLORD_GAME_DIR', 'C:\Program Files (x86)\Steam\steamapps\common\Mount & Blade II Bannerlord', 'User')
```

Restart Rider, Visual Studio and any open terminals so they pick up the variable. The submodules
(Cannons, ExpandedTemplate, PrivateWars, PocColor) read the same variable.

If the variable is missing, the build prints a `Bannerlord install not found` warning. It still
compiles, but the game never sees the result.

Every build copies the whole module into `<game>\Modules\DellarteDellaGuerra.Core`: the DLLs in
`bin`, `SubModule.xml`, `ModuleData` and `config`.

## 3. Debug through the launcher

The `DellarteDellaGuerra.Integration` project ships launch profiles in
`Properties/launchSettings.json`, which Rider and Visual Studio both read. The `Launcher` profile
builds, deploys the module into the game, and starts `TaleWorlds.MountAndBlade.Launcher.exe`.
In the launcher, enable the DADG modules and press Play.

### Rider

1. Pick the `DellarteDellaGuerra.Integration: Launcher` run configuration in the toolbar.
2. Click the Debug icon. The debugger is attached from the start.

### Visual Studio

1. Set `DellarteDellaGuerra.Integration` as the startup project and pick the `Launcher` profile.
2. Start it with **Debug > Start Without Debugging** (Ctrl+F5).
3. Once the game is running, use **Debug > Attach to Process** (Ctrl+Alt+P) and attach to the
   Bannerlord process.

The profile finds the game through `$(GameFolder)`, which the build takes from
`BANNERLORD_GAME_DIR`. Close the game before you build again, since a running game locks the
DLLs and the deploy fails.
