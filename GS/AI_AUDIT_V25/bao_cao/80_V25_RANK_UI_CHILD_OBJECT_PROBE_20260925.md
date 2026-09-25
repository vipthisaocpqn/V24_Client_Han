# V25 Job14 rank UI — correction to the RAM-widget probe

Date: 2026-09-25
Status: **STRONG_EVIDENCE; no GS/DB/client patch applied**

## Why the prior `+0x53C` probe was insufficient

The earlier runtime probe read a pointer at:

```text
panel [0x3CEBBD4] + group*4 + 0x53C
```

Static disassembly confirms this is a **group container**, not the child UI
object which receives the rank.

| Client instruction | Confirmed action |
| --- | --- |
| `C1B0A3..C1B0AC` | Load the group container from `panel + group*4 + 0x53C`. |
| `C1B1E6..C1B21A` | Search its registered PID list at `container + 0x150`, stride `0x1A0`. |
| `C1B23A..C1B26C` | Allocate a `0x570` child and call `E121C0` with the exact packet PID. |
| `C1B3AB..C1B3B9` | Pass the returned child and status-table level to `E18900`. |
| `C1B3D6..C1B3D9` | Check `child + 0x544`, not the group container, to enable the `+` state. |

`E121C0` initializes the child with vtable `0x11B5710`.  Its catalog lookup
then writes the exact PID to `child + 0x54` (`E1241A..E12461`).  The child is
therefore identifiable in RAM without changing or injecting into the client.

The separate `0x705FD5` path observed in the executable reads an object array
at `base + index*4 + 0x338` and writes `+0x544/+0x548`; it has not been proven
to be the `InterMugong::C1AE60` ascension-rank child path.  It must not replace
the `C1AE60` chain merely because the field offsets match.

## Corrected read-only probe

`tools/v25_client_buffer_dump.py --scan-children` now:

1. retains the group-container dump only to prove registered PIDs;
2. labels `container+0x544/+0x548` as non-rank diagnostic data;
3. scans committed private readable memory for actual E121C0 children using
   both invariants: `vtable=0x11B5710` and `child+0x54=7000601/7000602`;
4. reports the actual child `+0x544` level and `+0x548` max level.

This mode uses only `OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION)`,
`VirtualQueryEx`, and `ReadProcessMemory`.

## Current test outcome

- Python syntax compilation: PASS.
- Current client process rejects the non-elevated probe with Windows error 5
  (`Access Denied`), so no child-object value has been read in this run.
- No source, GS runtime behavior, database row, client executable, or client
  data file changed during this checkpoint.

## Next verified test

Run the corrected tool from an Administrator terminal at the same elevation as
`YGOnline.exe`, with the character in world and the ascension tab open:

```powershell
cd 'D:\V24 cu\Truyen_ky\V24_China'
python tools\v25_client_buffer_dump.py --scan-children
```

Interpret only the reported **E121C0 rank-child** values.  A child for each
PID with level `7` proves rank reached the object and shifts investigation to
text rendering.  A child with level `0` while table1 has level `7` proves a
binding/registration failure.  Do not change status slots until this result is
captured.

## Runtime result supplied after this checkpoint

The elevated probe for YGOnline PID 38416 produced the following confirmed
pair of facts in the same process snapshot:

```text
table1 idx20 = 7000601, level 7
table1 idx21 = 7000602, level 7

child 0x54207538 pid=7000601 level=0 maxLevel=1
child 0x54208C58 pid=7000602 level=0 maxLevel=1
```

The first child address is also the pointer currently held at
`panel + 18*4 + 0x53C`.  Therefore the earlier categorical statement that
every `+0x53C` result was only a non-rank group container was too strong; at
least in this runtime it resolves to a real E121C0 child (vtable and PID both
match).  That correction does not change the central result:

- the status packet and parser are **CONFIRMED** correct;
- the actual client child has not received/retained the packet rank;
- its `maxLevel=1` is the E121C0 constructor default, whereas known normal
  rank children must be compared next to establish the update path;
- the next hypothesis is a client catalog/bind-path mismatch, not another GS
  slot remap.

## Runtime update 13:43 — comparison across working families

The same elevated `--scan-children` run then compared the exceptional pair
with three working Job14 families:

| PID | packet table1 level | child level | child max level |
| --- | ---: | ---: | ---: |
| 7004101 / 7004102 | 1 / 1 | 1 / 1 | 10 / 10 |
| 7000601 / 7000602 | 7 / 7 | 0 / 0 | 1 / 1 |
| 7006101 / 7006102 | 1 / 1 | 1 / 1 | 10 / 10 |
| 7006201 / 7006202 | 1 / 9 | 1 / 9 | 10 / 10 |

This rejects the slot/group hypothesis: later slots for `700610x` and
`700620x` bind their ranks normally. Only family `7000600` retains its
constructor defaults after the table is populated. The next evidence target
is the catalog branch used by `E121C0` for that family. No GS, DB, packet,
YBi, or executable change is justified by this result.

## Static call-path correction

`E18900` itself is not a candidate for a partial write: its first two stores
unconditionally copy the two call arguments to `child+0x544` and
`child+0x548`. Both table-1 paths in `C1AE60` call it with:

```text
rank     = table1[slot].level
maxLevel = 10
```

Therefore the observed `700060x = 0/1` means one of only two things: the
displayed child did not enter the `C1AE60 -> E18900` path, or it was replaced
after that call by a fresh `E121C0` child. It is no longer sound to describe
this simply as a generic catalog value failure.

The probe now also prints three copied child fields without writing process
memory: required Job level (`+0xB8`), config effect (`+0x394`) and UI gate
(`+0x2FE`). They test the exact `C1B29C..C1B2C0` condition and distinguish a
skipped E189 call from a later replacement. The next elevated run is still
read-only.

## Runtime update 14:16 — static eligibility confirmed

The new fields are identical in the material respects for exceptional and
working children:

| PID family | required Job | effect | UI gate | displayed level/max |
| --- | ---: | ---: | ---: | ---: |
| 7000601 / 7000602 | 6 / 6 | 213 / 308 | 1 / 1 | 0 / 1, 0 / 1 |
| 7004101 / 7004102 | 6 / 6 | 315 / 316 | 1 / 1 | 1 / 10, 1 / 10 |

This rejects a wrong Job gate, missing catalog entry, wrong PID, or disabled
UI-control explanation. `uiGate=1` alone is not proof that rank was written:
the constructor may set it independently.

Static audit now identified the actual normal rank writer at `0x705FD5`:
it writes `child+0x544=table1.level` and `child+0x548=10`, but only after
finding that child through `parent + index*4 + 0x338`. The next probe locates
references to every real child and reports whether the exceptional pair is
attached to this updater array or only to a panel group-anchor. This is a
read-only structural check; it does not authorize a client or server patch.

## Static update 14:xx — family 7000600 has a separate rank contract

The earlier description that every relevant render path reads table1 is
incomplete.  The same client character-status handler copies all of these
arrays from one received character body:

| Source body offset | Client destination | Entries | Consumer |
| --- | --- | ---: | --- |
| `+0x58` | `0x24339F0` | 76 x `uint32` | special family PID/availability |
| `+0x188` | `0x2433B20` | 76 x `uint16` | special rank |
| `+0x220` | `0x2433BB8` | 76 x `uint16` | special maximum rank |
| `+0x320` | `0x24371E8` | 36 x `(PID,uint32 rank)` | ordinary skill status |

This is direct disassembly evidence from `YGOnline.exe`:

```text
0x00A69519..26  copy 76 dwords -> 0x24339F0
0x00A69630..40  copy 38 dwords -> 0x2433B20 (76 words)
0x00A69645..55  copy 38 dwords -> 0x2433BB8 (76 words)
0x00A696A5..B8  copy 72 dwords -> 0x24371E8
```

For catalog parent PID `7000600`, the class-23 builder takes its dedicated
branch at `0x7059FF`.  It fixes its base to index `18` at `0x705A14` and,
for each child, reads the PID table plus the two word arrays above.  Crucially,
the stores to the real widget are conditional:

```text
0x705BB1  if AUX_MAX[index] <= 1, skip widget rank update
0x705BE5  child+0x544 = AUX_RANK[index]
0x705C12  child+0x548 = AUX_MAX[index]
```

This explains the otherwise contradictory observations without changing any
server data: `table1` can correctly contain `7000601:7` and `7000602:7`, yet
their widgets remain at the constructor defaults `0/1` if the auxiliary
maximum entries are `1` (or their rank words are `0`).  It is **strong
evidence**, not a confirmed packet defect, until the live auxiliary values
are read.

`tools/v25_client_buffer_dump.py` now exposes the three arrays read-only and
prints indices `16..23`, including the special expected indices `18/19`.
The required next evidence is one elevated run while the character and
ascension panel are open.  No GS, DB, YBi, or EXE modification has been made
from this finding.

## Runtime confirmation and scoped repair

The elevated live capture supplied at 14:36 confirms the prediction exactly:

```text
table1[20] = 7000601, level 7
table1[21] = 7000602, level 7

aux[18] = pid 0, rankWord 0, maxWord 0
aux[19] = pid 0, rankWord 0, maxWord 0

widget 7000601 = level 0, max 1
widget 7000602 = level 0, max 1
```

This is **CONFIRMED** root cause.  The server only wrote the two skills in its
type-3 status table.  The client uses that table to construct the special
widgets, but uses the separate auxiliary type-0 PID/rank/max contract to set
their displayed rank.

Applied one narrowly-scoped server change in `PlayersBes.cs`:

- `GetV25Job14AuxiliaryStatusSkill(0, 18)` returns native `VoCongMoi[3,3]`
  only when it is exact PID `7000601` and the native type-0 entry is empty.
- `GetV25Job14AuxiliaryStatusSkill(0, 19)` does the equivalent for native
  `VoCongMoi[3,6]` and exact PID `7000602`.
- The existing serializer uses that helper consistently for the auxiliary PID,
  rank, and maximum-rank arrays.  Neither the native type-3 table, saved
  indices/blob, combat, DB, packet length, YBi nor client executable changes.

Static regression: all discovered `Test-V25*.ps1` suites PASS.  Canonical
VS2022 Community build: **0 errors, 134 pre-existing warnings**.  The new
binary is running visibly after a clean restart, but gameplay is pending.  The
acceptance check is an elevated live dump after relog, which must show:

```text
aux[18] = 7000601, rankWord 7, maxWord 7
aux[19] = 7000602, rankWord 7, maxWord 7
widget 7000601/7000602 = level 7, max 7
```

Only a matching dump plus the UI's visual `7/7` proves this repair complete.
