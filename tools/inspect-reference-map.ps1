[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$ReferencePath,
    [string]$OutputPath = 'artifacts/reference-adaptation/map-inspection.json'
)
# Read-only document/model inspection. This does not validate a Unity map or game.
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
if (-not [IO.Path]::IsPathRooted($ReferencePath)) { $ReferencePath = Join-Path $repoRoot $ReferencePath }
if (-not [IO.Path]::IsPathRooted($OutputPath)) { $OutputPath = Join-Path $repoRoot $OutputPath }
$gddPath = Join-Path $repoRoot 'References/Alche-Boom_GDD_v1.0.md'
function Read-Grid([string]$text, [string]$section) {
    $pattern = '(?ms)^### ' + [regex]::Escape($section) + '(?:\.|[ \t]).*?^```text\r?\n(?<grid>.*?)^```'
    $match = [regex]::Match($text, $pattern)
    if (-not $match.Success) { throw "ASCII map not found in section $section" }
    @($match.Groups['grid'].Value -split '\r?\n' | Where-Object { $_.Length -gt 0 })
}
function Cell([string]$row, [int]$x) {
    $value = $row[$x].ToString()
    if ($value -in @('1','2','a','b')) { '.' } else { $value }
}
function Inspect-Grid([string[]]$grid) {
    $width = $grid[0].Length
    $height = $grid.Count
    $widths = @($grid | ForEach-Object { $_.Length })
    if (@($widths | Where-Object { $_ -ne $width }).Count) { throw 'Map has uneven row widths' }
    $spawns = @(); $upgrades = @()
    for ($y=0; $y -lt $height; $y++) {
        for ($x=0; $x -lt $width; $x++) {
            $value = $grid[$y][$x].ToString()
            if ($value -in @('1','2','a','b')) { $spawns += [ordered]@{ label=$value; x=$x; y=$y } }
            if ($value -eq 'U') { $upgrades += "$x,$y" }
        }
    }
    $symmetry = [ordered]@{}
    foreach ($mode in @('mirrorX','mirrorY','rotate180')) {
        $differences = @()
        for ($y=0; $y -lt $height; $y++) {
            for ($x=0; $x -lt $width; $x++) {
                $otherX = if ($mode -eq 'mirrorY') { $x } else { $width-1-$x }
                $otherY = if ($mode -eq 'mirrorX') { $y } else { $height-1-$y }
                if (($y*$width+$x) -ge ($otherY*$width+$otherX)) { continue }
                $value = Cell $grid[$y] $x
                $other = Cell $grid[$otherY] $otherX
                if ($value -cne $other) {
                    $differences += [ordered]@{ first="$x,$y"; firstCell=$value; second="$otherX,$otherY"; secondCell=$other }
                }
            }
        }
        $symmetry[$mode] = [ordered]@{ symmetric=($differences.Count -eq 0); mismatchPairs=$differences.Count; examples=@($differences | Select-Object -First 6) }
    }
    [ordered]@{ width=$width; height=$height; rowWidths=$widths; spawns=$spawns; upgradeCells=$upgrades; symmetry=$symmetry }
}
$text = [IO.File]::ReadAllText($ReferencePath)
$referenceGrid = @(Read-Grid $text '9.1')
$gddGrid = @(Read-Grid ([IO.File]::ReadAllText($gddPath)) '17.1')
$reference = Inspect-Grid $referenceGrid
$gdd = Inspect-Grid $gddGrid
# Independent expected fixture copied from the prose claim in reference section 9.1.
$claimedUpgrades = @('6,3','6,7','4,5','8,5')
$missingUpgrades = @($claimedUpgrades | Where-Object { $_ -notin $reference.upgradeCells })
$extraUpgrades = @($reference.upgradeCells | Where-Object { $_ -notin $claimedUpgrades })
$changedCells = @()
if ($reference.width -eq $gdd.width -and $reference.height -eq $gdd.height) {
    for ($y=0; $y -lt $reference.height; $y++) {
        for ($x=0; $x -lt $reference.width; $x++) {
            $before = Cell $gddGrid[$y] $x
            $after = Cell $referenceGrid[$y] $x
            if ($before -cne $after) { $changedCells += [ordered]@{ x=$x; y=$y; gdd=$before; reference=$after } }
        }
    }
}
$roundTrips = 0
for ($y=0; $y -lt 11; $y++) {
    for ($x=0; $x -lt 13; $x++) {
        $worldX = $x+0.5; $worldY = -$y-0.5
        if ([math]::Floor($worldX) -ne $x -or [math]::Floor(-$worldY) -ne $y) { throw 'Coordinate center round-trip failed' }
        $roundTrips++
    }
}
$salt = [regex]::Match($text, '"authSalt":\s*"([0-9a-fA-F]+)"').Groups[1].Value
$score = 12*20 + 2*250 + 2*50 + 100*5 + 2*150
$gold = [math]::Floor((100 + [math]::Min(120,[math]::Floor($score/25)) + 2*35 + 40)*1.5)
$report = [ordered]@{
    inspection='Read-only document and arithmetic model, NOT a Unity/game test'
    source='References/' + [IO.Path]::GetFileName($ReferencePath)
    sourceSha256=(Get-FileHash -LiteralPath $ReferencePath -Algorithm SHA256).Hash
    referenceMap=$reference
    gddMap=$gdd
    claimedUpgradeCells=$claimedUpgrades
    missingUpgradeCells=$missingUpgrades
    extraUpgradeCells=$extraUpgrades
    changedCellsFromGdd=$changedCells
    coordinateCenterRoundTrips=$roundTrips
    profileSaltBytesInExample=($salt.Length/2)
    referenceRewardExample=[ordered]@{ score=$score; gold=$gold; balanceAndPlayabilityNotTested=$true }
}
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($OutputPath)) | Out-Null
[IO.File]::WriteAllText($OutputPath, ($report | ConvertTo-Json -Depth 12), (New-Object Text.UTF8Encoding($false)))
Write-Output "Map: $($reference.width)x$($reference.height); row widths: $($reference.rowWidths -join ',')"
Write-Output "U actual: $($reference.upgradeCells -join '; '); missing: $($missingUpgrades -join '; '); extra: $($extraUpgrades -join '; ')"
foreach ($mode in $reference.symmetry.Keys) { Write-Output "$mode mismatch pairs=$($reference.symmetry[$mode].mismatchPairs)" }
Write-Output "Center round-trips=$roundTrips; example salt bytes=$($salt.Length/2); example score=$score gold=$gold"
