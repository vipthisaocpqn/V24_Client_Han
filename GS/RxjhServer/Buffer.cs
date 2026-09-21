using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using RxjhServer.HelperTools;

namespace RxjhServer;

public class Buffer
{
	[DllImport("HelpTool.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
	public static extern void iCopyMemory(int des, int sou, int len);

	[DllImport("HelpTool.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
	public static extern void Decrypt(int len, byte[] g_cur_key, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] lpBuffer);

	[DllImport("HelpTool.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
	public static extern void String2hex(string Str, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] lpBuffer);

	public static byte[] GetBytes(int value)
	{
		byte[] array = new byte[4];
		array[3] = (byte)((uint)(value >> 24) & 0xFFu);
		array[2] = (byte)((uint)(value >> 16) & 0xFFu);
		array[1] = (byte)((uint)(value >> 8) & 0xFFu);
		array[0] = (byte)((uint)value & 0xFFu);
		return array;
	}

	public static byte[] GetBytes(long value)
	{
		byte[] array = new byte[8];
		array[7] = (byte)((value >> 56) & 0xFF);
		array[6] = (byte)((value >> 48) & 0xFF);
		array[5] = (byte)((value >> 40) & 0xFF);
		array[4] = (byte)((value >> 32) & 0xFF);
		array[3] = (byte)((value >> 24) & 0xFF);
		array[2] = (byte)((value >> 16) & 0xFF);
		array[1] = (byte)((value >> 8) & 0xFF);
		array[0] = (byte)(value & 0xFF);
		return array;
	}

	public static int ToInt32(byte[] src, int offset)
	{
		return (src[offset] & 0xFF) | ((src[offset + 1] & 0xFF) << 8) | ((src[offset + 2] & 0xFF) << 16) | ((src[offset + 3] & 0xFF) << 24);
	}

	public static short ToInt16(byte[] src, int offset)
	{
		return (short)((src[offset] & 0xFF) | ((src[offset + 1] & 0xFF) << 8));
	}

	public unsafe static bool IsEquals(string str1, string str2)
	{
		bool result = true;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (str1.Length != str2.Length)
		{
			return false;
		}
		num = ((str1.Length % 4 != 0) ? (4 - str1.Length % 4) : 0);
		num2 = ((str2.Length % 4 != 0) ? (4 - str1.Length % 4) : 0);
		num3 = ((num > num2) ? num : num2);
		for (num4 = 0; num4 < num3; num4++)
		{
			if (num4 < num)
			{
				str1 += " ";
			}
			if (num4 < num2)
			{
				str2 += " ";
			}
		}
		fixed (char* ptr = str1)
		{
			fixed (char* ptr3 = str2)
			{
				char* ptr2 = ptr;
				char* ptr4 = ptr3;
				while (num4 < str1.Length)
				{
					if (*(long*)ptr2 == *(long*)ptr4)
					{
						num4 += 4;
						ptr2 += 4;
						ptr4 += 4;
						continue;
					}
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public unsafe static void BlockCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count)
	{
		int num = src.Length;
		int num2 = dst.Length;
		if (num - srcOffset >= count && num2 - dstOffset >= count)
		{
			fixed (byte* ptr = src)
			{
				fixed (byte* ptr3 = dst)
				{
					byte* ptr2 = ptr + srcOffset;
					iCopyMemory((int)(ptr3 + dstOffset), (int)ptr2, count);
				}
			}
		}
		else
		{
			// Keep the legacy error, but add bounded forensic context. The old
			// message dumped only the destination and could not identify which
			// login/world packet requested the invalid copy. This is observation
			// only: the out-of-range copy remains skipped as before.
			string v25stack = new StackTrace(true).ToString().Replace("\r\n", " <- ");
			if (v25stack.Length > 700)
			{
				v25stack = v25stack.Substring(0, 700);
			}
			int headLen = Math.Min(dst == null ? 0 : dst.Length, 64);
			byte[] dstHead = new byte[headLen];
			if (headLen > 0)
			{
				Array.Copy(dst, 0, dstHead, 0, headLen);
			}
			Form1.WriteLine(1, "V25BUFFER_BOUNDS|srcLen=" + (src == null ? 0 : src.Length) + "|srcOffset=" + srcOffset + "|dstLen=" + (dst == null ? 0 : dst.Length) + "|dstOffset=" + dstOffset + "|count=" + count + "|dstHead=" + Converter.ToString(dstHead) + "|stack=" + v25stack);
			Form1.WriteLine(1, "索引超出数组大小 目标数组[" + Converter.ToString(dst) + "]");
		}
	}
}
