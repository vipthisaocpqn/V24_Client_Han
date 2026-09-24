param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$wirePath = Join-Path $gsRoot 'RxjhServer\V25Job14AscensionUpgradeWire.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'

foreach ($requiredPath in $wirePath, $playersPath) {
    if (-not (Test-Path -LiteralPath $requiredPath)) {
        throw "Missing required file: $requiredPath"
    }
}

$wireSource = Get-Content -LiteralPath $wirePath -Raw -Encoding UTF8
$wireSource = $wireSource -replace 'namespace RxjhServer;', 'namespace RxjhServer {'
$wireSource += "`r`n}"
Add-Type -TypeDefinition $wireSource -Language CSharp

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

# Exact wire frame observed from the V25 client when pressing plus on
# 7004101: outer declared=180, opcode=0x1806, body=172, PID at offset +12.
$wirePacket = New-Object byte[] 186
$header = [byte[]](0xAA,0x55,0xB4,0x00,0x2C,0x01,0x00,0x00,0x06,0x18,0xAC,0x00,0xC5,0xDF,0x6A,0x00)
[Array]::Copy($header, 0, $wirePacket, 0, $header.Length)
$wirePacket[184] = 0x55
$wirePacket[185] = 0xAA

# Players.ManagePacket removes the two reserved bytes at wire offsets 6..7,
# then rewrites the outer declared length to normalizedBuffer.Length - 6.
# The handler therefore receives 184 bytes with opcode +6 and PID +10.
$packet = New-Object byte[] 184
[Array]::Copy($wirePacket, 0, $packet, 0, 6)
[Array]::Copy($wirePacket, 8, $packet, 6, 178)
[Array]::Copy([BitConverter]::GetBytes([uint16]178), 0, $packet, 2, 2)
$skillPid = 0
$dispatcherLength = $packet.Length
Assert-Equal $true ([RxjhServer.V25Job14AscensionUpgradeWire]::TryReadSkillPid($packet, $dispatcherLength, [ref]$skillPid)) '1806-dispatcher-frame-parsed'
Assert-Equal 7004101 $skillPid '1806-pid-read-from-normalized-offset10'
Assert-Equal $false ([RxjhServer.V25Job14AscensionUpgradeWire]::TryReadSkillPid($wirePacket, $wirePacket.Length, [ref]$skillPid)) 'raw-wire-frame-rejected-at-handler-boundary'

$packet7006202 = [byte[]]$packet.Clone()
[Array]::Copy([BitConverter]::GetBytes(7006202), 0, $packet7006202, 10, 4)
Assert-Equal $true ([RxjhServer.V25Job14AscensionUpgradeWire]::TryReadSkillPid($packet7006202, $dispatcherLength, [ref]$skillPid)) '1806-last-stage-frame-parsed'
Assert-Equal 7006202 $skillPid '1806-last-stage-exact-pid'

$wrongOpcode = [byte[]]$packet.Clone()
$wrongOpcode[6] = 0x45
$wrongOpcode[7] = 0x00
Assert-Equal $false ([RxjhServer.V25Job14AscensionUpgradeWire]::TryReadSkillPid($wrongOpcode, $dispatcherLength, [ref]$skillPid)) 'non-1806-rejected'

$wrongBodyLength = [byte[]]$packet.Clone()
$wrongBodyLength[8] = 0x04
$wrongBodyLength[9] = 0x00
Assert-Equal $false ([RxjhServer.V25Job14AscensionUpgradeWire]::TryReadSkillPid($wrongBodyLength, $dispatcherLength, [ref]$skillPid)) 'mismatched-body-length-rejected'

$playersSource = Get-Content -LiteralPath $playersPath -Raw -Encoding UTF8
Assert-Equal 1 ([regex]::Matches($playersSource, 'case 6150:[\s\S]{0,100}\(data, length\);').Count) 'dispatcher-keeps-1806-handler'
Assert-Equal 1 ([regex]::Matches($playersSource, 'private bool TryHandleV25Job14AscensionUpgrade').Count) 'v25-job14-isolated-handler'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25Job14AscensionUpgradeWire\.TryReadSkillPid\(data, length, out skillPid\)').Count) 'handler-uses-normalized-offset10-parser'
Assert-Equal 1 ([regex]::Matches($playersSource, 'private bool TryHandleV25Job14AscensionUpgrade[\s\S]{0,5000}int skillJob = base\.Player_Job;').Count) 'handler-uses-exact-job14-catalog'
Assert-Equal 0 ([regex]::Matches($playersSource, 'ResolveV25SkillJob').Count) 'players-has-no-job14-to-job4-skill-map'
$handlerStart = $playersSource.IndexOf('private bool TryHandleV25Job14AscensionUpgrade', [StringComparison]::Ordinal)
$handlerEnd = $playersSource.IndexOf('public void', $handlerStart, [StringComparison]::Ordinal)
$handlerSource = $playersSource.Substring($handlerStart, $handlerEnd - $handlerStart)
$learnAckCall = (-join [char[]]@(0x5B66,0x4E60,0x6280,0x80FD,0x63D0,0x793A)) + '(learnedSkill.' +
    (-join [char[]]@(0x6B66,0x529F,0x005F,0x7B49,0x7EA7)) + ');'
$experienceUpdateIndex = $handlerSource.IndexOf('UpdateExperienceAndTraining();', [StringComparison]::Ordinal)
$skillStatusIndex = $handlerSource.IndexOf('UpdateSkillsAndStatus();', [StringComparison]::Ordinal)
$learnAckIndex = $handlerSource.IndexOf($learnAckCall, [StringComparison]::Ordinal)
Assert-Equal $true ($experienceUpdateIndex -ge 0 -and $skillStatusIndex -gt $experienceUpdateIndex -and $learnAckIndex -gt $skillStatusIndex) 'upgrade-sends-status-then-learn-ack'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_ASCENSION_UPGRADE_APPLY').Count) 'upgrade-apply-marker'
Assert-Equal 1 ([regex]::Matches($playersSource, 'V25JOB14_ASCENSION_UPGRADE_PERSIST').Count) 'upgrade-persist-marker'

Write-Host 'PASS V25 Job14 ascension 0x1806 upgrade-wire regression suite'
