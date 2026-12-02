[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)]
    [ValidateSet('EditMode','PlayMode','BuildWindows','SmokeWindows')]
    [string]$Action,
    [string]$EditorPath = $env:UNITY_EDITOR_PATH,
    [ValidateRange(10,7200)][int]$TimeoutSeconds = 1200
)
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $repoRoot 'Unity/AlcheBoom'
$artifactRoot = Join-Path $repoRoot 'artifacts/foundation'
$runId = (Get-Date).ToUniversalTime().ToString('yyyyMMddTHHmmssfffZ') + '-' + $Action
$runDir = Join-Path $artifactRoot $runId
[IO.Directory]::CreateDirectory($runDir) | Out-Null
$toolLog = Join-Path $runDir 'tool.log'
$unityLog = Join-Path $runDir 'unity.log'
$resultsPath = Join-Path $runDir 'results.xml'
$buildPath = Join-Path $artifactRoot 'build/AlcheBoom.exe'
$exitCode = 2
$message = ''
function Write-ToolLog([string]$value) {
    $value | Out-File -LiteralPath $toolLog -Encoding utf8 -Append
    Write-Output $value
}
function Run-Process([string]$filePath, [string[]]$arguments) {
    # Windows file names cannot contain a quote. All arguments are literal paths/flags.
    if ($filePath.Contains('"') -or @($arguments | Where-Object { $_.Contains('"') }).Count -gt 0) { throw 'Invalid quote in process argument.' }
    $quoted = @($arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '
    $process = Start-Process -FilePath $filePath -ArgumentList $quoted -PassThru -WindowStyle Hidden
    $null = $process.Handle
    if (-not $process.WaitForExit($TimeoutSeconds * 1000)) {
        $process.Kill()
        $process.WaitForExit()
        throw "Process timed out after $TimeoutSeconds seconds. See unity.log."
    }
    $process.Refresh()
    return $process.ExitCode
}
try {
    Write-ToolLog "Action=$Action UTC=$runId"
    if ($Action -eq 'SmokeWindows') {
        if (-not (Test-Path -LiteralPath $buildPath -PathType Leaf)) { throw 'No Windows foundation build. Run BuildWindows first.' }
        $exitCode = 5
        $nativeExit = Run-Process $buildPath @('-batchmode','-nographics','-logFile',$unityLog,'-foundationSmoke')
        if ($nativeExit -ne 0) { throw "Player exit code $nativeExit." }
        if (-not (Test-Path $unityLog) -or -not (Select-String -LiteralPath $unityLog -SimpleMatch 'ALCHE_BOOM_FOUNDATION_SMOKE_OK' -Quiet)) { throw 'Player exited without foundation smoke marker.' }
        $message = 'Headless Windows smoke marker found. Visible/offline/manual input checks remain separate.'
    } else {
        $versionText = [IO.File]::ReadAllText((Join-Path $projectPath 'ProjectSettings/ProjectVersion.txt'))
        $expectedVersion = [regex]::Match($versionText, '(?m)^m_EditorVersion: (\S+)').Groups[1].Value
        if ([string]::IsNullOrWhiteSpace($EditorPath)) { throw "Missing Unity Editor $expectedVersion. Pass -EditorPath or set UNITY_EDITOR_PATH. See docs/unity-setup.md." }
        if (-not (Test-Path -LiteralPath $EditorPath -PathType Leaf)) { throw "Editor executable does not exist. Install Unity $expectedVersion and pass its Editor/Unity.exe." }
        $editorItem = Get-Item -LiteralPath $EditorPath
        $actualVersion = $editorItem.VersionInfo.ProductVersion
        if ($actualVersion -notmatch ('^' + [regex]::Escape($expectedVersion) + '(?:\W|$)')) { throw "Wrong Editor patch: expected $expectedVersion; found '$actualVersion'. Do not open this project in an older Editor." }
        if (Test-Path -LiteralPath (Join-Path $projectPath 'Temp/UnityLockfile')) { throw 'Project is open in another Unity process. Close it before batch tests/build.' }
        Write-ToolLog "Editor=$actualVersion"
        $arguments = @('-batchmode','-projectPath',$projectPath,'-buildTarget','StandaloneWindows64','-logFile',$unityLog)
        if ($Action -eq 'BuildWindows') {
            # A fresh successful build stamp is required before reporting success.
            $env:ALCHE_BOOM_BUILD_PATH = $buildPath
            $arguments += @('-quit','-executeMethod','AlcheBoom.Editor.FoundationBuild.BuildWindows')
        } else {
            # Test Runner manages shutdown; -quit would race the tests.
            $arguments += @('-runTests','-testPlatform',$Action,'-testResults',$resultsPath,'-assemblyNames',"AlcheBoom.$($Action)Tests")
        }
        $exitCode = 3
        $nativeExit = Run-Process $EditorPath $arguments
        if ($nativeExit -ne 0) { throw "Unity exit code $nativeExit. See unity.log." }
        if ($Action -eq 'BuildWindows') {
            if (-not (Test-Path -LiteralPath $buildPath) -or -not (Select-String -LiteralPath $unityLog -SimpleMatch 'ALCHE_BOOM_BUILD_OK' -Quiet)) { throw 'Build did not produce the executable and success marker.' }
            $message = 'Windows x64 foundation build succeeded. Runtime startup not yet checked.'
        } else {
            $exitCode = 4
            if (-not (Test-Path -LiteralPath $resultsPath)) { throw 'Missing test XML; do not infer success from Editor exit code.' }
            [xml]$testXml = Get-Content -Raw -LiteralPath $resultsPath
            $testRun = $testXml.SelectSingleNode('/test-run')
            if ($null -eq $testRun -or [int]$testRun.total -le 0 -or [int]$testRun.failed -ne 0 -or [int]$testRun.skipped -ne 0 -or $testRun.result -ne 'Passed') { throw 'Tests missing, failed, skipped or inconclusive. Inspect results.xml.' }
            $message = "Executed $($testRun.total) tests: Passed. Results in results.xml."
        }
    }
    $exitCode = 0
} catch {
    $message = $_.Exception.Message
} finally {
    Write-ToolLog "Exit=$exitCode $message"
    $summary = [ordered]@{ action=$Action; run=$runId; exitCode=$exitCode; message=$message; log=$(if(Test-Path $unityLog){'unity.log'}else{'tool.log'}); results=$(if(Test-Path $resultsPath){'results.xml'}else{$null}) }
    $summary | ConvertTo-Json | Out-File -LiteralPath (Join-Path $runDir 'summary.json') -Encoding utf8
    Write-Output "Evidence: artifacts/foundation/$runId"
}
exit $exitCode
