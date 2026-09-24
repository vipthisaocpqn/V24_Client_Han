param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'
$migrationPath = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000103.sql'
$rollbackPath = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000103_rollback.sql'
$migration0104Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000104.sql'
$rollback0104Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000104_rollback.sql'
$migration0105Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000105.sql'
$rollback0105Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000105_rollback.sql'
$migration0401Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000401.sql'
$rollback0401Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000401_rollback.sql'
$migration0402Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000402.sql'
$rollback0402Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000402_rollback.sql'
$migration0403Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000403.sql'
$rollback0403Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000403_rollback.sql'
$migration0404Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000404.sql'
$rollback0404Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000404_rollback.sql'
$migration0501Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000501.sql'
$rollback0501Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000501_rollback.sql'
$skill0405ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000405_contract.json'
$skill0406ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000406_contract.json'
$skill0407ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000407_contract.json'
$skill0501ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000501_contract.json'
$skill0502ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000502_contract.json'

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
$migration0105Source = Get-Content -LiteralPath $migration0105Path -Raw
$rollback0105Source = Get-Content -LiteralPath $rollback0105Path -Raw
$migration0401Source = Get-Content -LiteralPath $migration0401Path -Raw
$rollback0401Source = Get-Content -LiteralPath $rollback0401Path -Raw
$migration0402Source = Get-Content -LiteralPath $migration0402Path -Raw
$rollback0402Source = Get-Content -LiteralPath $rollback0402Path -Raw
$migration0403Source = Get-Content -LiteralPath $migration0403Path -Raw
$rollback0403Source = Get-Content -LiteralPath $rollback0403Path -Raw
$migration0404Source = Get-Content -LiteralPath $migration0404Path -Raw
$rollback0404Source = Get-Content -LiteralPath $rollback0404Path -Raw
$migration0501Source = Get-Content -LiteralPath $migration0501Path -Raw
$rollback0501Source = Get-Content -LiteralPath $rollback0501Path -Raw
$migration0502Source = Get-Content -LiteralPath (Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000502.sql') -Raw
$rollback0502Source = Get-Content -LiteralPath (Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000502_rollback.sql') -Raw
$skill0405Contract = Get-Content -LiteralPath $skill0405ContractPath -Raw | ConvertFrom-Json
$skill0406Contract = Get-Content -LiteralPath $skill0406ContractPath -Raw | ConvertFrom-Json
$skill0407Contract = Get-Content -LiteralPath $skill0407ContractPath -Raw | ConvertFrom-Json
$skill0501Contract = Get-Content -LiteralPath $skill0501ContractPath -Raw | ConvertFrom-Json
$skill0502Contract = Get-Content -LiteralPath $skill0502ContractPath -Raw | ConvertFrom-Json

# The V25 combat/effect dialect follows the client version, not the class
# (report 75), so both wire gates are deliberately job-agnostic and no longer
# enumerate the fourteen Job14 PIDs.  Keep asserting that the native catalog
# gate still owns all fourteen client skills and that neither wire gate was
# reverted to a job/per-PID gate.
Assert-Equal 1 ([regex]::Matches($playersSource, 'private bool IsV25Job14NativeMartialSkill\(int skillPid\)[\s\S]{0,1500}?skillPid == 7000101 \|\| skillPid == 7000102 \|\| skillPid == 7000103 \|\| skillPid == 7000104 \|\| skillPid == 7000105 \|\| skillPid == 7000401 \|\| skillPid == 7000402 \|\| skillPid == 7000403 \|\| skillPid == 7000404 \|\| skillPid == 7000405 \|\| skillPid == 7000406 \|\| skillPid == 7000407 \|\| skillPid == 7000501 \|\| skillPid == 7000502').Count) 'native-catalog-gate-contains-fourteen-client-skills'
Assert-Equal 1 ([regex]::Matches($playersSource, 'UsesV25CombatWire\(Players play, int skillPid\)[\s\S]{0,180}?IsV25CombatSession\(play\) && skillPid >= 0;').Count) 'combat-wire-gate-uses-v25-client-dialect'
Assert-Equal 1 ([regex]::Matches($playersSource, 'UsesV25EffectWire\(Players play, int skillPid\)[\s\S]{0,180}?IsV25CombatSession\(play\) && skillPid >= 0;').Count) 'effect-wire-gate-uses-v25-client-dialect'
Assert-Equal 0 ([regex]::Matches($playersSource, 'UsesV25CombatWire\(Players play, int skillPid\)[\s\S]{0,180}?Player_Job').Count) 'combat-wire-gate-is-not-job-gated'
Assert-Equal 0 ([regex]::Matches($playersSource, 'UsesV25EffectWire\(Players play, int skillPid\)[\s\S]{0,180}?Player_Job').Count) 'effect-wire-gate-is-not-job-gated'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000103[\s\S]*?requiredPlayerLevel = 48;[\s\S]*?requiredExperience = 50000;[\s\S]*?requiredPlayerLevel = 56;[\s\S]*?requiredExperience = 115000;').Count) '7000103-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000103[\s\S]*?new int\[3\] \{ 22, 26, 31 \}').Count) '7000103-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000104[\s\S]*?requiredPlayerLevel = 68;[\s\S]*?requiredExperience = 145000;[\s\S]*?requiredPlayerLevel = 76;[\s\S]*?requiredExperience = 220000;').Count) '7000104-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000104[\s\S]*?new int\[3\] \{ 35, 51, 66 \}').Count) '7000104-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000105[\s\S]*?requiredPlayerLevel = 40;[\s\S]*?requiredExperience = 40000;[\s\S]*?requiredPlayerLevel = 60;[\s\S]*?requiredExperience = 130000;').Count) '7000105-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skillPid == 7000105[\s\S]*?new int\[3\] \{ 2, 5, 10 \}').Count) '7000105-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000401\)[\s\S]*?requiredPlayerLevel = 95;[\s\S]*?requiredExperience = 450000;[\s\S]*?requiredPlayerLevel = 100;[\s\S]*?requiredExperience = 500000;').Count) '7000401-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000401\)[\s\S]*?new int\[3\] \{ 100, 120, 160 \}').Count) '7000401-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000402\)[\s\S]*?requiredPlayerLevel = 100;[\s\S]*?requiredExperience = 510000;[\s\S]*?requiredPlayerLevel = 105;[\s\S]*?requiredExperience = 560000;').Count) '7000402-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000402\)[\s\S]*?new int\[3\] \{ 122, 165, 185 \}').Count) '7000402-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000403\)[\s\S]*?requiredPlayerLevel = 96;[\s\S]*?requiredExperience = 460000;[\s\S]*?requiredPlayerLevel = 104;[\s\S]*?requiredExperience = 550000;').Count) '7000403-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000403\)[\s\S]*?new int\[3\] \{ 110, 150, 175 \}').Count) '7000403-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000404\)[\s\S]*?requiredPlayerLevel = 105;[\s\S]*?requiredExperience = 560000;[\s\S]*?requiredPlayerLevel = 110;[\s\S]*?requiredExperience = 600000;').Count) '7000404-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000404\)[\s\S]*?new int\[3\] \{ 165, 185, 200 \}').Count) '7000404-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000405\)[\s\S]*?requiredPlayerLevel = 75;[\s\S]*?requiredExperience = 330000;[\s\S]*?requiredPlayerLevel = 85;[\s\S]*?requiredExperience = 360000;').Count) '7000405-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000405\)[\s\S]*?new int\[3\] \{ 70, 90, 110 \}').Count) '7000405-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000406\)[\s\S]*?requiredPlayerLevel = 94;[\s\S]*?requiredExperience = 440000;[\s\S]*?requiredPlayerLevel = 98;[\s\S]*?requiredExperience = 480000;').Count) '7000406-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000406\)[\s\S]*?new int\[3\] \{ 115, 118, 122 \}').Count) '7000406-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000407\)[\s\S]*?requiredPlayerLevel = 105;[\s\S]*?requiredExperience = 560000;[\s\S]*?requiredPlayerLevel = 110;[\s\S]*?requiredExperience = 600000;').Count) '7000407-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000407\)[\s\S]*?new int\[3\] \{ 140, 145, 150 \}').Count) '7000407-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000404\)[\s\S]{0,100}?return 6;').Count) '7000404-final-rank-promotion-gate'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000405\)[\s\S]{0,100}?return 4;').Count) '7000405-final-rank-promotion-gate'
Assert-Equal 1 ([regex]::Matches($playersSource, 'return skillPid == 7000407 \? 6 : 0;').Count) '7000407-final-rank-promotion-gate'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000501\)[\s\S]*?requiredPlayerLevel = 90;[\s\S]*?requiredExperience = 400000;[\s\S]*?requiredPlayerLevel = 100;[\s\S]*?requiredExperience = 500000;').Count) '7000501-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000501\)[\s\S]*?new int\[3\] \{ 75, 100, 160 \}').Count) '7000501-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000501\)[\s\S]{0,120}?return 5;').Count) '7000501-final-rank-promotion-gate'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000502\)[\s\S]*?requiredPlayerLevel = 95;[\s\S]*?requiredExperience = 450000;[\s\S]*?requiredPlayerLevel = 105;[\s\S]*?requiredExperience = 560000;').Count) '7000502-exact-progression'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000502\)[\s\S]*?new int\[3\] \{ 80, 130, 180 \}').Count) '7000502-exact-mp-costs'
Assert-Equal 1 ([regex]::Matches($playersSource, 'if \(skillPid == 7000502\)[\s\S]{0,120}?return 5;').Count) '7000502-final-rank-promotion-gate'
Assert-Equal 1 ([regex]::Matches($playersSource, 'GetV25Job14MartialPromotionRequirement\(num2,[\s\S]{0,500}?base\.Player_Job_leve < v25RequiredJobLevel').Count) '7000404-promotion-gate-called-before-upgrade'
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
Assert-Equal 1 ([regex]::Matches($migration0105Source, "7000105, N'Huyết Vũ Nguyệt Quang', 202, 202, 2, 15").Count) '7000105-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0105Source, "1200, 4, 0, 1, 0, 205").Count) '7000105-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migration0105Source, "5, 1, 0, '202;285;360'").Count) '7000105-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0105Source, 'V25_JOB14_SKILL_7000105_20260922').Count) '7000105-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0105Source, 'V25_JOB14_SKILL_7000105_20260922').Count) '7000105-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0401Source, "7000401, N'Huyết Vũ Mãn Càn Khôn - Bạo', 550, 550, 100, 90").Count) '7000401-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0401Source, "400000, 4, 0, 1, 4, 205").Count) '7000401-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migration0401Source, "7, 3, 0, '550;600;670'").Count) '7000401-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0401Source, 'V25_JOB14_SKILL_7000401_20260922').Count) '7000401-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0401Source, 'V25_JOB14_SKILL_7000401_20260922').Count) '7000401-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0402Source, "7000402, N'Huyết Vũ Mãn Càn Khôn - Quang', 620, 620, 122, 95").Count) '7000402-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0402Source, "460000, 4, 0, 4, 4, 206").Count) '7000402-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migration0402Source, "8, 3, 0, '620;690;740'").Count) '7000402-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0402Source, 'V25_JOB14_SKILL_7000402_20260922').Count) '7000402-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0402Source, 'V25_JOB14_SKILL_7000402_20260922').Count) '7000402-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0403Source, "7000403, N'Huyết Vũ Kiếp Thiên Hạ - Phá', 600, 600, 110, 93").Count) '7000403-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0403Source, "430000, 4, 0, 4, 0, 207").Count) '7000403-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migration0403Source, "9, 1, 0, '600;670;720'").Count) '7000403-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0403Source, 'V25_JOB14_SKILL_7000403_20260922').Count) '7000403-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0403Source, 'V25_JOB14_SKILL_7000403_20260922').Count) '7000403-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0404Source, "7000404, N'Huyết Vũ Kiếp Thiên Hạ - Quang', 700, 700, 165, 100").Count) '7000404-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0404Source, "510000, 4, 0, 5, 4, 208").Count) '7000404-stage-effect-area-contract'
Assert-Equal 1 ([regex]::Matches($migration0404Source, "10, 3, 0, '700;750;800'").Count) '7000404-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0404Source, 'V25_JOB14_SKILL_7000404_20260922').Count) '7000404-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0404Source, 'V25_JOB14_SKILL_7000404_20260922').Count) '7000404-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0501Source, "7000501,\s*N'.*?'\s*,\s*450,\s*450,\s*75,\s*80").Count) '7000501-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0501Source, "350000, 4, 0, 4, 0, 210").Count) '7000501-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migration0501Source, "15, 1, 0, '450;620;690'").Count) '7000501-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0501Source, 'V25_JOB14_SKILL_7000501_20260922').Count) '7000501-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0501Source, 'V25_JOB14_SKILL_7000501_20260922').Count) '7000501-rollback-is-marker-scoped'
Assert-Equal 1 ([regex]::Matches($migration0502Source, "7000502,\s*N'.*?'\s*,\s*450,\s*450,\s*80,\s*85").Count) '7000502-base-client-values'
Assert-Equal 1 ([regex]::Matches($migration0502Source, "370000, 4, 0, 4, 4, 211").Count) '7000502-stage-effect-contract'
Assert-Equal 1 ([regex]::Matches($migration0502Source, "16, 4, 0, '450;620;690'").Count) '7000502-index-target-damage-contract'
Assert-Equal 1 ([regex]::Matches($migration0502Source, 'V25_JOB14_SKILL_7000502_20260922').Count) '7000502-migration-marker'
Assert-Equal 2 ([regex]::Matches($rollback0502Source, 'V25_JOB14_SKILL_7000502_20260922').Count) '7000502-rollback-is-marker-scoped'
Assert-Equal 7000405 ([int]$skill0405Contract.skillPid) '7000405-audited-existing-row'
Assert-Equal 3 ([int]$skill0405Contract.basePromotionStage) '7000405-base-promotion-stage'
Assert-Equal 65 ([int]$skill0405Contract.levels[0].playerLevel) '7000405-base-level'
Assert-Equal 140000 ([int]$skill0405Contract.levels[0].experience) '7000405-base-experience'
Assert-Equal 70 ([int]$skill0405Contract.levels[0].mp) '7000405-base-mp'
Assert-Equal 212 ([int]$skill0405Contract.effectId) '7000405-effect-contract'
Assert-Equal 11 ([int]$skill0405Contract.martialIndex) '7000405-index-contract'
Assert-Equal 3 ([int]$skill0405Contract.maxLevel) '7000405-max-level-contract'
Assert-Equal 3 (@($skill0405Contract.levels).Count) '7000405-three-level-records'
Assert-Equal 3 ([int]$skill0405Contract.levels[0].targets) '7000405-level1-three-targets'
Assert-Equal 3 ([int]$skill0405Contract.levels[1].targets) '7000405-level2-three-targets'
Assert-Equal 4 ([int]$skill0405Contract.levels[2].targets) '7000405-level3-four-targets'
Assert-Equal 7000406 ([int]$skill0406Contract.skillPid) '7000406-audited-existing-row'
Assert-Equal 4 ([int]$skill0406Contract.basePromotionStage) '7000406-base-promotion-stage'
Assert-Equal 90 ([int]$skill0406Contract.levels[0].playerLevel) '7000406-base-level'
Assert-Equal 400000 ([int]$skill0406Contract.levels[0].experience) '7000406-base-experience'
Assert-Equal 115 ([int]$skill0406Contract.levels[0].mp) '7000406-base-mp'
Assert-Equal 213 ([int]$skill0406Contract.effectId) '7000406-effect-contract'
Assert-Equal 12 ([int]$skill0406Contract.martialIndex) '7000406-index-contract'
Assert-Equal 3 ([int]$skill0406Contract.maxLevel) '7000406-max-level-contract'
Assert-Equal 3 (@($skill0406Contract.levels).Count) '7000406-three-level-records'
Assert-Equal 3 ([int]$skill0406Contract.levels[0].targets) '7000406-level1-three-targets'
Assert-Equal 3 ([int]$skill0406Contract.levels[1].targets) '7000406-level2-three-targets'
Assert-Equal 4 ([int]$skill0406Contract.levels[2].targets) '7000406-level3-four-targets'
Assert-Equal 7000407 ([int]$skill0407Contract.skillPid) '7000407-audited-existing-row'
Assert-Equal 5 ([int]$skill0407Contract.basePromotionStage) '7000407-base-promotion-stage'
Assert-Equal 100 ([int]$skill0407Contract.levels[0].playerLevel) '7000407-base-level'
Assert-Equal 510000 ([int]$skill0407Contract.levels[0].experience) '7000407-base-experience'
Assert-Equal 140 ([int]$skill0407Contract.levels[0].mp) '7000407-base-mp'
Assert-Equal 213 ([int]$skill0407Contract.effectId) '7000407-effect-contract'
Assert-Equal 13 ([int]$skill0407Contract.martialIndex) '7000407-index-contract'
Assert-Equal 3 ([int]$skill0407Contract.maxLevel) '7000407-max-level-contract'
Assert-Equal 3 (@($skill0407Contract.levels).Count) '7000407-three-level-records'
Assert-Equal 4 ([int]$skill0407Contract.levels[0].targets) '7000407-level1-four-targets'
Assert-Equal 4 ([int]$skill0407Contract.levels[1].targets) '7000407-level2-four-targets'
Assert-Equal 5 ([int]$skill0407Contract.levels[2].targets) '7000407-level3-five-targets'
Assert-Equal 7000501 ([int]$skill0501Contract.skillPid) '7000501-client-ybi-pid'
Assert-Equal 395 ([int]$skill0501Contract.ybiRecord) '7000501-ybi-record'
Assert-Equal 4 ([int]$skill0501Contract.basePromotionStage) '7000501-base-promotion-stage'
Assert-Equal 80 ([int]$skill0501Contract.levels[0].playerLevel) '7000501-base-level'
Assert-Equal 350000 ([int]$skill0501Contract.levels[0].experience) '7000501-base-experience'
Assert-Equal 75 ([int]$skill0501Contract.levels[0].mp) '7000501-base-mp'
Assert-Equal 210 ([int]$skill0501Contract.effectId) '7000501-effect-contract'
Assert-Equal 15 ([int]$skill0501Contract.martialIndex) '7000501-index-contract'
Assert-Equal 3 ([int]$skill0501Contract.maxLevel) '7000501-max-level-contract'
Assert-Equal 3 (@($skill0501Contract.levels).Count) '7000501-three-level-records'
Assert-Equal 1 ([int]$skill0501Contract.levels[0].targets) '7000501-level1-single-target'
Assert-Equal 1 ([int]$skill0501Contract.levels[1].targets) '7000501-level2-single-target'
Assert-Equal 1 ([int]$skill0501Contract.levels[2].targets) '7000501-level3-single-target'
Assert-Equal 7000502 ([int]$skill0502Contract.skillPid) '7000502-client-ybi-pid'
Assert-Equal 395 ([int]$skill0502Contract.ybiRecord) '7000502-ybi-record'
Assert-Equal 4 ([int]$skill0502Contract.basePromotionStage) '7000502-base-promotion-stage'
Assert-Equal 211 ([int]$skill0502Contract.effectId) '7000502-effect-contract'
Assert-Equal 16 ([int]$skill0502Contract.martialIndex) '7000502-index-contract'

Write-Host 'PASS V25 Job14 native martial catalog regression suite'
