$ErrorActionPreference = 'Stop'

function Assert-True([bool]$Condition, [string]$Name) {
    if (-not $Condition) { throw "FAIL $Name" }
    Write-Host "PASS $Name"
}

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$playersPath = Join-Path $repo 'GS\RxjhServer\Players.cs'
$templatePath = Join-Path $repo 'GS\v25_0212_template.txt'

$source = [IO.File]::ReadAllText($playersPath)
$hex = [IO.File]::ReadAllText($templatePath).Trim()
$bytes = New-Object byte[] ($hex.Length / 2)
for ($i = 0; $i -lt $bytes.Length; $i++) {
    $bytes[$i] = [Convert]::ToByte($hex.Substring($i * 2, 2), 16)
}

Assert-True ($bytes.Length -eq 9628) '0212-template-length'
Assert-True ([BitConverter]::ToUInt16($bytes, 8) -eq 0x0212) '0212-opcode'
Assert-True ($source.Contains('Write8(value2.FLD_PID)')) '0212-source-uses-int64-pid-field'
Assert-True (-not $source.Contains('V25_0212_LEVEL_PATCH')) '0212-no-invalid-level-patch-marker'

$expected = @{
    7000601 = 1306
    7000602 = 1362
}

foreach ($skillPid in $expected.Keys) {
    $offset = $expected[$skillPid]
    Assert-True ([BitConverter]::ToInt64($bytes, $offset) -eq $skillPid) "0212-$skillPid-int64-pid-offset"
    Assert-True ([BitConverter]::ToInt32($bytes, $offset + 4) -eq 0) "0212-$skillPid-pid-high-dword-zero"
    Assert-True ((($offset - 18) % 56) -eq 0) "0212-$skillPid-record-boundary"
}

# V25 0x0212 uses fixed 56-byte records matching the legacy serializer:
# seven Int64 fields per skill record, with the PID occupying the first 8 bytes.
# The +4 dword is therefore the high half of PID and must remain zero here.
$job14Pids = 7000101,7000102,7000103,7000104,7000105,7000401,7000402,7000403,7000404,7000405,7000406,7000407,7000501,7000502,7000601,7000602
foreach ($skillPid in $job14Pids) {
    $pidBytes = [BitConverter]::GetBytes([int]$skillPid)
    $hits = @()
    for ($p = 18; $p -le $bytes.Length - 8; $p += 56) {
        if ($bytes[$p] -eq $pidBytes[0] -and $bytes[$p + 1] -eq $pidBytes[1] -and $bytes[$p + 2] -eq $pidBytes[2] -and $bytes[$p + 3] -eq $pidBytes[3]) {
            $hits += $p
        }
    }
    Assert-True ($hits.Count -eq 1) "0212-$skillPid-unique-aligned-record"
}

Write-Host 'PASS: V25 0x0212 records keep 64-bit PIDs intact; PID+4 is not a skill level.'
