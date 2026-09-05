# Hiệp Khách Free V25 Wire Contract — Initial Capture

Capture: `tools/hkfree_capture.pcapng`
Remote GS: `14.180.187.230:29901`
Remote LS: `14.180.187.230:29904`

## Framing

GS frames observed:

```text
AA 55 | u16 length | u32 sequence/reserved | u16 opcode | payload | 55 AA
```

Total frame length is `length + 6` for the observed packets.

## Initial GS flow

### Client → GS

```text
0x055F 309 B
0x0001 134 B
0x1606 14 B
0x0010 14 B
0x0016 36 B
0x0180 20 B
0x008F 14 B
0x0005 19 B
0x0211 / 0x054D / 0x0344 / 0x3073
```

### GS → Client

```text
0x0560 309 B
0x0002 72 B
0x2015 34 B
0x0169 16 B
0x0011 3491 B × 3
0x00C0 world/character records
0x0212 skill/KONGFU payload, observed 9628 B
0x0071 inventory/item payloads
```

## Important conclusion

`0x055F` is not the complete V25 login by itself. The server replies with `0x0560`, then the client continues with the already-known V24-compatible `0x0001` 134-byte connection login. This means the safest GS implementation is:

1. Add a V25 handshake branch for `0x055F` → `0x0560`.
2. Reuse the existing V24 `0x0001` authentication/session path after that branch.
3. Do not change the existing 77-byte server item layout or character-list packet until the 0x0071/0x0212 field maps are compared.

## Next reverse tasks

- Extract exact 309-byte `0x055F` and `0x0560` payloads.
- Compare the 134-byte `0x0001` V25 frame with the local V24 simulator/template.
- Map `0x0002`, `0x2015`, `0x0169` ACK/key/session semantics.
- Parse `0x0212` skill/KONGFU and `0x0071` item payload against DB/YBi PID sets.
- Correlate movement/item actions with timestamps and packet opcodes.

No DB migration is authorized from this capture alone.
