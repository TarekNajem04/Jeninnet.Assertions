#requires -Version 7
<#
.SYNOPSIS
  Verifies that the generated API reference contains the modern-TFM and analyzer
  members documented in the book.
.DESCRIPTION
  Prefers docs/api when present and falls back to docs/_site/api. The check derives
  every expected public type from the committed API baseline (accounting for DocFX
  generic-arity suffixes), then verifies representative members from each major
  feature family and the analyzer entries in the API TOC. It inspects stable names
  in generated YAML rather than brittle full HTML text.
.PARAMETER RepoRoot
  Repository root. Defaults to two levels above this script.
.PARAMETER DocsRoot
  Repo docs folder. Defaults to <repo>/docs.
.OUTPUTS
  Prints type/member coverage summaries and each failure. Exits 1 if any baseline
  type, representative member, or analyzer TOC entry is missing.
.EXAMPLE
  pwsh scripts/docs/check-api-coverage.ps1
#>
[CmdletBinding()]
param(
    [string]$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path,
    [string]$DocsRoot = (Join-Path $RepoRoot 'docs')
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$apiDir = Join-Path $DocsRoot 'api'
$siteApiDir = Join-Path $DocsRoot '_site/api'
$sourceDir = if (Test-Path -LiteralPath $apiDir) { $apiDir } else { $siteApiDir }
if (-not (Test-Path -LiteralPath $sourceDir)) {
    throw "Generated API reference not found in $apiDir or $siteApiDir."
}

$allFiles = @(Get-ChildItem -LiteralPath $sourceDir -Recurse -File)
$yamlFiles = @($allFiles | Where-Object { $_.Extension -eq '.yml' } | Sort-Object FullName)
$yamlFileNames = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
foreach ($file in $yamlFiles) { [void]$yamlFileNames.Add($file.Name) }
$htmlFiles = @($allFiles | Where-Object { $_.Extension -eq '.html' } | Sort-Object FullName)
if ($yamlFiles.Count -gt 0) {
    $searchFiles = $yamlFiles
    $tocName = 'toc.yml'
    $sourceKind = 'YAML'
}
elseif ($htmlFiles.Count -gt 0) {
    $searchFiles = $htmlFiles
    $tocName = 'toc.html'
    $sourceKind = 'HTML'
}
else {
    throw "No API YAML or HTML files found in $sourceDir."
}

$searchText = ($searchFiles | ForEach-Object { Get-Content -LiteralPath $_.FullName -Raw }) -join "`n"
$failures = [System.Collections.Generic.List[string]]::new()

# Derive the expected type list from the same committed baseline that gates the assembly.
# DocFX appends a backtick and the arity to generic types (Foo`1, Pair`2).
$baselinePath = Join-Path $RepoRoot 'tests/Jeninnet.Assertions.Tests/ApiBaselines/Jeninnet.Assertions.Api.txt'
if (-not (Test-Path -LiteralPath $baselinePath)) {
    throw "Committed API baseline not found at $baselinePath."
}
$expectedTypes = @()
$missingTypeCount = 0
foreach ($line in [System.IO.File]::ReadAllLines($baselinePath)) {
    if ($line -notmatch '^type (.+)$') { continue }
    $declared = $Matches[1].Trim()
    $arity = 0
    if ($declared -match '<(.+)>$') {
        $arity = ($Matches[1] -split ',').Count
        $declared = $declared.Substring(0, $declared.LastIndexOf('<'))
    }
    $uid = if ($arity -gt 0) { $declared + '`' + $arity } else { $declared }
    $expectedTypes += $uid
    $needle = if ($sourceKind -eq 'YAML') { "uid: $uid" } else { $declared.Substring($declared.LastIndexOf('.') + 1) }
    $missingFile = $sourceKind -eq 'YAML' -and -not $yamlFileNames.Contains(($uid -replace '`', '-') + '.yml')
    if ($missingFile -or $searchText -notmatch [regex]::Escape($needle)) {
        [void]$failures.Add("missing API type '$uid'")
        Write-Host "MISSING TYPE $uid" -ForegroundColor Red
        $missingTypeCount++
    }
}
if ($missingTypeCount -eq 0) {
    Write-Host "OK      types: $($expectedTypes.Count) baseline types found in generated API" -ForegroundColor Green
}

# One stable member per feature family keeps the gate meaningful without pinning
# overload-specific YAML generated from a particular DocFX version.
$required = @(
    'BeParsableInto',
    'NotBeParsableInto',
    'TimeProviderClock',
    'HaveBufferSize',
    'HaveStatusCode',
    'HaveCookie',
    'HaveJsonPath',
    'HaveElementWithValue',
    'FollowLayers',
    'DependOn',
    'ScrubMachineName',
    'ScrubEnvironmentVariable',
    'ScrubPathPrefix',
    'ScrubRegex',
    'BeWithin',
    'AllocateAtMost',
    'ContainSingle',
    'JNA2003',
    'UseShouldAnalyzer',
    'UseShouldCodeFixProvider'
)

foreach ($name in $required) {
    $owner = $searchFiles | Where-Object {
        Select-String -LiteralPath $_.FullName -SimpleMatch -Pattern $name -Quiet
    } | Select-Object -First 1
    if ($null -eq $owner) {
        [void]$failures.Add("missing API member '$name'")
        Write-Host "MISSING $name" -ForegroundColor Red
    }
    else {
        Write-Host "OK      $name ($($owner.Name))" -ForegroundColor Green
    }
}

$tocPath = Join-Path $sourceDir $tocName
if (-not (Test-Path -LiteralPath $tocPath)) {
    [void]$failures.Add('missing API table of contents (toc.yml)')
}
else {
    foreach ($name in @('UseShouldAnalyzer', 'UseShouldCodeFixProvider')) {
        if (-not (Select-String -LiteralPath $tocPath -SimpleMatch -Pattern $name -Quiet)) {
            [void]$failures.Add("missing analyzer entry '$name' in $tocName")
        }
    }
}

if ($failures.Count -gt 0) {
    Write-Host ''
    Write-Host "API COVERAGE FAILED ($($failures.Count) issue(s)):" -ForegroundColor Red
    $failures | ForEach-Object { Write-Host "  $_" -ForegroundColor Red }
    exit 1
}

Write-Host "API coverage OK: $($searchFiles.Count) $sourceKind files, all baseline types and required members present." -ForegroundColor Green
