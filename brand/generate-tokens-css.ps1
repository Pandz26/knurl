<#
.SYNOPSIS
    Regenerates src/Knurl.Design/wwwroot/css/tokens.css from brand/tokens.json.

.DESCRIPTION
    brand/tokens.json is the single source of truth for every colour, type, spacing, radius, and
    elevation value used across Knurl tool apps. This script is the only thing that should ever
    write tokens.css - never hand-edit it. Run this after changing tokens.json:

        powershell -File brand/generate-tokens-css.ps1
#>

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$tokensPath = Join-Path $repoRoot 'brand\tokens.json'
$outputPath = Join-Path $repoRoot 'src\Knurl.Design\wwwroot\css\tokens.css'

$tokens = Get-Content -Raw -Path $tokensPath | ConvertFrom-Json

function ConvertTo-KebabCase([string]$name) {
    return ($name -creplace '([a-z0-9])([A-Z])', '$1-$2').ToLowerInvariant()
}

function Write-ColorBlock([psobject]$palette, [string]$indent) {
    $lines = @()
    foreach ($prop in $palette.psobject.Properties) {
        $cssName = ConvertTo-KebabCase $prop.Name
        $lines += "$indent--knurl-color-$($cssName): $($prop.Value);"
    }
    return $lines
}

function Write-ElevationBlock([psobject]$elevation, [string]$indent) {
    $lines = @()
    foreach ($prop in $elevation.psobject.Properties) {
        $level = $prop.Name
        $lines += "$indent--knurl-elevation-$level-border: $($prop.Value.border);"
        $lines += "$indent--knurl-elevation-$level-shadow: $($prop.Value.shadow);"
    }
    return $lines
}

$sharedLines = @()
$sharedLines += "  --knurl-color-brand-mark: $($tokens.color.brandMark);"
$sharedLines += "  --knurl-font-ui: $($tokens.typography.fontFamily.ui);"
$sharedLines += "  --knurl-font-mono: $($tokens.typography.fontFamily.mono);"
foreach ($prop in $tokens.typography.scale.psobject.Properties) {
    $key = $prop.Name
    $sharedLines += "  --knurl-text-$key-size: $($prop.Value.size);"
    $sharedLines += "  --knurl-text-$key-line: $($prop.Value.lineHeight);"
}
foreach ($prop in $tokens.spacing.psobject.Properties) {
    $sharedLines += "  --knurl-space-$($prop.Name): $($prop.Value);"
}
foreach ($prop in $tokens.radius.psobject.Properties) {
    $sharedLines += "  --knurl-radius-$($prop.Name): $($prop.Value);"
}

$darkColorLines = Write-ColorBlock $tokens.color.dark '  '
$lightColorLines = Write-ColorBlock $tokens.color.light '  '
$darkElevationLines = Write-ElevationBlock $tokens.elevation.dark '  '
$lightElevationLines = Write-ElevationBlock $tokens.elevation.light '  '

$css = @()
$css += '/* GENERATED FILE - do not hand-edit.'
$css += ' * Source of truth: brand/tokens.json'
$css += ' * Regenerate with: powershell -File brand/generate-tokens-css.ps1'
$css += ' */'
$css += ''
$css += ':root {'
$css += '  /* dark palette (default - Knurl is dark-mode-first) */'
$css += $darkColorLines
$css += $darkElevationLines
$css += ''
$css += '  /* theme-independent */'
$css += $sharedLines
$css += '}'
$css += ''
$css += '/* Light palette: applied when the system prefers light and the user hasn''t forced dark. */'
$css += '@media (prefers-color-scheme: light) {'
$css += '  :root:not([data-theme="dark"]) {'
$css += $lightColorLines
$css += $lightElevationLines
$css += '  }'
$css += '}'
$css += ''
$css += '/* Explicit overrides win regardless of system preference. */'
$css += ':root[data-theme="light"] {'
$css += $lightColorLines
$css += $lightElevationLines
$css += '}'
$css += ''
$css += ':root[data-theme="dark"] {'
$css += $darkColorLines
$css += $darkElevationLines
$css += '}'

$outputDir = Split-Path -Parent $outputPath
if (-not (Test-Path $outputDir)) {
    New-Item -ItemType Directory -Force -Path $outputDir | Out-Null
}

($css -join "`n") + "`n" | Set-Content -NoNewline -Path $outputPath -Encoding utf8

Write-Output "Wrote $outputPath"
