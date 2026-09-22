param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'
$migrationPath = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000103.sql'
$rollbackPath = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000103_rollback.sql'
$migration0104Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000104.sql'
$rollback0104Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000104_rollback.sql'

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

$playersSource = Get-Content -LiteralPath $playersPath -Raw
$migrationSource = Get-Content -LiteralPath $migrationPath -Raw
$rollbackSource = Get-Content -LiteralPath $rollbackPath -Raw
$migration0104Source = Get-Content -LiteralPath $migration0104Path -Raw
$rollback0104Source = Get-Content -LiteralPath $rollback0104Path -Raw

Assert-Equal 3 ([regex]::Matches($playersSource, 'skillPid == 7000101 \|\| skillPid == 7000102 \|\| skillPid == 7000103 \|\| skillPid == 7000104').Count) 'native-catalog-and-both-wire-gates-contain-four-client-skills'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000103[\s\S]*?requiredPlayerLevel = 48;[\s\S]*?requiredExperience = 50000;[\s\S]*?requiredPlayerLevel = 56;[\s\S]*?requiredExperience = 115000;').Count) '7000103-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000103[\s\S]*?new int\[3\] \{ 22, 26, 31 \}').Count) '7000103-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000104[\s\S]*?requiredPlayerLevel = 68;[\s\S]*?requiredExperience = 145000;[\s\S]*?requiredPlayerLevel = 76;[\s\S]*?requiredExperience = 220000;').Count) '7000104-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000104[\s\S]*?new int\[3\] \{ 35, 51, 66 \}').Count) '7000104-exact-mp-costs'
Assert-Equal 0 ([regex]::Matches($playersSource, 'IsV25Job14NativeMartialSkill[\s\S]{0,300}75010[0-3]').Count) 'pet-family-not-native-player-skill'

Assert-Equal 1 ([regex]::Matches($migrationSource, "7000103, N'Huyết Vũ Bạo - Đấu', 125, 125, 22, 40").Count) '7000103-base-client-values'
Assert-Equal 1 ([regex]::Matches($migrationSource, "32000, 4, 0, 2, 0, 203").Count) '7000103-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migrationSource, "3, 1, 0, '125;150;160'").Count) '7000103-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migrationSource, 'V25_JOB14_SKILL_7000103_20260922').Count) '7000103-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollbackSource, 'V25_JOB14_SKILL_7000103_20260922').Count) '7000103-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0104Source, "7000104, N'Huyết Vũ Bạo - Quang', 160, 160, 35, 60").Count) '7000104-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0104Source, "125000, 4, 0, 3, 4, 204").Count) '7000104-stage-effect-area-contract'
Assert-Equal 1 ([regex]::Matches($migration0104Source, "4, 3, 0, '160;230;370'").Count) '7000104-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0104Source, 'V25_JOB14_SKILL_7000104_20260922').Count) '7000104-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0104Source, 'V25_JOB14_SKILL_7000104_20260922').Count) '7000104-rollback-is-marker-scoped'

Write-Host 'PASS V25 Job14 native martial catalog regression suite'
