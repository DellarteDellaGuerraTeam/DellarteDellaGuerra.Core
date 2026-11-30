# Developer Setup

Clone the repository at a short path outside the game. The build deploys the module into the
game install you point it at, so the clone does not need to live in, or be linked into, the
game's `Modules` folder. A short path also keeps every file path under Windows' 260-character
limit, so you do not need to turn on long-path support or use `subst`.

Cloning inside the game, at `<game>\Modules\DellarteDellaGuerra.Core`, still works, but on most
machines the game path is long enough to push the deepest files past the limit.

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

## 3. Build

```powershell
dotnet build C:\dev\dadg\src\DellarteDellaGuerra.sln
```

The build writes the whole module to `<game>\Modules\DellarteDellaGuerra.Core`: the DLLs in
`bin`, `SubModule.xml`, `ModuleData` and `config`. Close the game first, since a running game
locks the DLLs and the copy fails.

The tests that read the live map module locate it through `BANNERLORD_GAME_DIR` as well.
`DADG_MODULES_ROOT`, if set, still takes precedence.

## Overriding the game folder

`-p:GameFolder=<path>` on the command line overrides both the variable and the enclosing-install
check. CI uses it, and so do worktrees that deploy into a private game root.
