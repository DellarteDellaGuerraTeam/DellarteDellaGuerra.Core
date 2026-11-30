# Developer Setup

Clone the repository at a short path outside the game, then link it into the game's `Modules`
folder. Doing it this way keeps every file path under Windows' 260-character limit, so you do
not need to turn on long-path support or use `subst`.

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

Restart Rider, Visual Studio and any open terminals so they pick up the variable. The build
copies its DLLs into that install. The submodules (Cannons, ExpandedTemplate, PrivateWars,
PocColor) read the same variable.

If the variable is missing, the build prints a `Bannerlord install not found` warning. It still
compiles, but the game never sees the result.

## 3. Link the clone into the game

The repository root is the `DellarteDellaGuerra.Core` module itself (`SubModule.xml`,
`ModuleData`, `config`, `bin`). A directory junction lets the game load it from your clone. A
junction does not need administrator rights:

```powershell
New-Item -ItemType Junction -Path "$env:BANNERLORD_GAME_DIR\Modules\DellarteDellaGuerra.Core" -Target C:\dev\dadg
```

If a `DellarteDellaGuerra.Core` folder already exists in `Modules`, move it out of the way first.

## 4. Build

Always open `C:\dev\dadg\src\DellarteDellaGuerra.sln` from the clone, never through the
junction. The junction path is long again.

```powershell
dotnet build C:\dev\dadg\src\DellarteDellaGuerra.sln
```

The tests that read the live map module locate it through `BANNERLORD_GAME_DIR` as well.
`DADG_MODULES_ROOT`, if set, still takes precedence.

## Overriding the game folder

`-p:GameFolder=<path>` on the command line overrides both the variable and the enclosing-install
check. CI uses it, and so do worktrees that deploy into a private game root.
