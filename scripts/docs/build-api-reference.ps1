#requires -Version 7
<#
.SYNOPSIS
  Generates and merges the DocFX API metadata into docs/api.
.DESCRIPTION
  DocFX passes one set of MSBuild properties to every project in a metadata entry.
  The core library and MSTest adapter must be generated from net11.0 so modern APIs
  are included, while the Roslyn analyzer must remain on netstandard2.0. This script
  generates both sources into temporary folders, then combines their YAML, UID
  manifest, and table of contents into the stable docs/api destination.
.PARAMETER RepositoryRoot
  Repository root. Defaults to two levels above this script.
.OUTPUTS
  Prints the number of merged YAML files. Exits 1 on a file-name collision or a
  DocFX failure.
.EXAMPLE
  pwsh scripts/docs/build-api-reference.ps1
#>
[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$configPath = Join-Path $RepositoryRoot 'docs/docfx.json'
$metadataRoot = Join-Path $RepositoryRoot 'artifacts/docfx'
$coreDir = Join-Path $metadataRoot 'api-core'
$analyzerDir = Join-Path $metadataRoot 'api-analyzer'
$apiDir = Join-Path $RepositoryRoot 'docs/api'

function Get-MetadataFiles([string]$Directory) {
    return @(Get-ChildItem -LiteralPath $Directory -File -Filter '*.yml' | Where-Object { $_.Name -ne 'toc.yml' } | Sort-Object Name)
}

function Get-TocItems([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) {
        throw "Missing generated TOC: $Path"
    }

    $lines = [System.IO.File]::ReadAllLines($Path)
    $itemsIndex = -1
    $endIndex = -1
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -eq 'items:') { $itemsIndex = $i; break }
    }
    if ($itemsIndex -lt 0) {
        throw "Generated TOC has no items section: $Path"
    }
    for ($i = $itemsIndex + 1; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^memberLayout:') { $endIndex = $i; break }
    }
    if ($endIndex -lt 0) {
        throw "Generated TOC has no memberLayout marker: $Path"
    }

    $items = [System.Collections.Generic.List[string]]::new()
    for ($i = $itemsIndex + 1; $i -lt $endIndex; $i++) {
        [void]$items.Add($lines[$i])
    }
    while ($items.Count -gt 0 -and [string]::IsNullOrWhiteSpace($items[$items.Count - 1])) {
        $items.RemoveAt($items.Count - 1)
    }
    return $items.ToArray()
}

function Write-Lines([string]$Path, [string[]]$Lines) {
    $encoding = [System.Text.UTF8Encoding]::new($false)
    [System.IO.File]::WriteAllLines($Path, $Lines, $encoding)
}

Push-Location $RepositoryRoot
try {
    Write-Host 'Generating API metadata for net11.0 core/MSTest and netstandard2.0 analyzer...'
    & docfx metadata $configPath
    if ($LASTEXITCODE -ne 0) {
        throw "docfx metadata failed with exit code $LASTEXITCODE."
    }
}
finally {
    Pop-Location
}

$coreFiles = @(Get-MetadataFiles $coreDir)
$analyzerFiles = @(Get-MetadataFiles $analyzerDir)
if ($coreFiles.Count -eq 0 -or $analyzerFiles.Count -eq 0) {
    throw "Expected API metadata in both $coreDir and $analyzerDir."
}

$coreFileNames = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
foreach ($file in $coreFiles) { [void]$coreFileNames.Add($file.Name) }
foreach ($file in $analyzerFiles) {
    if ($coreFileNames.Contains($file.Name)) {
        throw "Conflicting API YAML file name '$($file.Name)' from core and analyzer metadata."
    }
}

New-Item -ItemType Directory -Force -Path $apiDir | Out-Null
foreach ($oldFile in (Get-ChildItem -LiteralPath $apiDir -File -Filter '*.yml')) {
    Remove-Item -LiteralPath $oldFile.FullName -Force
}
foreach ($file in @($coreFiles + $analyzerFiles)) {
    Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $apiDir $file.Name) -Force
}

$coreTocPath = Join-Path $coreDir 'toc.yml'
$analyzerTocPath = Join-Path $analyzerDir 'toc.yml'
$coreLines = [System.IO.File]::ReadAllLines($coreTocPath)
$memberLayoutIndex = -1
for ($i = 0; $i -lt $coreLines.Count; $i++) {
    if ($coreLines[$i] -match '^memberLayout:') { $memberLayoutIndex = $i; break }
}
if ($memberLayoutIndex -lt 0) {
    throw "Core TOC has no memberLayout marker: $coreTocPath"
}

$mergedToc = [System.Collections.Generic.List[string]]::new()
for ($i = 0; $i -lt $memberLayoutIndex; $i++) {
    [void]$mergedToc.Add($coreLines[$i])
}

$analyzerItems = @(Get-TocItems $analyzerTocPath)
$analyzerUid = ''
foreach ($line in $analyzerItems) {
    if ($line -match '^- uid:\s*(.+)$') { $analyzerUid = $Matches[1].Trim(); break }
}
if ([string]::IsNullOrEmpty($analyzerUid)) {
    throw "Analyzer TOC has no top-level namespace UID: $analyzerTocPath"
}
if (-not ($mergedToc -contains "- uid: $analyzerUid")) {
    if ($mergedToc.Count -gt 0 -and -not [string]::IsNullOrWhiteSpace($mergedToc[$mergedToc.Count - 1])) {
        [void]$mergedToc.Add('')
    }
    foreach ($line in $analyzerItems) {
        [void]$mergedToc.Add($line)
    }
    [void]$mergedToc.Add('')
}
for ($i = $memberLayoutIndex; $i -lt $coreLines.Count; $i++) {
    [void]$mergedToc.Add($coreLines[$i])
}
Write-Lines (Join-Path $apiDir 'toc.yml') $mergedToc.ToArray()

$manifest = [System.Collections.Generic.Dictionary[string, string]]::new([System.StringComparer]::Ordinal)
foreach ($directory in @($coreDir, $analyzerDir)) {
    $manifestPath = Join-Path $directory '.manifest'
    if (-not (Test-Path -LiteralPath $manifestPath)) {
        throw "Missing generated UID manifest: $manifestPath"
    }
    $generated = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    foreach ($property in $generated.PSObject.Properties) {
        $value = [string]$property.Value
        if ($manifest.ContainsKey($property.Name) -and $manifest[$property.Name] -ne $value) {
            throw "Conflicting manifest entry for '$($property.Name)'."
        }
        $manifest[$property.Name] = $value
    }
}
$manifestJson = $manifest | ConvertTo-Json -Depth 4
[System.IO.File]::WriteAllText(
    (Join-Path $apiDir '.manifest'),
    $manifestJson,
    [System.Text.UTF8Encoding]::new($false))

Write-Host "API metadata OK: $($coreFiles.Count + $analyzerFiles.Count) YAML files, merged TOC includes $analyzerUid."
