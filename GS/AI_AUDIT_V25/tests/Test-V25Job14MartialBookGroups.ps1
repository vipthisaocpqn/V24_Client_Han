param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$policyPath = Join-Path $gsRoot 'RxjhServer\V25Job14MartialBookPolicy.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'
$migrationPath = Join-Path $gsRoot 'migrations\20260923_v25_job14_ascension_groups_7004_7006.sql'

foreach ($requiredPath in $policyPath, $playersPath, $migrationPath) {
    if (-not (Test-Path -LiteralPath $requiredPath)) {
        throw "Missing required file: $requiredPath"
    }
}

$policySource = Get-Content -LiteralPath $policyPath -Raw
$policySource = $policySource -replace 'namespace RxjhServer;', "namespace RxjhServer {"
$policySource += "`r`n}"
Add-Type -TypeDefinition $policySource -Language CSharp

function Assert-Equal {
    param($Expected, $Actual, [string]$Name)
    if ($Expected -ne $Actual) {
        throw "FAIL ${Name}: expected=$Expected actual=$Actual"
    }
    Write-Host "PASS $Name"
}

$expected = @{
    1000002211 = @(7000405)
    1000002212 = @(7000406)
    1000002213 = @(7000407)
    1000002214 = @(7000601,7000602)
    1000002215 = @(7004101,7004102)
    1000002216 = @(7004201,7004202)
    1000002217 = @(7004301,7004302)
    1000002218 = @(7004401,7004402)
    1000002219 = @(7004501,7004502)
    1000002220 = @(7006101,7006102)
    1000002221 = @(7006201,7006202)
}

foreach ($entry in $expected.GetEnumerator()) {
    [int[]]$actual = $null
    Assert-Equal $true ([RxjhServer.V25Job14MartialBookPolicy]::TryGetSkillGroup([int]$entry.Key, [ref]$actual)) "book-$($entry.Key)-handled"
    Assert-Equal (($entry.Value -join ',')) (($actual -join ',')) "book-$($entry.Key)-exact-group"
}

[int[]]$unknown = $null
Assert-Equal $false ([RxjhServer.V25Job14MartialBookPolicy]::TryGetSkillGroup(1000009999, [ref]$unknown)) 'unknown-book-not-handled'

$playersSource = Get-Content -LiteralPath $playersPath -Raw
$methodStart = $playersSource.IndexOf('private bool TryUseV25MartialBook')
$methodEnd = $playersSource.IndexOf("`n`tpublic void ", $methodStart)
if ($methodStart -lt 0 -or $methodEnd -le $methodStart) {
    throw 'Unable to isolate TryUseV25MartialBook source'
}
$bookMethodSource = $playersSource.Substring($methodStart, $methodEnd - $methodStart)
Assert-Equal 1 ([regex]::Matches($playersSource, 'phase=group_preflight').Count -gt 0) 'group-preflight-present'
Assert-Equal 1 ([regex]::Matches($bookMethodSource, 'new LoaiVoCong\(skill\.FLD_PID\)').Count) 'exact-pid-construction'
Assert-Equal 0 ([regex]::Matches($bookMethodSource, 'LoaiVoCong\.[^\s(]+\(\s*this').Count) 'no-ambiguous-job-type-index-book-learning'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_MARTIAL_BOOK_GROUP\|phase=learned').Count) 'group-learn-marker'

$migrationSource = Get-Content -LiteralPath $migrationPath -Raw
foreach ($skillPid in 7004101,7004102,7004201,7004202,7004301,7004302,7004401,7004402,7004501,7004502,7006101,7006102,7006201,7006202) {
    Assert-Equal 1 ([regex]::Matches($migrationSource, "\($skillPid,").Count) "migration-$skillPid-exactly-once"
}

Write-Host 'PASS V25 Job14 grouped martial-book regression suite'
