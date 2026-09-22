param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$policyPath = Join-Path $gsRoot 'RxjhServer\V25Job14CombatRangePolicy.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'

if (-not (Test-Path -LiteralPath $policyPath)) {
    throw "Missing production policy: $policyPath"
}

$policySource = Get-Content -LiteralPath $policyPath -Raw
$policySource = $policySource -replace 'namespace RxjhServer;', "namespace RxjhServer {"
$policySource += "`r`n}"
Add-Type -TypeDefinition $policySource -Language CSharp

function Assert-Equal {
    param(
        [Parameter(Mandatory = $true)] $Expected,
        [Parameter(Mandatory = $true)] $Actual,
        [Parameter(Mandatory = $true)] [string] $Name
    )
    if ($Expected -ne $Actual) {
        throw "FAIL ${Name}: expected=$Expected actual=$Actual"
    }
    Write-Host "PASS $Name"
}

Assert-Equal 200.0 ([RxjhServer.V25Job14CombatRangePolicy]::ResolveMonsterAttackRange($true, 14, 80.0, 200.0)) 'v25-job14-uses-configured-ranged-contract'
Assert-Equal 80.0 ([RxjhServer.V25Job14CombatRangePolicy]::ResolveMonsterAttackRange($false, 14, 80.0, 200.0)) 'v24-job14-preserves-legacy-default'
Assert-Equal 80.0 ([RxjhServer.V25Job14CombatRangePolicy]::ResolveMonsterAttackRange($true, 13, 80.0, 200.0)) 'other-v25-job-preserves-existing-switch'
Assert-Equal $true ([RxjhServer.V25Job14CombatRangePolicy]::UsesV25Job14Range($true, 14)) 'v25-job14-policy-enabled'
Assert-Equal $false ([RxjhServer.V25Job14CombatRangePolicy]::UsesV25Job14Range($false, 14)) 'v24-policy-disabled'

$playersSource = Get-Content -LiteralPath $playersPath -Raw
Assert-Equal 1 ([regex]::Matches($playersSource, 'case 14:\s*\r?\n\s*if \(V25Job14CombatRangePolicy\.UsesV25Job14Range').Count) 'job14-range-case-present-once'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_ATTACK_RANGE\|skillPid=').Count) 'range-decision-marker-present-once'
Assert-Equal 1 ([regex]::Matches($playersSource, 'configuredRangedRange: World\.').Count) 'uses-runtime-ranged-config'
Assert-Equal 1 ([regex]::Matches($playersSource, 'goto default;\s*\r?\n\s*default:').Count) 'non-v25-job14-falls-back-to-legacy-default'

Write-Host 'PASS V25 Job14 combat range regression suite'
