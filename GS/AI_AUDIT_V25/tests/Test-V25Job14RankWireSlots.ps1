$ErrorActionPreference = 'Stop'

$repo = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$playersBesPath = Join-Path $repo 'GS\RxjhServer\PlayersBes.cs'
$source = Get-Content -LiteralPath $playersBesPath -Raw

function Assert-True([bool]$condition, [string]$message) {
    if (-not $condition) {
        throw "FAIL: $message"
    }
}

Assert-True (-not $source.Contains('GetAscensionSkillForStatusWire')) 'the disproven 18/19-to-19/20 remap must not remain'
Assert-True (-not $source.Contains('GetV25Job14RankPresentationSkill')) 'the disproven 3/6-to-18/19 presentation adapter must not remain'
Assert-True ($source.Contains('GetV25Job14StatusPresentationSkill')) '0x006B must use the client-proven Job14 rank-label presentation mapping'
Assert-True ($source.Contains('statusSlot == 20') -and $source.Contains('statusSlot == 21')) '7000601/7000602 must map only to the client rank-label positions 20/21'
Assert-True ($source.Contains('nativeSkill.FLD_PID == 7000601') -and $source.Contains('nativeSkill.FLD_PID == 7000602')) 'mapping must stay pinned to the two verified PIDs'
$presentationMethod = [regex]::Match($source, 'private LoaiVoCong GetV25Job14StatusPresentationSkill\(int statusSlot\)(?<body>[\s\S]*?)\n\t}\n\n\t// The class-23 renderer').Groups['body'].Value
Assert-True (-not $presentationMethod.Contains('FLD_INDEX')) 'status presentation must not mutate authoritative gameplay indexes'
Assert-True ($source.Contains('GetV25Job14AuxiliaryStatusSkill')) 'class-23 7000600 renderer must receive its auxiliary PID/rank/max contract'
$auxiliaryMethod = [regex]::Match($source, 'private LoaiVoCong GetV25Job14AuxiliaryStatusSkill\(int martialType, int martialIndex\)(?<body>[\s\S]*?)\n\t}\n\n\t// Job 14').Groups['body'].Value
Assert-True ($auxiliaryMethod.Contains('martialIndex == 18') -and $auxiliaryMethod.Contains('martialIndex == 19')) 'auxiliary renderer entries must be 18/19'
Assert-True ($auxiliaryMethod.Contains('VoCongMoi[3, 3]') -and $auxiliaryMethod.Contains('VoCongMoi[3, 6]')) 'auxiliary entries must read native Job14 skills without changing their slots'
Assert-True ($auxiliaryMethod.Contains('7000601') -and $auxiliaryMethod.Contains('7000602')) 'auxiliary entries must be pinned to the special PID pair'
Assert-True ($source.Contains('v25AuxiliaryStatusSkill.FLD_PID') -and $source.Contains('v25AuxiliaryStatusSkill2.') -and $source.Contains('v25AuxiliaryStatusSkill3.')) 'PID, rank and max arrays must all consume the same auxiliary overlay'

Write-Host 'PASS: 0x006B preserves native Job14 gameplay slots, rank-label presentation, and the class-23 auxiliary PID/rank/max contract.'
