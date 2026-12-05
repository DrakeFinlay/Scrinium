$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$shortcutShell = New-Object -ComObject WScript.Shell
foreach ($demoMode in @($false, $true)) {
    $label = if ($demoMode) { 'Scrinium - Demo' } else { 'Scrinium' }
    $shortcut = $shortcutShell.CreateShortcut((Join-Path $projectRoot "$label.lnk"))
    $shortcut.TargetPath = 'powershell.exe'
    $shortcut.Arguments = '-NoProfile -ExecutionPolicy Bypass -File "' + (Join-Path $PSScriptRoot 'launch.ps1') + '"' + $(if ($demoMode) { ' -Demo' } else { '' })
    $shortcut.WorkingDirectory = $projectRoot
    $shortcut.IconLocation = (Join-Path $projectRoot 'src/Scrinium.App/Assets/scrinium.ico') + ',0'
    $shortcut.WindowStyle = 7
    $shortcut.Description = if ($demoMode) { 'Open the isolated synthetic library' } else { 'Build and open Scrinium' }
    $shortcut.Save()
}

# Replace only the old generated shortcuts belonging to this checkout.
foreach ($legacyName in @('Personal Library', 'Personal Library - Demo')) {
    $legacyPath = Join-Path $projectRoot "$legacyName.lnk"
    if (!(Test-Path -LiteralPath $legacyPath)) { continue }
    $legacy = $shortcutShell.CreateShortcut($legacyPath)
    if ($legacy.WorkingDirectory -eq $projectRoot -and
        $legacy.Arguments.Contains((Join-Path $PSScriptRoot 'launch.ps1'))) {
        Remove-Item -LiteralPath $legacyPath
    }
}
