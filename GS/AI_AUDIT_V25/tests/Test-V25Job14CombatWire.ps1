param()

$ErrorActionPreference = 'Stop'
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$gsRoot = Resolve-Path -LiteralPath (Join-Path $testRoot '..\..')
$wirePath = Join-Path $gsRoot 'RxjhServer\V25Job14CombatWire.cs'
$playersPath = Join-Path $gsRoot 'RxjhServer\Players.cs'

if (-not (Test-Path -LiteralPath $wirePath)) {
    throw "Missing production wire builder: $wirePath"
}

$wireSource = Get-Content -LiteralPath $wirePath -Raw
# Windows PowerShell's compiler does not understand file-scoped namespaces.
$wireSource = $wireSource -replace 'namespace RxjhServer;', "namespace RxjhServer {"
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

# First correlated CAP_04 remote pair:
# target=10116, hp-before=120, damage=364, effect=201, skill=7000101,
# outer/session word id=126.
$frame = [RxjhServer.V25Job14CombatWire]::BuildEffectFrame(126, 10116, 120, 364, 201, 7000101)
$actualHex = [BitConverter]::ToString($frame).Replace('-', '')
$remoteHex = 'AA553A007E0000006105300084270000780000006C010000000000000100000001000000C900000025D06A0000000000000000000000000000000000DB7C55AA'
Assert-Equal $remoteHex $actualHex 'remote-0561-byte-exact'
Assert-Equal 64 $frame.Length 'effect-frame-length'
Assert-Equal 58 ([BitConverter]::ToUInt16($frame, 2)) 'declared-frame-length'
Assert-Equal 1377 ([BitConverter]::ToUInt16($frame, 8)) 'outer-opcode-0561'
Assert-Equal 48 ([BitConverter]::ToUInt16($frame, 10)) 'effect-body-length'

# First remote basic-attack frame from the 15-minute combat capture:
# player=340, target=10044, HP-before=100, damage=225, attack-type=126,
# skill=0.  This capture contains 611 basic attacks and no outer 0x000A.
$basicFrame = [RxjhServer.V25Job14CombatWire]::BuildEffectFrame(340, 10044, 100, 225, 126, 0)
$basicActualHex = [BitConverter]::ToString($basicFrame).Replace('-', '')
$basicRemoteHex = 'AA553A0054010000610530003C27000064000000E10000000000000001000000010000007E0000000000000000000000000000000000000000000000DB7C55AA'
Assert-Equal $basicRemoteHex $basicActualHex 'remote-basic-0561-byte-exact'

# Job1 ascension capture (2026-09-24) proved that 146201 was accepted and
# damaged the target, but GS sent legacy outer 0x000A and no 0x0561.  The V25
# effect builder must preserve the exact Job1 PID/effect instead of mapping it
# through Job14.
$job1Frame = [RxjhServer.V25Job14CombatWire]::BuildEffectFrame(300, 10207, 70, 12482, 341, 146201)
Assert-Equal 341 ([BitConverter]::ToInt32($job1Frame, 36)) 'job1-effect-id-preserved'
Assert-Equal 146201 ([BitConverter]::ToInt32($job1Frame, 40)) 'job1-skill-pid-preserved'

$playersSource = Get-Content -LiteralPath $playersPath -Raw
Assert-Equal 1 ([regex]::Matches($playersSource, 'BuildV25C0Frame\(0x000A, legacyBody').Count) 'accepted-attack-uses-c0-inner-000a'
Assert-Equal 7 ([regex]::Matches($playersSource, 'SendV25CombatEffect\(').Count) 'effect-helper-overloads-and-single-plus-area-confirmation-call-sites'
Assert-Equal 1 ([regex]::Matches($playersSource, 'skill=0 trace before applying HP/death').Count) 'basic-confirmation-call-site-documented'
Assert-Equal 2 ([regex]::Matches($playersSource, 'SendAttackResultWire\(Play,').Count) 'both-single-target-build-branches-use-dialect-router'
Assert-Equal 1 ([regex]::Matches($playersSource, 'IsV25CombatSession\(Players play\)[\s\S]{0,180}?play\.Client\.LaV25;').Count) 'combat-dialect-follows-v25-client-version'
Assert-Equal 1 ([regex]::Matches($playersSource, 'UsesV25CombatWire\(Players play, int skillPid\)[\s\S]{0,180}?IsV25CombatSession\(play\) && skillPid >= 0;').Count) 'all-v25-jobs-use-c0-inner-000a'
Assert-Equal 1 ([regex]::Matches($playersSource, 'UsesV25EffectWire\(Players play, int skillPid\)[\s\S]{0,180}?IsV25CombatSession\(play\) && skillPid >= 0;').Count) 'all-v25-jobs-use-0561'
Assert-Equal 0 ([regex]::Matches($playersSource, 'UsesV25CombatWire\(Players play, int skillPid\)[\s\S]{0,180}?Player_Job').Count) 'combat-wire-does-not-remap-or-gate-by-job'
Assert-Equal 0 ([regex]::Matches($playersSource, 'phase=000A_suppress').Count) 'basic-attack-c0-inner-000a-not-suppressed'
Assert-Equal 1 ([regex]::Matches($playersSource, 'UsesV25EffectWire\(this, attack\.').Count) 'basic-and-native-effects-use-confirmation-path'

Write-Host 'PASS V25 all-job combat wire regression suite'
