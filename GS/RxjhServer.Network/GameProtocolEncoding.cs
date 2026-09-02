using System;
using System.Collections.Generic;
using System.Text;

namespace RxjhServer.Network;

/// <summary>
/// Encoding dùng cho các trường text legacy của YGOnline.exe.
/// Không dùng helper này cho log/UI/SQL hoặc chat nếu packet đó chưa được
/// capture xác nhận là dùng code page Trung Quốc.
/// </summary>
public static class GameProtocolEncoding
{
	private static readonly Encoding ChineseEncoding = Encoding.GetEncoding(
		936,
		EncoderFallback.ReplacementFallback,
		DecoderFallback.ReplacementFallback);

	private static readonly Encoding DisplayEncoding = Encoding.GetEncoding(
		1252,
		EncoderFallback.ReplacementFallback,
		DecoderFallback.ReplacementFallback);

	private static readonly Dictionary<char, string> VietnameseToCp1258 = new Dictionary<char, string>
	{
		{ 'À', "AÌ" }, { 'Á', "Aì" }, { 'Â', "Â" }, { 'Ã', "AÞ" }, { 'È', "EÌ" }, { 'É', "Eì" }, { 'Ê', "Ê" }, { 'Ì', "IÌ" },
		{ 'Í', "Iì" }, { 'Ò', "OÌ" }, { 'Ó', "Oì" }, { 'Ô', "Ô" }, { 'Õ', "OÞ" }, { 'Ù', "UÌ" }, { 'Ú', "Uì" }, { 'Ý', "Yì" },
		{ 'à', "aÌ" }, { 'á', "aì" }, { 'â', "â" }, { 'ã', "aÞ" }, { 'è', "eÌ" }, { 'é', "eì" }, { 'ê', "ê" }, { 'ì', "iÌ" },
		{ 'í', "iì" }, { 'ò', "oÌ" }, { 'ó', "oì" }, { 'ô', "ô" }, { 'õ', "oÞ" }, { 'ù', "uÌ" }, { 'ú', "uì" }, { 'ý', "yì" },
		{ 'Ă', "Ã" }, { 'ă', "ã" }, { 'Đ', "Ð" }, { 'đ', "ð" }, { 'Ĩ', "IÞ" }, { 'ĩ', "iÞ" }, { 'Ũ', "UÞ" }, { 'ũ', "uÞ" },
		{ 'Ơ', "Õ" }, { 'ơ', "õ" }, { 'Ư', "Ý" }, { 'ư', "ý" }, { 'Ạ', "Aò" }, { 'ạ', "aò" }, { 'Ả', "AÒ" }, { 'ả', "aÒ" },
		{ 'Ấ', "Âì" }, { 'ấ', "âì" }, { 'Ầ', "ÂÌ" }, { 'ầ', "âÌ" }, { 'Ẩ', "ÂÒ" }, { 'ẩ', "âÒ" }, { 'Ẫ', "ÂÞ" }, { 'ẫ', "âÞ" },
		{ 'Ậ', "Âò" }, { 'ậ', "âò" }, { 'Ắ', "Ãì" }, { 'ắ', "ãì" }, { 'Ằ', "ÃÌ" }, { 'ằ', "ãÌ" }, { 'Ẳ', "ÃÒ" }, { 'ẳ', "ãÒ" },
		{ 'Ẵ', "ÃÞ" }, { 'ẵ', "ãÞ" }, { 'Ặ', "Ãò" }, { 'ặ', "ãò" }, { 'Ẹ', "Eò" }, { 'ẹ', "eò" }, { 'Ẻ', "EÒ" }, { 'ẻ', "eÒ" },
		{ 'Ẽ', "EÞ" }, { 'ẽ', "eÞ" }, { 'Ế', "Êì" }, { 'ế', "êì" }, { 'Ề', "ÊÌ" }, { 'ề', "êÌ" }, { 'Ể', "ÊÒ" }, { 'ể', "êÒ" },
		{ 'Ễ', "ÊÞ" }, { 'ễ', "êÞ" }, { 'Ệ', "Eò" }, { 'ệ', "êò" }, { 'Ỉ', "IÒ" }, { 'ỉ', "iÒ" }, { 'Ị', "Iò" }, { 'ị', "iò" },
		{ 'Ọ', "Oò" }, { 'ọ', "oò" }, { 'Ỏ', "OÒ" }, { 'ỏ', "oÒ" }, { 'Ố', "Ôì" }, { 'ố', "ôì" }, { 'Ồ', "ÔÌ" }, { 'ồ', "ôÌ" },
		{ 'Ổ', "ÔÒ" }, { 'ổ', "ôÒ" }, { 'Ỗ', "ÔÞ" }, { 'ỗ', "ôÞ" }, { 'Ộ', "Ôò" }, { 'ộ', "ôò" }, { 'Ớ', "Õì" }, { 'ớ', "õì" },
		{ 'Ờ', "ÕÌ" }, { 'ờ', "õÌ" }, { 'Ở', "ÕÒ" }, { 'ở', "õÒ" }, { 'Ỡ', "ÕÞ" }, { 'ỡ', "õÞ" }, { 'Ợ', "Õò" }, { 'ợ', "õò" },
		{ 'Ụ', "Uò" }, { 'ụ', "uò" }, { 'Ủ', "UÒ" }, { 'ủ', "uÒ" }, { 'Ứ', "Ýì" }, { 'ứ', "ýì" }, { 'Ừ', "ÝÌ" }, { 'ừ', "ýÌ" },
		{ 'Ử', "ÝÒ" }, { 'ử', "ýÒ" }, { 'Ữ', "ÝÞ" }, { 'ữ', "ýÞ" }, { 'Ự', "Ýò" }, { 'ự', "ýò" }, { 'Ỳ', "YÌ" }, { 'ỳ', "yÌ" },
		{ 'Ỵ', "Yò" }, { 'ỵ', "yò" }, { 'Ỷ', "YÒ" }, { 'ỷ', "yÒ" }, { 'Ỹ', "YÞ" }, { 'ỹ', "yÞ" }
	};

	public static byte[] GetBytes(string value)
	{
		return ChineseEncoding.GetBytes(value ?? string.Empty);
	}

	/// <summary>
	/// Mã hóa và cắt theo byte nhưng không cắt giữa hai byte của ký tự CP936.
	/// Các packet legacy dùng kích thước field cố định nên không được dùng
	/// Encoding.GetBytes(value).Take(max) trực tiếp.
	/// </summary>
	public static byte[] GetBytesTruncated(string value, int maxBytes)
	{
		if (maxBytes <= 0 || string.IsNullOrEmpty(value))
		{
			return new byte[0];
		}

		StringBuilder accepted = new StringBuilder(value.Length);
		int byteCount = 0;
		for (int i = 0; i < value.Length; i++)
		{
			string character = value[i].ToString();
			int characterBytes = ChineseEncoding.GetByteCount(character);
			if (byteCount + characterBytes > maxBytes)
			{
				break;
			}
			accepted.Append(value[i]);
			byteCount += characterBytes;
		}

		return ChineseEncoding.GetBytes(accepted.ToString());
	}

	public static void CopyFixed(byte[] destination, int destinationOffset, string value, int fieldSize)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (destinationOffset < 0 || fieldSize < 0 || destinationOffset + fieldSize > destination.Length)
		{
			throw new ArgumentOutOfRangeException("fieldSize");
		}

		byte[] bytes = GetBytesTruncated(value, fieldSize);
		if (bytes.Length > 0)
		{
			Buffer.BlockCopy(bytes, 0, destination, destinationOffset, bytes.Length);
		}
	}

	/// <summary>
	/// Mã hóa trường hiển thị: chuỗi có dấu tiếng Việt dùng cùng quy tắc
	/// CP1258-compatible mà client hiện đang dùng ở packet 0x0066; chuỗi
	/// không có dấu Việt giữ CP936 để tên tiếng Trung cũ vẫn hiển thị đúng.
	/// </summary>
	public static byte[] GetDisplayBytesTruncated(string value, int maxBytes)
	{
		if (maxBytes <= 0 || string.IsNullOrEmpty(value))
		{
			return new byte[0];
		}

		if (!ContainsVietnamese(value))
		{
			return GetBytesTruncated(value, maxBytes);
		}

		StringBuilder accepted = new StringBuilder(value.Length);
		int byteCount = 0;
		for (int i = 0; i < value.Length; i++)
		{
			string character = VietnameseToCp1258.TryGetValue(value[i], out string mapped)
				? mapped
				: value[i].ToString();
			int characterBytes = DisplayEncoding.GetByteCount(character);
			if (byteCount + characterBytes > maxBytes)
			{
				break;
			}
			accepted.Append(character);
			byteCount += characterBytes;
		}

		return DisplayEncoding.GetBytes(accepted.ToString());
	}

	public static void CopyDisplayFixed(byte[] destination, int destinationOffset, string value, int fieldSize)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (destinationOffset < 0 || fieldSize < 0 || destinationOffset + fieldSize > destination.Length)
		{
			throw new ArgumentOutOfRangeException("fieldSize");
		}

		byte[] bytes = GetDisplayBytesTruncated(value, fieldSize);
		if (bytes.Length > 0)
		{
			Buffer.BlockCopy(bytes, 0, destination, destinationOffset, bytes.Length);
		}
	}

	private static bool ContainsVietnamese(string value)
	{
		foreach (char character in value)
		{
			if (VietnameseToCp1258.ContainsKey(character))
			{
				return true;
			}
		}
		return false;
	}
}
