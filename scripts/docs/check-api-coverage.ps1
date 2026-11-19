#requires -Version 7
<#
.SYNOPSIS
  Verifies that the generated API reference contains the modern-TFM and analyzer
  members documented in the book.
.DESCRIPTION
  Prefers docs/api when present and falls back to docs/_site/api. The check looks
  for stable member names in generated YAML rather than brittle full HTML text,
  and also verifies the analyzer namespaces are present in the API TOC.
.PARAMETER DocsRoot
  Repo docs folder. Defaults to <repo>/docs.
.OUTPUTS
  Prints one line per required member, then a summary. Exits 1 if any member or
  analyzer TOC entry is missing.
.EXAMPLE
  pwsh scripts/docs/check-api-coverage.ps1
#>
[CmdletBinding()]
param(
    [string]$DocsRoot = (Join-Path (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path 'docs')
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

$required = @(
    'BeParsableInto',
    'NotBeParsableInto',
    'FollowLayers',
    'ScrubMachineName',
    'UseShouldAnalyzer',
    'UseShouldCodeFixProvider'
)

$failures = [System.Collections.Generic.List[string]]::new()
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

Write-Host "API coverage OK: $($searchFiles.Count) $sourceKind files, all required members present." -ForegroundColor Green
