using System;

namespace RxjhServer;

/// <summary>
/// Byte-exact builder for the V25 combat acknowledgement flow.
///
/// Remote CAP_04 proves that an accepted 0x0009 request receives an immediate
/// 00C0/000A record and, roughly one second later, this outer 0x0561 frame.
/// A later Job1/146201 capture proves this is a V25 client dialect rather than
/// a Job14-only dialect.  The historical class name remains to avoid needless
/// ABI churn; no job or skill PID remapping occurs in this builder.
/// </summary>
public static class V25Job14CombatWire
{
	public const ushort EffectOpcode = 0x0561;
	public const int EffectBodyLength = 48;
	public const int EffectFrameLength = 64;

	public static byte[] BuildEffectFrame(int attackerWorldId, int targetWorldId, int targetHpBeforeHit, int damage, int effectId, int skillPid)
	{
		byte[] frame = new byte[EffectFrameLength];
		frame[0] = 0xAA;
		frame[1] = 0x55;
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)(EffectFrameLength - 6)), 0, frame, 2, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(attackerWorldId), 0, frame, 4, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(EffectOpcode), 0, frame, 8, 2);
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)EffectBodyLength), 0, frame, 10, 2);

		// CAP_04_JOB14_ONE_SKILL_20260917, outer 0x0561 body (48 bytes).
		Buffer.BlockCopy(BitConverter.GetBytes(targetWorldId), 0, frame, 12, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(targetHpBeforeHit), 0, frame, 16, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(damage), 0, frame, 20, 4);
		// body +12 stays zero.
		Buffer.BlockCopy(BitConverter.GetBytes(1), 0, frame, 28, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(1), 0, frame, 32, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(effectId), 0, frame, 36, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(skillPid), 0, frame, 40, 4);

		// Remote 0x0561 has two observed trailer bytes before the AA55 tail.
		frame[60] = 0xDB;
		frame[61] = 0x7C;
		frame[62] = 0x55;
		frame[63] = 0xAA;
		return frame;
	}
}
