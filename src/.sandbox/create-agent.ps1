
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

# Validate configuration
if (-not (Test-Path (Join-Path $KitPath "spec.yaml"))) {
    throw "Docker kit spec not found: $KitPath"
}

Write-Host "Creating sandbox '$AgentName'..." -ForegroundColor Cyan
Write-Host "Workspace:  $WorkspacePath"
Write-Host "Kit:        $KitPath"
Write-Host "Bannerlord: $BannerlordPath"

# Create sandbox from the src workspace
Push-Location $WorkspacePath

try {
    & sbx create `
        --name $AgentName `
        --kit $KitPath `
        --mount "${BannerlordPath}:/bannerlord-dir" `
        claude .

    if ($LASTEXITCODE -ne 0) {
        throw "Sandbox creation failed (exit code $LASTEXITCODE)"
    }
}
finally {
    Pop-Location
}

Write-Host "`nSandbox '$AgentName' created successfully!" -ForegroundColor Green
