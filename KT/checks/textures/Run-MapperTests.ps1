# Run from PowerShell after building the two Google Test executables.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$BuildDir,
    [Parameter(Mandatory=$true)][string]$LogDir,
    [ValidateSet('before','3622','3626','both')][string]$Stage='both'
)

$ErrorActionPreference = 'Stop'
$build = (Resolve-Path -LiteralPath $BuildDir).Path
$null = New-Item -ItemType Directory -Path $LogDir -Force
$logs = (Resolve-Path -LiteralPath $LogDir).Path
$filter = 'LinearMapper3622.*:GridMapper3626.*:TextureAtlas.*:HLodDefClass.*:SoundRenderObjDefClass.*'
$bad = $false
foreach ($game in @('g','z')) {
    $exe = Join-Path $build "Tests\Google\Release\${game}_googletest.exe"
    $stem = Join-Path $logs "$Stage-$game"
    $runDir = Join-Path $build "mapper-runs\$Stage-$game"
    $null = New-Item -ItemType Directory -Path $runDir -Force
    Push-Location -LiteralPath $runDir
    try {
        & $exe -useCwd "--gtest_filter=$filter" "--gtest_output=xml:$stem.xml" --gtest_color=no 2>&1 |
            Out-File -LiteralPath "$stem.log" -Encoding utf8
        $code = $LASTEXITCODE
    } finally {
        Pop-Location
    }
    if (-not (Test-Path -LiteralPath "$stem.xml")) { throw "No XML produced by $exe (exit $code)" }
    [xml]$report = Get-Content -LiteralPath "$stem.xml" -Raw
    $suites = @($report.testsuites.testsuite)
    $total = [int]$report.testsuites.tests
    $failed = [int]$report.testsuites.failures
    $skipped = [int]$report.testsuites.skipped
    "$game $Stage -- exit $code, $total tests, $failed failed, $skipped skipped"
    foreach ($suite in $suites) { "  $($suite.name) -- $($suite.tests) tests, $($suite.failures) failed" }
    # Baseline runs and runs with just one patch must still expose the other defect.
    $expected = @()
    if ($Stage -in @('before','3626')) {
        $expected += @('LinearMapper3622.StationaryIniOffsetSurvivesResetAndMatrixUpdate',
                       'LinearMapper3622.ResetRestartsScrollAndRefreshesTime',
                       'LinearMapper3622.ClampedCopyRetainsOriginalOffset')
    }
    if ($Stage -in @('before','3622')) {
        $expected += @('GridMapper3626.TenFrameIniReversesFromZeroToNine',
                       'GridMapper3626.ReverseSkipsWholeCyclesAndKeepsFraction',
                       'GridMapper3626.LargeTickDeltaDoesNotChangeDirection',
                       'GridMapper3626.AllFrameCountsInAnEightByEightGrid')
    }
    $actual = @($report.SelectNodes('//testcase[failure]') | ForEach-Object { "$($_.classname).$($_.name)" })
    $expectedCode = if ($expected.Count) { 1 } else { 0 }
    if ($total -ne 20 -or $skipped -or $code -ne $expectedCode -or $failed -ne $expected.Count -or
        (($actual | Sort-Object) -join ',') -ne (($expected | Sort-Object) -join ',')) {
        $bad = $true
        "  Unexpected result. See $stem.log"
    }
}
if ($bad) { throw "Unexpected mapper test result for $Stage." }
