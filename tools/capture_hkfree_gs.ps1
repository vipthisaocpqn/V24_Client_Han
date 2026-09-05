param(
    [string]$RemoteIp = '14.180.187.230',
    [int[]]$Ports = @(29901,29904),
    [string]$Etl = "$PSScriptRoot\hkfree_gs_capture.etl",
    [string]$Pcap = "$PSScriptRoot\hkfree_gs_capture.pcapng",
    [int]$DurationSeconds = 0
)

# Requires Administrator. Capture only the authorized test server's TCP ports.
pktmon filter remove | Out-Null
foreach ($port in $Ports) {
    pktmon filter add -p $port -t TCP | Out-Null
}
Write-Host "Starting pktmon filter IP=$RemoteIp ports=$($Ports -join ',')"
pktmon start --capture --pkt-size 0 --file-name $Etl --file-size 1024
if ($LASTEXITCODE -ne 0) { throw "pktmon start failed: $LASTEXITCODE" }
try {
    if ($DurationSeconds -gt 0) {
        Start-Sleep -Seconds $DurationSeconds
    } else {
        Write-Host "Capture running. Press Ctrl+C to stop, then conversion runs in finally."
        while ($true) { Start-Sleep -Seconds 2 }
    }
} finally {
    pktmon stop | Out-Null
    pktmon etl2pcap $Etl --out $Pcap
    pktmon filter remove | Out-Null
    Write-Host "Capture written to $Pcap"
}
