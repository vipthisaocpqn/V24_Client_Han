param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$policyPath = Join-Path $gsRoot 'RxjhServer\V25Job14AreaSkillPolicy.cs'
$ascensionPolicyPath = Join-Path $gsRoot 'RxjhServer\V25Job14AscensionSkillPolicy.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'
$migration0102Path = Join-Path $gsRoot 'migrations\20260921_v25_job14_skill_7000102.sql'
$migration0104Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000104.sql'
$migration0401Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000401.sql'
$migration0402Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000402.sql'
$migration0404Path = Join-Path $gsRoot 'migrations\20260922_v25_job14_skill_7000404.sql'
$skill0405ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000405_contract.json'
$skill0406ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000406_contract.json'
$skill0407ContractPath = Join-Path $testRoot 'data\v25_job14_skill_7000407_contract.json'
$correctionPath = Join-Path $gsRoot 'migrations\20260922_v25_job14_aoe_7000102_7000104.sql'
$rollbackPath = Join-Path $gsRoot 'migrations\20260922_v25_job14_aoe_7000102_7000104_rollback.sql'

foreach ($requiredPath in $policyPath, $ascensionPolicyPath, $playersPath, $migration0102Path, $migration0104Path, $migration0401Path, $migration0402Path, $migration0404Path, $skill0405ContractPath, $skill0406ContractPath, $skill0407ContractPath, $correctionPath, $rollbackPath) {
    if (-not (Test-Path -LiteralPath $requiredPath)) {
        throw "Missing required file: $requiredPath"
    }
}

$ascensionPolicySource = Get-Content -LiteralPath $ascensionPolicyPath -Raw
$policySource = Get-Content -LiteralPath $policyPath -Raw
$policySource = ($ascensionPolicySource + "`r`n" + $policySource) -replace 'namespace RxjhServer;', ''
$policySource = "namespace RxjhServer {`r`n" + $policySource + "`r`n}"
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

Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000102)) '7000102-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000104)) '7000104-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000401)) '7000401-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000402)) '7000402-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000404)) '7000404-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000405)) '7000405-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000406)) '7000406-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000407)) '7000407-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000502)) '7000502-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000601)) '7000601-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000602)) '7000602-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7004102)) '7004102-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7004202)) '7004202-is-area'
Assert-Equal $true ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7006202)) '7006202-is-area'
Assert-Equal $false ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000101)) '7000101-remains-single-target'
Assert-Equal $false ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000103)) '7000103-remains-single-target'
Assert-Equal $false ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000403)) '7000403-remains-single-target'
Assert-Equal $false ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7000501)) '7000501-remains-single-target'
Assert-Equal $false ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7004101)) '7004101-remains-single-target'
Assert-Equal $false ([RxjhServer.V25Job14AreaSkillPolicy]::IsAreaSkill(7006201)) '7006201-remains-single-target'

foreach ($skillPid in 7000102, 7000104, 7000401, 7000402, 7000404, 7000405, 7000406) {
    Assert-Equal 3 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount($skillPid, 1, 1)) "$skillPid-level1-three-targets"
    Assert-Equal 3 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount($skillPid, 2, 1)) "$skillPid-level2-three-targets"
    Assert-Equal 4 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount($skillPid, 3, 1)) "$skillPid-level3-four-targets"
}
Assert-Equal 4 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000407, 1, 1)) '7000407-level1-four-targets'
Assert-Equal 4 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000407, 2, 1)) '7000407-level2-four-targets'
Assert-Equal 5 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000407, 3, 1)) '7000407-level3-five-targets'
Assert-Equal 4 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000502, 1, 1)) '7000502-level1-four-targets'
Assert-Equal 4 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000502, 2, 1)) '7000502-level2-four-targets'
Assert-Equal 5 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000502, 3, 1)) '7000502-level3-five-targets'
foreach ($skillPid in 7000601, 7000602) {
    foreach ($skillLevel in 1..7) {
        Assert-Equal 5 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount($skillPid, $skillLevel, 1)) "$skillPid-level$skillLevel-five-targets"
    }
}
Assert-Equal 3 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7004102, 1, 1)) '7004102-three-targets'
Assert-Equal 4 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7004202, 1, 1)) '7004202-four-targets'
Assert-Equal 5 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7006202, 1, 1)) '7006202-five-targets'
Assert-Equal 7 ([RxjhServer.V25Job14AreaSkillPolicy]::ResolveTargetCount(7000103, 3, 7)) 'non-area-keeps-database-fallback'

$playersSource = Get-Content -LiteralPath $playersPath -Raw
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25Job14AreaSkillPolicy\.ResolveTargetCount').Count) 'runtime-resolves-level-target-count'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_AOE_SELECT').Count) 'selection-is-audited'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_AOE_WIRE').Count) 'wire-route-is-audited'
Assert-Equal 1 ([regex]::Matches($playersSource, 'legacy002F=skip_for_v25\|route=C0_000A_per_target').Count) 'v25-skips-legacy-002f'
Assert-Equal 1 ([regex]::Matches($playersSource, 'player\.发送攻击人物数据\(player, target\.人物ID').Count) 'each-area-target-uses-verified-single-target-builder'
Assert-Equal 1 ([regex]::Matches($playersSource, 'SendV25Job14CombatEffect\(item2\.人物ID').Count) 'secondary-targets-receive-0561'

$migration0102Source = Get-Content -LiteralPath $migration0102Path -Raw
$migration0104Source = Get-Content -LiteralPath $migration0104Path -Raw
$migration0401Source = Get-Content -LiteralPath $migration0401Path -Raw
$migration0402Source = Get-Content -LiteralPath $migration0402Path -Raw
$migration0404Source = Get-Content -LiteralPath $migration0404Path -Raw
$skill0405Contract = Get-Content -LiteralPath $skill0405ContractPath -Raw | ConvertFrom-Json
$skill0406Contract = Get-Content -LiteralPath $skill0406ContractPath -Raw | ConvertFrom-Json
$skill0407Contract = Get-Content -LiteralPath $skill0407ContractPath -Raw | ConvertFrom-Json
$correctionSource = Get-Content -LiteralPath $correctionPath -Raw
$rollbackSource = Get-Content -LiteralPath $rollbackPath -Raw
Assert-Equal 1 ([regex]::Matches($migration0102Source, "700, 4, 0, 0, 4, 202").Count) '7000102-db-type4'
Assert-Equal 1 ([regex]::Matches($migration0102Source, "2, 3, 0, '90;100;110'").Count) '7000102-db-base-three-targets'
Assert-Equal 1 ([regex]::Matches($migration0104Source, "125000, 4, 0, 3, 4, 204").Count) '7000104-db-type4'
Assert-Equal 1 ([regex]::Matches($migration0104Source, "4, 3, 0, '160;230;370'").Count) '7000104-db-base-three-targets'
Assert-Equal 1 ([regex]::Matches($migration0401Source, "400000, 4, 0, 1, 4, 205").Count) '7000401-db-type4'
Assert-Equal 1 ([regex]::Matches($migration0401Source, "7, 3, 0, '550;600;670'").Count) '7000401-db-base-three-targets'
Assert-Equal 1 ([regex]::Matches($migration0402Source, "460000, 4, 0, 4, 4, 206").Count) '7000402-db-type4'
Assert-Equal 1 ([regex]::Matches($migration0402Source, "8, 3, 0, '620;690;740'").Count) '7000402-db-base-three-targets'
Assert-Equal 1 ([regex]::Matches($migration0404Source, "510000, 4, 0, 5, 4, 208").Count) '7000404-db-type4'
Assert-Equal 1 ([regex]::Matches($migration0404Source, "10, 3, 0, '700;750;800'").Count) '7000404-db-base-three-targets'
Assert-Equal 4 ([int]$skill0405Contract.dbType) '7000405-db-type4'
Assert-Equal 3 ([int]$skill0405Contract.baseTargetCount) '7000405-db-base-three-targets'
Assert-Equal '840;1125;1260' ([string]$skill0405Contract.damageByLevel) '7000405-db-damage-contract'
Assert-Equal 4 ([int]$skill0406Contract.dbType) '7000406-db-type4'
Assert-Equal 3 ([int]$skill0406Contract.baseTargetCount) '7000406-db-base-three-targets'
Assert-Equal '1290;1350;1410' ([string]$skill0406Contract.damageByLevel) '7000406-db-damage-contract'
Assert-Equal 4 ([int]$skill0407Contract.dbType) '7000407-db-type4'
Assert-Equal 4 ([int]$skill0407Contract.baseTargetCount) '7000407-db-base-four-targets'
Assert-Equal '1440;1500;1575' ([string]$skill0407Contract.damageByLevel) '7000407-db-damage-contract'
Assert-Equal 1 ([regex]::Matches($correctionSource, 'SET FLD_TYPE = 4,[\s\S]*?FLD_攻击数量 = 3').Count) 'live-db-correction-is-bounded'
Assert-Equal 1 ([regex]::Matches($rollbackSource, 'skill\.FLD_TYPE = saved\.old_type,[\s\S]*?skill\.FLD_攻击数量 = saved\.old_target_count').Count) 'rollback-restores-audited-values'

Write-Host 'PASS V25 Job14 area-skill regression suite'
