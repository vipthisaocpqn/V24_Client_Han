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
$presentationMethod = [regex]::Match($source, 'private LoaiVoCong GetV25Job14StatusPresentationSkill\(int statusSlot\)(?<body>[\s\S]*?)\n\t}\n\n\t// Job 14').Groups['body'].Value
Assert-True (-not $presentationMethod.Contains('FLD_INDEX')) 'status presentation must not mutate authoritative gameplay indexes'

Write-Host 'PASS: 0x006B preserves native Job14 gameplay slots and presents 7000601/7000602 only at client rank-label slots 20/21.'
