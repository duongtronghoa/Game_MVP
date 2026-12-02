[CmdletBinding()]
param([switch]$Check)
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$sourcePath = Join-Path $repoRoot 'References/Alche-Boom_GDD_v1.0.md'
$outputPath = Join-Path $repoRoot 'Unity/AlcheBoom/Assets/_Project/Data/FoundationInput.json'
$stampPath = Join-Path $repoRoot 'Unity/AlcheBoom/Assets/_Project/Data/FoundationInput.source.json'
$text = [IO.File]::ReadAllText($sourcePath)
$section = [regex]::Match($text, '(?s)### 9\.3 .*?(?=### 9\.4)')
if (-not $section.Success) { throw 'Khong tim thay KB-01, GDD section 9.3.' }
$table = @($section.Value -split '\r?\n' | Where-Object { $_.StartsWith('|') })
if ($table.Count -ne 11) { throw 'Schema KB-01 thay doi: review generator truoc khi sinh binding.' }
$rows = @($table | Select-Object -Skip 2 | ForEach-Object {
    $cells = $_.Split('|'); ,@($cells[1].Trim(), $cells[2].Trim(), $cells[3].Trim())
})
function Get-Keys([string]$value) {
    @($value.Replace('`', '') -split '\s*/\s*' | ForEach-Object { $_.Trim().ToLowerInvariant() })
}
function New-Action([string]$name, [string[]]$keys) {
    [ordered]@{ name = $name; type = 'Button'; expectedControlType = 'Button';
        processors = ''; interactions = ''; initialStateCheck = $true; keys = $keys }
}
$game = @(); $menu = @(); $results = @()
$directions = @('Up','Left','Down','Right')
foreach ($slot in 1..2) {
    $keys = @(Get-Keys $rows[0][$slot])
    if ($keys.Count -ne 4) { throw 'KB-01 movement can 4 huong.' }
    for ($i=0; $i -lt 4; $i++) { $game += New-Action "P$slot.$($directions[$i])" @($keys[$i]) }
    # Primary key token comes from the source cell, never a separate key matrix.
    $primary = [regex]::Match($rows[1][$slot], '^`?([A-Za-z/]+)`?').Groups[1].Value.ToLowerInvariant()
    if ($primary -eq '/') { $primary = 'slash' }
    if (-not $primary) { throw 'Khong doc duoc primary key KB-01.' }
    $game += New-Action "P$slot.Primary" @($primary)
}
$nav = $rows[3][1].Split(';')
if ($nav.Count -ne 2) { throw 'KB-01 navigation schema changed.' }
for ($axis=0; $axis -lt 2; $axis++) {
    $pairs = [regex]::Matches($nav[$axis], '([A-Za-z]+)\s*/\s*([A-Za-z]+)')
    if ($pairs.Count -ne 2) { throw 'KB-01 navigation pairs changed.' }
    $names = if ($axis -eq 0) { @('Up','Down') } else { @('Left','Right') }
    for ($i=0; $i -lt 2; $i++) {
        $menu += New-Action "UI.$($names[$i])" @($pairs[0].Groups[$i+1].Value.ToLowerInvariant(), $pairs[1].Groups[$i+1].Value.ToLowerInvariant())
    }
}
function First-Key([string]$value) {
    $key = [regex]::Match($value, '^([A-Za-z]+)').Groups[1].Value.ToLowerInvariant()
    if ($key -eq 'esc') { 'escape' } else { $key }
}
$confirm = First-Key $rows[4][1]
$back = First-Key $rows[5][1]
$replay = First-Key $rows[6][1]
$quit = First-Key $rows[7][1]
$menu += New-Action 'UI.Confirm' @($confirm)
$menu += New-Action 'UI.Back' @($back)
$menu += New-Action 'UI.Quit' @($quit)
$game += New-Action 'UI.Back' @($back)
$results = @($menu | Where-Object { $_.name -ne 'UI.Quit' })
$results += New-Action 'UI.Replay' @($replay)
$maps = @()
foreach ($entry in @(@('Menu',$menu), @('Gameplay',$game), @('Results',$results))) {
    $actions = @(); $bindings = @()
    foreach ($action in $entry[1]) {
        $actions += [ordered]@{ name=$action.name; type=$action.type; expectedControlType='Button'; processors=''; interactions=''; initialStateCheck=$true }
        foreach ($key in $action.keys) {
            # Translate source labels to Input System control names, not different keys.
            $controlName = switch ($key) {
                'up' { 'upArrow' }; 'left' { 'leftArrow' }
                'down' { 'downArrow' }; 'right' { 'rightArrow' }
                default { $key }
            }
            $bindings += [ordered]@{ name=''; path="<Keyboard>/$controlName"; interactions=''; processors=''; groups='SharedKeyboard'; action=$action.name; isComposite=$false; isPartOfComposite=$false }
        }
    }
    $maps += [ordered]@{ name=$entry[0]; actions=$actions; bindings=$bindings }
}
$json = [ordered]@{ name='FoundationInput'; maps=$maps; controlSchemes=@() } | ConvertTo-Json -Depth 20
$sha = [Security.Cryptography.SHA256]::Create()
try { $hash = ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes(($table -join "`n"))))).Replace('-','').ToLowerInvariant() }
finally { $sha.Dispose() }
$stamp = [ordered]@{ source='References/Alche-Boom_GDD_v1.0.md'; section='9.3 KB-01'; tableSha256=$hash; status='Movement constrained by master prompt; action bindings proposed, hardware not tested' } | ConvertTo-Json
$utf8 = New-Object Text.UTF8Encoding($false)
foreach ($item in @(@($outputPath,$json), @($stampPath,$stamp))) {
    $content = ($item[1] -replace '\r\n', "`n") + "`n"
    if ($Check) {
        if (-not (Test-Path -LiteralPath $item[0]) -or [IO.File]::ReadAllText($item[0]) -cne $content) { throw "KB-01 generated file drift: $([IO.Path]::GetFileName($item[0])). Run tools/sync-kb01.ps1 after source review." }
    } else {
        [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($item[0])) | Out-Null
        [IO.File]::WriteAllText($item[0], $content, $utf8)
    }
}
Write-Output "KB-01 $(if ($Check) {'check'} else {'generated'}): $hash"
