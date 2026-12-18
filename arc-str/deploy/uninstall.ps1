<# Removes the ARC-STR add-in from every Revit version for the current user. Logs in %AppData%\ArcStr are kept. #>
$ErrorActionPreference = 'Stop'
foreach ($version in '2026', '2027') {
    $addins = Join-Path $env:APPDATA "Autodesk\Revit\Addins\$version"
    Remove-Item -Force -ErrorAction SilentlyContinue (Join-Path $addins 'ArcStr.addin')
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue (Join-Path $addins 'ArcStr')
    Write-Host "Removed from Revit $version"
}
