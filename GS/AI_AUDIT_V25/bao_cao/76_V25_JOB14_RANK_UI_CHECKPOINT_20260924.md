# Checkpoint V25 Job14 — rank UI and combat wire

Date: 2026-09-24

## Scope committed by this checkpoint

- Retain the authoritative Job14 catalog entries: `7000601` is type-3/index-3
  and `7000602` is type-3/index-6.  Their player blob values, exact PIDs,
  upgrade processing (`0x0045`), persistence and combat dispatch are unchanged.
- Restore the baseline V25 client assets.  `YGOnline.exe` is SHA256
  `036EEBC5B54A66B2297A56F486454BA81F64CA030BF8F7036B9F8B42A7BBAEFB` and
  `YBi.cfg` is SHA256
  `0C237C352332841299FE4BC48BB564FE2F0705912CAC2B981D81CA90B192E34C`.
  The prior executable and YBi experiments remain disabled/rejected.
- Present only those two PIDs differently in the V25 Job14 `0x006B` status
  packet.  The client widget's class-12 mapper binds the first special group
  rank labels at status positions `20` and `21`; it does not bind rank labels
  at `18`/`19`.  `GetV25Job14StatusPresentationSkill` moves the outgoing
  status entries from native slots `3`/`6` to `20`/`21`, guarded by exact PIDs
  and empty destination slots.  It does not write or derive any catalog index.
- Generalize the proven V25 combat dialect from Job14-only to every V25
  client: accepted attacks use outer `0x00C0` / inner `0x000A` and the delayed
  outer `0x0561` effect frame.  V24 recipients retain their legacy packets.
  The Job14-only area target-count policy remains explicitly scoped to Job14.

## Evidence

- Fresh runtime trace for `bachphongdan` before the presentation fix recorded
  `nativeSlot3=7000601:7` and `nativeSlot6=7000602:7` during dynamic `0x006B`
  construction.  The client sent valid `0x0045` requests for both PIDs; no
  apply/ack followed because rank 7 is the real maximum.
- `mugong.cfg` contains rank records 1 through 7 for both PIDs.  A tooltip
  reading `0/1` is therefore not a server rank cap or a one-rank skill.
- Static inspection of `InterMugong::C1AE60`, `C1BDE0`, and `C1BB90` proves
  the special rank-label inputs: 20 -> label 12 and 21 -> label 13.  Inputs
  18 and 19 do not bind these labels.  This is the reason the prior `18/19`
  status and executable/YBi experiments were rejected.

## Verification completed

- `GS/AI_AUDIT_V25/tests/Test-V25Job14RankWireSlots.ps1`: PASS.
- VS2022 MSBuild Debug / Any CPU: completed with no source/build errors
  (legacy warnings remain).
- Deployed GUI GS binary SHA256:
  `04E62AEDF4C8E4264C6162B329BA52DBE60420707F8A19AA321B07D66FA79AAC`.
  Runtime process was restarted and listens on 1991, 9001 and 9911.

## Correction 2026-09-24 (post-push audit) — stale suite updated

A full re-run of all twelve `GS/AI_AUDIT_V25/tests/Test-V25*.ps1` suites after
`d8298079` found **one stale suite**, not a product defect:

- `Test-V25Job14NativeMartialCatalog.ps1` asserted that the fourteen-PID list
  (`7000101..7000502`) appeared **three** times in `Players.cs`
  (`native-catalog-and-both-wire-gates-contain-fourteen-client-skills`,
  `expected=3 actual=1`).
- Commit `d8298079` deliberately changed both wire gates to the version-based
  dialect proven by report 75: `UsesV25CombatWire`/`UsesV25EffectWire` are now
  `IsV25CombatSession(play) && skillPid >= 0`, so they no longer enumerate the
  Job14 PIDs. `Test-V25Job14CombatWire.ps1` was updated in the same commit;
  this suite was missed.
- Fix: the assertion now keeps the real invariant — the native catalog gate
  (`IsV25Job14NativeMartialSkill`) still owns all fourteen client skills, each
  wire gate still resolves through `IsV25CombatSession(play) && skillPid >= 0`,
  and neither wire gate may be re-gated by `Player_Job`.
- Result: `Test-V25Job14NativeMartialCatalog.ps1` PASS, and all twelve suites
  re-run green (see counts in the project memory checkpoint). No GS source,
  DB, protocol, client or YBi byte changed by this correction.

1. Relog the Job14 test character after this deployment.
2. Confirm the two special icons show their existing rank (currently 7), not
   `0` or `0/1`.
3. Preserve the accompanying launcher trace/screenshot.  If the UI remains
   wrong, revert this commit or use `git revert`, then compare a rank-0 and a
   rank-nonzero status capture against the client widget buffer; do not change
   DB indexes, YBi records or the executable without that proof.
