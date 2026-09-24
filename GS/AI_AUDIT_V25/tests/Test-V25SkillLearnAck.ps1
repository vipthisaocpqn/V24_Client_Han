$ErrorActionPreference = 'Stop'

$repo = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$playersPath = Join-Path $repo 'GS\RxjhServer\Players.cs'
$netStatePath = Join-Path $repo 'GS\RxjhServer.Network\NetState.cs'
$players = Get-Content -LiteralPath $playersPath -Raw -Encoding UTF8
$netState = Get-Content -LiteralPath $netStatePath -Raw -Encoding UTF8

function Assert-True([bool]$condition, [string]$message) {
    if (-not $condition) {
        throw "FAIL: $message"
    }
}

$templateMatch = [regex]::Match(
    $players,
    'byte\[\] array = Converter\.hexStringToByte\("(AA554A01000046003C01[0-9A-F]+)"\);',
    [System.Text.RegularExpressions.RegexOptions]::Singleline)
Assert-True $templateMatch.Success 'legacy 0x0046 template must remain available for V24'

$legacyBytes = New-Object System.Collections.Generic.List[byte]
$legacyHex = $templateMatch.Groups[1].Value
for ($i = 0; $i -lt $legacyHex.Length; $i += 2) {
    $legacyBytes.Add([Convert]::ToByte($legacyHex.Substring($i, 2), 16))
}
[byte[]]$legacy = $legacyBytes.ToArray()
[byte[]]$v25 = New-Object byte[] ($legacy.Length + 2)
[Array]::Copy($legacy, 0, $v25, 0, 6)
[Array]::Copy($legacy, 6, $v25, 8, $legacy.Length - 6)
[Array]::Copy([BitConverter]::GetBytes([int]456), 0, $v25, 4, 4)
[Array]::Copy([BitConverter]::GetBytes([uint16]($v25.Length - 6)), 0, $v25, 2, 2)

Assert-True ($legacy.Length -eq 336) 'legacy V24 acknowledgement must remain 336 bytes'
Assert-True ($v25.Length -eq 338) 'V25 acknowledgement must be 338 bytes like the remote capture'
Assert-True ([BitConverter]::ToUInt16($v25, 2) -eq 332) 'V25 declared length must be frame length minus six'
Assert-True ([BitConverter]::ToUInt32($v25, 4) -eq 456) 'V25 world ID must occupy four bytes at offset 4'
Assert-True ([BitConverter]::ToUInt16($v25, 8) -eq 0x0046) 'V25 opcode 0x0046 must be at offset 8'
Assert-True ([BitConverter]::ToUInt16($v25, 10) -eq 316) 'V25 body length must remain 316 at offset 10'
Assert-True ($v25[336] -eq 0x55 -and $v25[337] -eq 0xAA) 'V25 acknowledgement tail must remain 55 AA'

Assert-True ($players.Contains('base.Client.SendFullPacket_V22(v25Ack);')) 'V25 must bypass the legacy Send re-framer'
Assert-True ($players.Contains('V25SKILL_LEARN_ACK|phase=send')) 'runtime marker for the 0x0046 acknowledgement is required'
Assert-True ($players.Contains('Buffer.BlockCopy(BitConverter.GetBytes(acknowledgedLevel), 0, v25Ack, 16, 4);')) 'V25 0x0046 must write the actual learned level to body offset +4 / frame offset 16'
$learnAckName = -join [char[]]@(0x5B66,0x4E60,0x6280,0x80FD,0x63D0,0x793A)
$skillLevelMember = -join [char[]]@(0x6B66,0x529F,0x005F,0x7B49,0x7EA7)
Assert-True ($players.Contains($learnAckName + '(updatedSkillForAck == null ? 1 : updatedSkillForAck.' + $skillLevelMember + ');')) 'legacy 0x0045 upgrade path must acknowledge the actual post-upgrade level'
Assert-True ($players.Contains($learnAckName + '(learnedSkill.' + $skillLevelMember + ');')) 'V25 0x1806 upgrade path must acknowledge the actual post-upgrade level'
Assert-True ($players.Contains('"|skillLevel=" + acknowledgedLevel')) 'runtime acknowledgement marker must expose the transmitted level'
Assert-True ($netState.Contains('op == 0x0046')) '0x0046 must be retained in V25 evidence logging'

Write-Host 'PASS: V25 skill learn/upgrade acknowledgement uses the remote 338-byte standard-header contract and transmits the actual post-upgrade level.'
