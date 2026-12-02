[CmdletBinding()]
param([switch]$Core)
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$projectRoot = Join-Path $repoRoot 'Unity/AlcheBoom'
$assetRoot = Join-Path $projectRoot 'Assets/_Project'
$logDir = Join-Path $repoRoot 'artifacts/foundation/static'
[IO.Directory]::CreateDirectory($logDir) | Out-Null
$failures = New-Object 'Collections.Generic.List[string]'
function Check([bool]$valid, [string]$message) { if (-not $valid) { $failures.Add($message) } }
try {
    # Parse scripts before executing project tooling.
    foreach ($script in Get-ChildItem $PSScriptRoot -Filter '*.ps1') {
        $parseErrors = $null; $tokens = $null
        $null = [Management.Automation.Language.Parser]::ParseFile($script.FullName, [ref]$tokens, [ref]$parseErrors)
        foreach ($parseError in $parseErrors) { $failures.Add("PowerShell parse: $($script.Name): $($parseError.Message)") }
    }
    & (Join-Path $PSScriptRoot 'sync-kb01.ps1') -Check
    $guids = @{}
    foreach ($file in @(Get-Item $assetRoot) + @(Get-ChildItem $assetRoot -Recurse -Force | Where-Object { $_.Extension -ne '.meta' })) {
        Check (Test-Path -LiteralPath ($file.FullName + '.meta')) "Missing meta: $($file.Name)"
    }
    foreach ($meta in @(Get-Item ($assetRoot + '.meta')) + @(Get-ChildItem $assetRoot -Recurse -Filter '*.meta')) {
        $guid = [regex]::Match([IO.File]::ReadAllText($meta.FullName), '(?m)^guid: ([0-9a-f]{32})').Groups[1].Value
        Check ($guid.Length -eq 32) "Invalid GUID: $($meta.Name)"
        Check (-not $guids.ContainsKey($guid)) "Duplicate GUID: $($meta.Name)"
        $guids[$guid] = $meta.FullName
        Check (Test-Path -LiteralPath $meta.FullName.Substring(0,$meta.FullName.Length-5)) "Orphan meta: $($meta.Name)"
    }
    foreach ($scene in Get-ChildItem (Join-Path $assetRoot 'Scenes') -Filter '*.unity') {
        $content = [IO.File]::ReadAllText($scene.FullName)
        foreach ($match in [regex]::Matches($content, 'guid: ([0-9a-f]{32})')) { Check ($guids.ContainsKey($match.Groups[1].Value)) "Unresolved scene GUID: $($scene.Name)" }
        Check ($content.Contains('orthographic: 1')) "Missing 2D camera: $($scene.Name)"
        Check (-not $content.Contains('@')) "Unreplaced scene template: $($scene.Name)"
    }
    $assemblies = @{}
    foreach ($file in Get-ChildItem $assetRoot -Recurse -Filter '*.asmdef') {
        $definition = Get-Content -Raw -LiteralPath $file.FullName | ConvertFrom-Json
        Check (-not $assemblies.ContainsKey($definition.name)) "Duplicate assembly: $($definition.name)"
        $assemblies[$definition.name] = $definition
    }
    $expectedReferences = @{
        'AlcheBoom.Contracts' = @(); 'AlcheBoom.Simulation' = @('AlcheBoom.Contracts');
        'AlcheBoom.Controllers' = @('AlcheBoom.Contracts','Unity.InputSystem');
        'AlcheBoom.Presentation' = @('AlcheBoom.Contracts');
        'AlcheBoom.Bootstrap' = @('AlcheBoom.Contracts','AlcheBoom.Simulation','AlcheBoom.Controllers','AlcheBoom.Presentation','Unity.InputSystem')
    }
    foreach ($name in $expectedReferences.Keys) {
        Check ($assemblies.ContainsKey($name)) "Missing assembly $name"
        $actual = @($assemblies[$name].references | Sort-Object) -join ','
        $expected = @($expectedReferences[$name] | Sort-Object) -join ','
        Check ($actual -eq $expected) "Assembly dependency boundary violated: $name"
    }
    foreach ($name in @('Contracts','Simulation')) {
        Check ($assemblies["AlcheBoom.$name"].noEngineReferences -eq $true) "Core allows engine reference: $name"
        foreach ($file in Get-ChildItem (Join-Path $assetRoot "Scripts/$name") -Filter '*.cs') {
            Check (-not ([IO.File]::ReadAllText($file.FullName) -match '\bUnity(?:Engine|Editor)\.')) "Core imports engine: $($file.Name)"
        }
    }
    Check ($assemblies['AlcheBoom.Editor'].includePlatforms -contains 'Editor') 'Editor assembly is not Editor-only'
    foreach ($name in @('AlcheBoom.EditModeTests','AlcheBoom.PlayModeTests')) {
        Check ($assemblies[$name].optionalUnityReferences -contains 'TestAssemblies') "Tests leak to runtime build: $name"
    }
    # Exact allowed runtime dependencies form a DAG. Test assemblies are leaves.
    $manifest = Get-Content -Raw (Join-Path $projectRoot 'Packages/manifest.json') | ConvertFrom-Json
    $lock = Get-Content -Raw (Join-Path $projectRoot 'Packages/packages-lock.json') | ConvertFrom-Json
    foreach ($dependency in $manifest.dependencies.PSObject.Properties) {
        Check ($lock.dependencies.($dependency.Name).version -eq $dependency.Value) "Manifest/lock mismatch: $($dependency.Name)"
    }
    foreach ($jsonFile in Get-ChildItem (Join-Path $projectRoot 'Packages'),(Join-Path $assetRoot 'Data') -Recurse -Filter '*.json') {
        $null = Get-Content -Raw -LiteralPath $jsonFile.FullName | ConvertFrom-Json
    }
    $inputAsset = Get-Content -Raw (Join-Path $assetRoot 'Data/FoundationInput.json') | ConvertFrom-Json
    foreach ($map in $inputAsset.maps) {
        foreach ($binding in $map.bindings) {
            # A control-name catalog, not a second player/key mapping.
            Check ($binding.path -cmatch '^<Keyboard>/([a-z]|upArrow|leftArrow|downArrow|rightArrow|enter|escape|slash)$') "Unknown baseline Input System control name: $($binding.path)"
        }
    }
    $settings = [IO.File]::ReadAllText((Join-Path $projectRoot 'ProjectSettings/EditorSettings.asset'))
    Check ($settings -match 'm_SerializationMode: 2') 'Force Text is not set'
    Check ([IO.File]::ReadAllText((Join-Path $projectRoot 'ProjectSettings/VersionControlSettings.asset')).Contains('Visible Meta Files')) 'Visible Meta Files is not set'
    Check ([IO.File]::ReadAllText((Join-Path $projectRoot 'ProjectSettings/ProjectSettings.asset')).Contains('activeInputHandler: 1')) 'Input System only is not set'
    $buildSettings = [IO.File]::ReadAllText((Join-Path $projectRoot 'ProjectSettings/EditorBuildSettings.asset'))
    $buildScenes = @([regex]::Matches($buildSettings, '(?m)^    path: (.+)$') | ForEach-Object { $_.Groups[1].Value.Trim() })
    Check (($buildScenes -join ',') -eq 'Assets/_Project/Scenes/Bootstrap.unity,Assets/_Project/Scenes/FoundationSandbox.unity') 'Build scene list/order is incorrect'
    foreach ($match in [regex]::Matches($buildSettings, 'guid: ([0-9a-f]{32})')) { Check ($guids.ContainsKey($match.Groups[1].Value)) 'Build scene GUID unresolved' }
    $report = @("Static checks UTC=$((Get-Date).ToUniversalTime().ToString('o'))", "Assets GUIDs=$($guids.Count); assemblies=$($assemblies.Count); failures=$($failures.Count)")
    if ($failures.Count -gt 0) { $report += $failures; $report | Set-Content (Join-Path $logDir 'verification.log') -Encoding utf8; throw ($failures -join "`n") }
    $report += 'PASS static source/metadata checks. Unity import/compile/resolve/runtime are NOT verified.'
    $report | Set-Content (Join-Path $logDir 'verification.log') -Encoding utf8
    $report | Write-Output
    if ($Core) {
        $coreProject = Join-Path $PSScriptRoot 'Foundation.CoreChecks/Foundation.CoreChecks.csproj'
        & dotnet run --project $coreProject --configuration Release 2>&1 | Tee-Object -FilePath (Join-Path $logDir 'core.log')
        if ($LASTEXITCODE -ne 0) { throw "Core executable check failed: $LASTEXITCODE" }
    }
    exit 0
} catch {
    $_.Exception.Message | Out-File (Join-Path $logDir 'verification.log') -Encoding utf8 -Append
    Write-Error $_.Exception.Message
    exit 1
}
