$ErrorActionPreference = 'Stop'

$repo = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$playersPath = Join-Path $repo 'GS\RxjhServer\Players.cs'
$templatePath = Join-Path $repo 'GS\v25_worldtail_templates.txt'
$players = Get-Content -LiteralPath $playersPath -Raw
$templates = Get-Content -LiteralPath $templatePath

function Assert-True([bool]$condition, [string]$message) {
    if (-not $condition) {
        throw "FAIL: $message"
    }
}

$method = [regex]::Match(
    $players,
    'private void GuiV25WorldTail\(\)(?<body>.*?)private static byte\[\]\[\] _v25WelcomeTemplates;',
    [System.Text.RegularExpressions.RegexOptions]::Singleline)

Assert-True $method.Success 'GuiV25WorldTail must remain present'
$body = $method.Groups['body'].Value

Assert-True ($templates.Count -eq 9) 'the verified world-tail must retain nine template checkpoints'
Assert-True ($body.Contains('TryGetV25C0InnerOpcode(frame, out innerOpcode, out innerBodyLength)')) 'world-tail must classify each C0 template before replay'
Assert-True ($body.Contains('innerOpcode == 0x006B')) 'static 0x006B status checkpoints must be identified'
Assert-True ($body.Contains('V25WORLDTAIL_DYNAMIC_REPLACE|templateInner=0x006B')) 'dynamic replacement needs a runtime evidence marker'
Assert-True ($body.Contains('UpdateSkillsAndStatus();')) 'each static 0x006B checkpoint must be replaced by the local character snapshot'
Assert-True ($body.Contains('continue;')) 'static remote 0x006B frame must not be replayed after the dynamic snapshot'
Assert-True ($body.Contains('base.Client.SendFullPacket_V22(frame);')) 'non-006B world-tail checkpoints must keep their established send path'

$classificationPosition = $body.IndexOf('innerOpcode == 0x006B', [System.StringComparison]::Ordinal)
$staticSendPosition = $body.IndexOf('base.Client.SendFullPacket_V22(frame);', [System.StringComparison]::Ordinal)
Assert-True ($classificationPosition -ge 0 -and $classificationPosition -lt $staticSendPosition) '0x006B replacement must run before the generic static send'

Write-Host 'PASS: V25 world-tail replaces captured remote 0x006B skill state with the local dynamic snapshot.'
