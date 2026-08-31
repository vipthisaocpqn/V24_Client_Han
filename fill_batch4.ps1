$ErrorActionPreference = 'Stop'
$q = [string][char]34
$lb = [string][char]91
$rb = [string][char]93
$files = @('ATPlayerHandler.cs','ATSockClient.cs','BbcServer.cs','BbdServer.cs','Form1.cs','FormIpList.cs','Listener.cs','NetState.cs','SockClient.cs','userlist.cs','WGServer.cs','WGSockClient.cs','World.cs')
$report = @()
foreach ($f in $files) {
  $p = Join-Path 'LS\loginServer' $f
  if (-not (Test-Path $p)) { $report += ('MISSING: ' + $f); continue }
  $bytes = [IO.File]::ReadAllBytes($p)
  $bom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
  $t = [IO.File]::ReadAllText($p)
  $rx = [regex]'catch\s*(\([^)]*\))?\s*\{\s*\}'
  $m0 = $rx.Matches($t)
  if ($m0.Count -eq 0) { $report += ('SKIP: ' + $f); continue }
  $label = $f -replace '\.cs$', ''
  $sb = New-Object System.Text.StringBuilder
  $pos = 0
  $replaced = 0
  foreach ($m in $m0) {
    [void]$sb.Append($t.Substring($pos, $m.Index - $pos))
    $before = $t.Substring(0, $m.Index)
    $sig = ''
    $msig = [regex]::Matches($before, '(?m)^[ \t]*(public|private|protected|internal|static)[^\r\n]*\(')
    if ($msig.Count -gt 0) {
      $ln = $msig[$msig.Count - 1].Value.Trim()
      $ix = $ln.IndexOf('(')
      if ($ix -gt 0) {
        $head = $ln.Substring(0, $ix).Trim()
        $parts = $head -split '[ \t]+'
        $sig = $parts[$parts.Count - 1]
      }
    }
    if ($sig.Length -eq 0) { $sig = $label }
    if ($sig.Length -gt 50) { $sig = $sig.Substring(0, 50) }
    $newBlock = 'catch (Exception exLog) { loginServer.Form1.WriteLine(6, ' + $q + $lb + $label + '.' + $sig + $rb + ' ' + $q + ' + exLog.Message); }'
    [void]$sb.Append($newBlock)
    $pos = $m.Index + $m.Length
    $replaced++
  }
  [void]$sb.Append($t.Substring($pos))
  $newT = $sb.ToString()
  if ($rx.Matches($newT).Count -ne 0) { $report += ('ABORT-remain: ' + $f); continue }
  if ($replaced -ne $m0.Count) { $report += ('ABORT-count: ' + $f); continue }
  $enc = New-Object System.Text.UTF8Encoding($bom)
  [IO.File]::WriteAllText($p, $newT, $enc)
  $report += ('OK: ' + $f + ' replaced=' + $replaced)
}
$report
