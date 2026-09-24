param(
    [int]$IntervalSeconds = 2,
    [string]$Output = "$PSScriptRoot\hkfree_monitor.jsonl",
    [int]$DurationSeconds = 0
)

# Read-only monitor: never stops processes, edits files, or sends network traffic.
$start = Get-Date
$names = 'Launcher','YGOnline','YBOnline','Yulgang_LowCPU','Game','Client'

function Get-Snapshot {
    $now = Get-Date
    $procs = @(Get-CimInstance Win32_Process -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -match '^(Launcher|YGOnline|YBOnline|Yulgang_LowCPU|Game|Client)(\.exe)?$' } |
        ForEach-Object {
            $processId = [int]$_.ProcessId
            $connections = @(Get-NetTCPConnection -OwningProcess $processId -ErrorAction SilentlyContinue |
                Select-Object LocalAddress,LocalPort,RemoteAddress,RemotePort,State)
            [ordered]@{
                pid = $pid
                name = $_.Name
                executable_path = $_.ExecutablePath
                command_line = $_.CommandLine
                connections = $connections
            }
        })
    [ordered]@{
        time = $now.ToString('o')
        snapshot = $procs
    }
}

Write-Host "HKFree monitor read-only: $Output"
Write-Host "Start/stop the official launcher and perform the requested test flows."
while ($true) {
    $line = (Get-Snapshot | ConvertTo-Json -Depth 8 -Compress)
    Add-Content -LiteralPath $Output -Value $line -Encoding UTF8
    Write-Host $line
    if ($DurationSeconds -gt 0 -and ((Get-Date) - $start).TotalSeconds -ge $DurationSeconds) { break }
    Start-Sleep -Seconds ([Math]::Max(1, $IntervalSeconds))
}
