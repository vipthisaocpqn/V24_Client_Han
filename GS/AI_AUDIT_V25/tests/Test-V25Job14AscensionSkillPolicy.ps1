param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$policyPath = Join-Path $gsRoot 'RxjhServer\V25Job14AscensionSkillPolicy.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'
$playersBesPath = Join-Path $gsRoot 'RxjhServer\PlayersBes.cs'
$martialPath = Join-Path $gsRoot 'RxjhServer\LoaiVoCong.cs'
$missionPath = Join-Path $gsRoot 'RxjhServer\MissionClass.cs'

foreach ($requiredPath in $policyPath, $playersPath, $playersBesPath, $martialPath, $missionPath) {
    if (-not (Test-Path -LiteralPath $requiredPath)) {
        throw "Missing required file: $requiredPath"
    }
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

Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAscensionSkill(7000601)) '7000601-native-ascension'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAscensionSkill(7000602)) '7000602-native-ascension'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAscensionSkill(7004101)) '7004101-native-ascension'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAscensionSkill(7006202)) '7006202-native-ascension'
Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAscensionSkill(7000502)) 'ordinary-skill-not-ascension'
Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAreaSkill(7004101)) '7004101-single-target'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsAreaSkill(7004102)) '7004102-area-target'
Assert-Equal 3 ([RxjhServer.V25Job14AscensionSkillPolicy]::ResolveTargetCount(7004102, 1)) '7004102-three-targets'
Assert-Equal 4 ([RxjhServer.V25Job14AscensionSkillPolicy]::ResolveTargetCount(7004202, 1)) '7004202-four-targets'
Assert-Equal 1 ([RxjhServer.V25Job14AscensionSkillPolicy]::ResolveTargetCount(7006201, 5)) '7006201-single-target'

$promotionGroups = @{
    6 = @(7004101, 7004102)
    7 = @(7004201, 7004202)
    8 = @(7004301, 7004302)
    9 = @(7004401, 7004402)
    10 = @(7004501, 7004502)
    11 = @(7006101, 7006102)
    12 = @(7006201, 7006202)
}
foreach ($targetJobLevel in 6..12) {
    [int[]]$promotionPids = $null
    Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetPromotionSkillGroup($targetJobLevel, [ref]$promotionPids)) "promotion-stage-$targetJobLevel-found"
    Assert-Equal ($promotionGroups[$targetJobLevel] -join ',') ($promotionPids -join ',') "promotion-stage-$targetJobLevel-exact-pids"
}
[int[]]$excludedPromotionPids = $null
Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetPromotionSkillGroup(5, [ref]$excludedPromotionPids)) 'promotion-stage5-excludes-7000601-7000602'
Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetPromotionSkillGroup(13, [ref]$excludedPromotionPids)) 'promotion-stage13-unmapped'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsLegacyJob4PromotionSlotConflict(430101)) 'legacy-430xxx-conflict'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::IsLegacyJob4PromotionSlotConflict(436999)) 'legacy-436xxx-conflict'
Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::IsLegacyJob4PromotionSlotConflict(7004101)) 'native-pid-not-legacy-conflict'

$groupMp = 0
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetMpCost(7004101, 10, [ref]$groupMp)) '7004101-level10-mp-found'
Assert-Equal 410 $groupMp '7004101-level10-mp-exact'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetMpCost(7006202, 10, [ref]$groupMp)) '7006202-level10-mp-found'
Assert-Equal 985 $groupMp '7006202-level10-mp-exact'

$jobLevels = @(6, 7, 8, 9, 10, 11, 12)
$playerLevels = @(115, 125, 135, 145, 155, 165, 175)
$experience = @(200000, 400000, 600000, 800000, 1000000, 1200000, 1400000)
$mpCosts = @(300, 330, 360, 390, 420, 450, 480)

foreach ($skillPid in 7000601, 7000602) {
    foreach ($learnedLevel in 1..7) {
        $mp = 0
        Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetMpCost($skillPid, $learnedLevel, [ref]$mp)) "$skillPid-level$learnedLevel-mp-found"
        Assert-Equal $mpCosts[$learnedLevel - 1] $mp "$skillPid-level$learnedLevel-mp-exact"
    }
    foreach ($currentLevel in 0..6) {
        $jobLevel = 0
        $playerLevel = 0
        $requiredExp = 0
        Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetUpgradeRequirements($skillPid, $currentLevel, [ref]$jobLevel, [ref]$playerLevel, [ref]$requiredExp)) "$skillPid-upgrade-from-$currentLevel-found"
        Assert-Equal $jobLevels[$currentLevel] $jobLevel "$skillPid-upgrade-from-$currentLevel-job-level"
        Assert-Equal $playerLevels[$currentLevel] $playerLevel "$skillPid-upgrade-from-$currentLevel-player-level"
        Assert-Equal $experience[$currentLevel] $requiredExp "$skillPid-upgrade-from-$currentLevel-exp"
    }
    $maxJobLevel = 0
    $maxPlayerLevel = 0
    $maxExp = 0
    Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetUpgradeRequirements($skillPid, 7, [ref]$maxJobLevel, [ref]$maxPlayerLevel, [ref]$maxExp)) "$skillPid-level7-no-upgrade"
    Assert-Equal 5 ([RxjhServer.V25Job14AscensionSkillPolicy]::ResolveTargetCount($skillPid, 1)) "$skillPid-five-targets"
}

# Native Job14 book children must also have a deterministic 0->1 gate.  This
# guards the regression that previously returned false for every 7004/7006
# child, so a valid client 0x0045 was silently handled by the legacy formula.
$rankJob = 0
$rankPlayer = 0
$rankExp = 0
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetUpgradeRequirements(7004101, 0, [ref]$rankJob, [ref]$rankPlayer, [ref]$rankExp)) '7004101-rank0-upgrade-found'
Assert-Equal 6 $rankJob '7004101-rank0-job-level'
Assert-Equal 110 $rankPlayer '7004101-rank0-player-level'
Assert-Equal 800000 $rankExp '7004101-rank0-exp'
Assert-Equal $true ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetUpgradeRequirements(7004102, 1, [ref]$rankJob, [ref]$rankPlayer, [ref]$rankExp)) '7004102-rank1-upgrade-found'
Assert-Equal 110 $rankPlayer '7004102-rank1-player-level'
Assert-Equal 1300000 $rankExp '7004102-rank1-exp'
Assert-Equal $false ([RxjhServer.V25Job14AscensionSkillPolicy]::TryGetUpgradeRequirements(7004101, 10, [ref]$rankJob, [ref]$rankPlayer, [ref]$rankExp)) '7004101-level10-no-upgrade'

$playersSource = Get-Content -LiteralPath $playersPath -Raw
$playersBesSource = Get-Content -LiteralPath $playersBesPath -Raw
$martialSource = Get-Content -LiteralPath $martialPath -Raw
$missionSource = Get-Content -LiteralPath $missionPath -Raw
Assert-Equal 1 ([regex]::Matches($playersSource, 'reason=requires_book_unlock_level0').Count) '0045-requires-book-unlock'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25Job14AscensionSkillPolicy\.TryGetUpgradeRequirements\(num2, 0,').Count) '0045-rank0-to-rank1-uses-client-policy'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_ASCENSION_RANK_TRANSITION').Count) '0045-rank-transition-audited'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_MARTIAL_BOOK_PERSIST').Count) 'book-learn-persists-after-item-consume'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_SKILL_PERSIST.*\|column=" \+ \(value\.FLD_.*"FLD_KONGFU"\)').Count) '0045-persists-correct-column-marker'
Assert-Equal 0 ([regex]::Matches($playersBesSource, 'V25JOB14_ASCENSION_LEVEL0_SKIP').Count) 'level0-is-not-skipped'
Assert-Equal 2 ([regex]::Matches($playersBesSource, 'V25JOB14_ASCENSION_LEVEL0_STATE\|phase=').Count) 'level0-load-and-save-preserved'
Assert-Equal 1 ([regex]::Matches($martialSource, 'bool v25Job14AscensionUnlock').Count) 'book-unlocks-ascension-at-level0'
Assert-Equal 1 ([regex]::Matches($playersSource, 'private bool HasUsableV25Job14MartialSkill').Count) 'level0-combat-gate-helper-present'
Assert-Equal 1 ([regex]::Matches($playersSource, 'private bool HasUsableV25Job14MartialSkill[\s\S]{0,1200}> 0\);').Count) 'ascension-level0-not-usable'
Assert-Equal 3 ([regex]::Matches($playersSource, 'TryGetV25Job14MartialMpCost\(').Count) 'mp-policy-definition-plus-two-combat-paths'
Assert-Equal 7 ([regex]::Matches($missionSource, 'if \(num != -1 \|\| Play\.UsesV25Job14AscensionPromotionFlow\((?:6|7|8|9|10|11|12)\)\)').Count) 'promotion-flow-bypasses-empty-bag-for-seven-v25-job14-stages'
Assert-Equal 7 ([regex]::Matches($missionSource, 'if \(!Play\.TryUnlockV25Job14AscensionPromotionSkills\((?:6|7|8|9|10|11|12)\)\)').Count) 'promotion-flow-unlocks-seven-exact-groups'
Assert-Equal 1 ([regex]::Matches($playersSource, 'public bool UsesV25Job14AscensionPromotionFlow[\s\S]{0,300}base\.Client != null && base\.Client\.LaV25 && base\.Player_Job == 14').Count) 'promotion-flow-scoped-to-v25-job14'
Assert-Equal 1 ([regex]::Matches($playersSource, 'public bool TryUnlockV25Job14AscensionPromotionSkills[\s\S]{0,8000}LoaiVoCong learnedSkill = new LoaiVoCong\(skill\.FLD_PID\);[\s\S]{0,100}learnedSkill\.[^\r\n]+ = 0;').Count) 'promotion-unlock-installs-level0-exact-pid'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_ASCENSION_PROMOTION_BACKUP').Count) 'promotion-conflict-backup-marker'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_ASCENSION_PROMOTION_PERSIST').Count) 'promotion-immediate-persist-marker'

Write-Host 'PASS V25 Job14 ascension skill policy regression suite'
