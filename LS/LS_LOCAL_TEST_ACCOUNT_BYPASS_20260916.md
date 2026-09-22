# Local test account-status bypass — 2026-09-16

## Evidence

- The supplied native trace contains `0x8001` replies with the GBK message
  `帐号已被停封\r\n距离解封还有30天0小时!`.
- A read-only query of `rxjhaccount.TBL_ACCOUNT` for `001100` returned
  `FLD_ZT=720`, `FLD_LOCK=10`, `FLD_LASTLOGINIP=127.0.0.1`,
  `FLD_REGIP=117.35.199.85`, `FLD_ONLINE=1`.
- `FLD_ZT=720` is the timed status that the existing `Player.得到ID` path
  rejects as a 30-day suspension. The launcher message about missing account,
  password or host/port is a separate local input-validation message.

## Test-only implementation

Files changed:

- `loginServer/World.cs`: reads the opt-in environment variables
  `V25_LOCAL_TEST_BYPASS_ACCOUNT_STATUS` and `V25_LOCAL_TEST_ACCOUNT_ID`, and
  reports the loaded state in the LoginServer UI.
- `loginServer/Player.cs`: after normal credential validation, changes only a
  positive account-status result (or legacy `-3` status) to the success path
  when all of these are true: the switch is enabled, the account ID exactly
  matches the configured test ID, and the client is loopback (`127.0.0.1`,
  `::1`, or `localhost`). It does not bypass password, syntax, IP-ban, or
  external-client checks.

Defaults are disabled in source. No DB row was changed by this patch.

## Running the local test

Start LoginServer from its Debug output with these process-scoped variables:

```powershell
$env:V25_LOCAL_TEST_BYPASS_ACCOUNT_STATUS='1'
$env:V25_LOCAL_TEST_ACCOUNT_ID='001100'
Start-Process 'D:\V24 cu\Truyen_ky\V24_China\LS\bin\Debug\net461\loginServer.exe' `
  -WorkingDirectory 'D:\V24 cu\Truyen_ky\V24_China\LS\bin\Debug\net461'
```

The variables are inherited only by that LoginServer process. Close/restart it
without them to restore normal suspension enforcement. The explicit audit
marker is `LOCAL_TEST_ACCOUNT_STATUS_BYPASS_APPLIED`.

## Verification

- Debug build: succeeded, 0 errors.
- Release build: succeeded, 0 errors.
- `live_ls_probe.py` against `127.0.0.1:1303` with `001100/963963` returned
  `0x8001 mode=10`, server list `0x8017`, endpoint `127.0.0.1:1991`, and
  `LIVE_LS_PROBE=PASS` while the scoped switch was enabled.

This is a local compatibility test only. Before any production/public use,
stop the Debug process and run LoginServer with the switch unset or `0`; do not
use this mechanism to bypass an external server's account controls.
