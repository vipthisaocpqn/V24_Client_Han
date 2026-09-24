using System;

namespace RxjhServer;

/// <summary>
/// Byte-exact parser for the V25 class-23 ascension plus request after
/// Players.ManagePacket normalizes the wire frame. V25 sends a 186-byte frame
/// with two reserved bytes at offsets 6..7; ManagePacket removes those bytes,
/// rewrites the declared length, and passes a 184-byte buffer whose opcode is
/// at offset 6, body length at offset 8, and exact skill PID at offset 10.
/// </summary>
public static class V25Job14AscensionUpgradeWire
{
	public static bool TryReadSkillPid(byte[] packet, int length, out int skillPid)
	{
		skillPid = 0;
		if (packet == null || length < 14 || length != packet.Length)
		{
			return false;
		}
		if (packet[0] != 0xAA || packet[1] != 0x55 ||
			packet[length - 2] != 0x55 || packet[length - 1] != 0xAA)
		{
			return false;
		}
		if (BitConverter.ToUInt16(packet, 2) != length - 6 ||
			BitConverter.ToUInt16(packet, 6) != 0x1806)
		{
			return false;
		}
		int bodyLength = BitConverter.ToUInt16(packet, 8);
		if (bodyLength < 4 || bodyLength + 12 != length)
		{
			return false;
		}
		skillPid = BitConverter.ToInt32(packet, 10);
		return skillPid > 0;
	}
}
