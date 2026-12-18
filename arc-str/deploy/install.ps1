<#
.SYNOPSIS
  Installs the ARC-STR add-in for the current Windows user.

.DESCRIPTION
  For each requested Revit version, copies the build output into
  %AppData%\Autodesk\Revit\Addins\<version>\ArcStr\ and the manifest next to it.
  Revit locks the DLL while running, so close Revit first.

  Two ways to run it:
    - From the repository: builds with `dotnet build` first (needs the .NET 8 and .NET 10 SDKs).
    - From the CI package: the ZIP already contains 2026\ and 2027\ folders, nothing is built.

.EXAMPLE
  .\install.ps1                      # both versions
  .\install.ps1 -RevitVersion 2026   # one version
#>
param(
    [ValidateSet('2026', '2027')]
    [string[]] $RevitVersion = @('2026', '2027')
)

$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot

if (Get-Process -Name Revit -ErrorAction SilentlyContinue) {
    throw 'Revit is running. Close it first: it locks the add-in DLL.'
}

foreach ($version in $RevitVersion) {
    $packaged = Join-Path $here $version
    if (Test-Path $packaged) {
        $source = $packaged
    } else {
        $project = Join-Path $here '..\src\ArcStr.Revit\ArcStr.Revit.csproj'
        Write-Host "Building for Revit $version..."
        dotnet build $project -c Release -p:RevitVersion=$version | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "Build failed for Revit $version." }
        $source = Join-Path $here "..\src\ArcStr.Revit\bin\$version\Release"
    }

    $addins = Join-Path $env:APPDATA "Autodesk\Revit\Addins\$version"
    $target = Join-Path $addins 'ArcStr'
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    Copy-Item -Path (Join-Path $source '*') -Destination $target -Recurse -Force
    Copy-Item -Path (Join-Path $here 'ArcStr.addin') -Destination $addins -Force
    Write-Host "Installed for Revit $version -> $target"
}
