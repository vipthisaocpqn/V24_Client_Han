param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$policyPath = Join-Path $gsRoot 'RxjhServer\V25Job14SkillPolicy.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'

if (-not (Test-Path -LiteralPath $policyPath)) {
    throw "Missing production policy: $policyPath"
}

$policySource = Get-Content -LiteralPath $policyPath -Raw
# Windows PowerShell's compiler does not understand file-scoped namespaces.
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

foreach ($skillPid in 750100, 750101, 750102, 750103) {
    Assert-Equal $true ([RxjhServer.V25Job14SkillPolicy]::IsLegacyPetOnlySkill($skillPid)) "pet-family-$skillPid"
    Assert-Equal $false ([RxjhServer.V25Job14SkillPolicy]::MayAutoLearnPlayerSkill($true, 14, $skillPid)) "v25-job14-reject-$skillPid"
}

Assert-Equal $false ([RxjhServer.V25Job14SkillPolicy]::IsLegacyPetOnlySkill(7000101)) 'native-7000101-not-pet'
Assert-Equal $true ([RxjhServer.V25Job14SkillPolicy]::MayAutoLearnPlayerSkill($true, 14, 7000101)) 'v25-job14-allows-native-7000101'
Assert-Equal $true ([RxjhServer.V25Job14SkillPolicy]::MayAutoLearnPlayerSkill($false, 14, 750101)) 'v24-behavior-preserved'
Assert-Equal $true ([RxjhServer.V25Job14SkillPolicy]::MayAutoLearnPlayerSkill($true, 13, 750101)) 'other-job-behavior-preserved'

# Only native V25 Job14 martial skills lower the legacy base floor.  The
# production handler still applies each row's FLD_TIME after this floor.
Assert-Equal 1000 ([RxjhServer.V25Job14SkillPolicy]::ResolveBaseAttackCooldownMs($true, 14, $true)) 'v25-job14-native-base-cooldown'
Assert-Equal 1500 ([RxjhServer.V25Job14SkillPolicy]::ResolveBaseAttackCooldownMs($false, 14, $true)) 'v24-job14-base-cooldown-preserved'
Assert-Equal 1500 ([RxjhServer.V25Job14SkillPolicy]::ResolveBaseAttackCooldownMs($true, 13, $true)) 'other-job-base-cooldown-preserved'
Assert-Equal 1500 ([RxjhServer.V25Job14SkillPolicy]::ResolveBaseAttackCooldownMs($true, 14, $false)) 'non-native-skill-base-cooldown-preserved'

# Model the production collision: 7000101 and 750101 both occupy martial
# type/index 0/1.  Applying the legacy Job14 candidates through the V25 policy
# must leave the already learned native skill untouched.
$slot01 = 7000101
foreach ($candidate in 750101, 750102, 750103) {
    if ([RxjhServer.V25Job14SkillPolicy]::MayAutoLearnPlayerSkill($true, 14, $candidate)) {
        $slot01 = $candidate
    }
}
Assert-Equal 7000101 $slot01 'native-slot-survives-auto-helper'

$playersSource = Get-Content -LiteralPath $playersPath -Raw
$policyCallCount = ([regex]::Matches($playersSource, 'V25Job14SkillPolicy\.MayAutoLearnPlayerSkill')).Count
Assert-Equal 2 $policyCallCount 'both-auto-learn-paths-guarded'
Assert-Equal 2 ([regex]::Matches($playersSource, 'V25JOB14_SKILL_AUTO_SKIP')).Count 'both-auto-learn-paths-logged'

Write-Host 'PASS V25 Job14 skill auto-learn regression suite'
