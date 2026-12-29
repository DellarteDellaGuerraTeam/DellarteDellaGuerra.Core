
$ErrorActionPreference = "Stop"

# Configuration
$AgentName = "dadg-agent"
$SandboxDir = $PSScriptRoot
$KitPath = Join-Path $SandboxDir "infra"
$WorkspacePath = Split-Path $SandboxDir -Parent

# Discover Bannerlord installation root
$Directory = Get-Item $WorkspacePath

while ($Directory -and -not (Test-Path (Join-Path $Directory.FullName "Modules"))) {
    $Directory = $Directory.Parent
}

if (-not $Directory) {
    throw "Could not locate Bannerlord installation (Modules directory)."
}

$BannerlordPath = $Directory.FullName

# The game's user data (configs, mod logs, saves) and machine data (crash reports, native logs).
# GetFolderPath follows a Documents folder that OneDrive has moved.
$DocumentsPath   = Join-Path ([Environment]::GetFolderPath('MyDocuments')) "Mount and Blade II Bannerlord"
$ProgramDataPath = Join-Path $env:ProgramData "Mount and Blade II Bannerlord"

foreach ($Path in @($DocumentsPath, $ProgramDataPath)) {
    if (-not (Test-Path $Path)) {
        throw "Bannerlord data folder not found: $Path. Run the game once first."
    }
}

# Validate configuration
if (-not (Test-Path (Join-Path $KitPath "spec.yaml"))) {
    throw "Docker kit spec not found: $KitPath"
}

Write-Host "Creating sandbox '$AgentName'..." -ForegroundColor Cyan
Write-Host "Workspace:  $WorkspacePath"
Write-Host "Kit:        $KitPath"
Write-Host "Bannerlord: $BannerlordPath"
Write-Host "Documents:  $DocumentsPath"
Write-Host "ProgramData: $ProgramDataPath"

# Build the kit in sbx's own builder sandbox: Docker Desktop's default builder cannot export OCI
$env:SBX_KIT_BUILDER = "sandbox"

# Create sandbox from the src workspace
Push-Location $WorkspacePath

try {
    & sbx create `
        --name $AgentName `
        --kit $KitPath `
        --mount "${BannerlordPath}:/bannerlord-dir" `
        --mount "${DocumentsPath}:/bannerlord-documents" `
        --mount "${ProgramDataPath}:/bannerlord-programdata" `
        claude .

    if ($LASTEXITCODE -ne 0) {
        throw "Sandbox creation failed (exit code $LASTEXITCODE)"
    }
}
finally {
    Pop-Location
}

Write-Host "`nSandbox '$AgentName' created successfully!" -ForegroundColor Green
