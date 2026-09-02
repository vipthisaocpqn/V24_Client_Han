using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;

namespace RxjhServer;

/// <summary>
/// Resolve tên viết tắt của map thành FLD_MID mà không thay đổi tên chuẩn
/// trong TBL_XWWL_MAP. Alias được nạp từ MapAliases.ini sau khi World.Maplist
/// đã nạp xong dữ liệu DB.
/// </summary>
public static class MapAliasResolver
{
	private static readonly ConcurrentDictionary<string, int> Aliases = new ConcurrentDictionary<string, int>();

	public static int Count => Aliases.Count;

	public static string Normalize(string value)
	{
		return (value ?? string.Empty).Trim().ToLowerInvariant();
	}

	public static bool TryResolveMapId(string input, out int mapId)
	{
		mapId = 0;
		string normalized = Normalize(input);
		if (normalized.Length == 0)
		{
			return false;
		}

		// Cho phép dùng map<ID> hoặc chính ID để debug mà không cần sửa file alias.
		string numericPart = normalized.StartsWith("map", StringComparison.Ordinal)
			? normalized.Substring(3)
			: normalized;
		if (int.TryParse(numericPart, out int numericId) && World.Maplist.ContainsKey(numericId))
		{
			mapId = numericId;
			return true;
		}

		if (Aliases.TryGetValue(normalized, out int aliasId) && World.Maplist.ContainsKey(aliasId))
		{
			mapId = aliasId;
			return true;
		}

		return false;
	}

	public static void Load(string filePath)
	{
		Aliases.Clear();
		if (!File.Exists(filePath))
		{
			Form1.WriteLine(6, "[MapAliasResolver] Không tìm thấy file alias: " + filePath);
			return;
		}

		int lineNumber = 0;
		foreach (string rawLine in File.ReadAllLines(filePath, new UTF8Encoding(false)))
		{
			lineNumber++;
			string line = rawLine.Trim();
			if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
			{
				continue;
			}

			int separator = line.IndexOf('=');
			if (separator <= 0 || separator == line.Length - 1)
			{
				Form1.WriteLine(6, "[MapAliasResolver] Bỏ qua dòng sai " + lineNumber + ": " + rawLine);
				continue;
			}

			string alias = Normalize(line.Substring(0, separator));
			string mapText = line.Substring(separator + 1).Trim();
			if (alias.Length == 0 || !int.TryParse(mapText, out int mapId))
			{
				Form1.WriteLine(6, "[MapAliasResolver] Alias hoặc FLD_MID không hợp lệ ở dòng " + lineNumber);
				continue;
			}
			if (!World.Maplist.ContainsKey(mapId))
			{
				Form1.WriteLine(6, "[MapAliasResolver] Alias " + alias + " trỏ tới map chưa có trong DB: " + mapId);
				continue;
			}
			if (!Aliases.TryAdd(alias, mapId))
			{
				Form1.WriteLine(6, "[MapAliasResolver] Alias trùng, giữ giá trị đầu tiên: " + alias);
			}
		}

		Form1.WriteLine(2, "[MapAliasResolver] Đã nạp " + Aliases.Count + " alias map từ " + Path.GetFileName(filePath));
	}
}
