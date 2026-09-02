using System;
using System.Collections.Generic;
using System.Data;
using RxjhServer.DbClss;

namespace RxjhServer;

/// <summary>
/// Bảng dịch hiển thị tách khỏi dữ liệu game gốc.
///
/// SourceDatabase/SourceTable/SourceKey/SourceField xác định đúng bản ghi,
/// OriginalText là điều kiện chống dịch nhầm sau khi dữ liệu gốc thay đổi.
/// VietnameseText dùng nvarchar(max), còn dữ liệu Trung Quốc cũ không bị ghi đè.
/// </summary>
public static class GameTextLocalization
{
	private sealed class Entry
	{
		public string OriginalText;
		public string VietnameseText;
	}

	private static readonly object SyncRoot = new object();
	private static Dictionary<string, Entry> _entries = new Dictionary<string, Entry>(StringComparer.Ordinal);
	private static bool _schemaEnsured;

	public static int ApprovedCount
	{
		get
		{
			lock (SyncRoot)
			{
				return _entries.Count;
			}
		}
	}

	public static bool Load()
	{
		try
		{
			EnsureSchema();
			DataTable table = DBA.GetDBToDataTable(
				"SELECT SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText FROM dbo.GAME_TEXT_VI WHERE IsApproved = 1",
				"PublicDb");
			if (table == null)
			{
				return false;
			}

			Dictionary<string, Entry> next = new Dictionary<string, Entry>(StringComparer.Ordinal);
			foreach (DataRow row in table.Rows)
			{
				string sourceDatabase = Convert.ToString(row["SourceDatabase"]);
				string sourceTable = Convert.ToString(row["SourceTable"]);
				string sourceKey = Convert.ToString(row["SourceKey"]);
				string sourceField = Convert.ToString(row["SourceField"]);
				string originalText = Convert.ToString(row["OriginalText"]);
				string vietnameseText = Convert.ToString(row["VietnameseText"]);
				if (string.IsNullOrEmpty(sourceDatabase) || string.IsNullOrEmpty(sourceTable) ||
					string.IsNullOrEmpty(sourceKey) || string.IsNullOrEmpty(sourceField) ||
					vietnameseText == null)
				{
					continue;
				}
				next[MakeKey(sourceDatabase, sourceTable, sourceKey, sourceField)] = new Entry
				{
					OriginalText = originalText ?? string.Empty,
					VietnameseText = vietnameseText
				};
			}

			lock (SyncRoot)
			{
				_entries = next;
			}
			Form1.WriteLine(2, "[TextVI] Đã nạp bản dịch được duyệt: " + next.Count);
			return true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "[TextVI] Không nạp được lớp bản dịch: " + ex.Message);
			return false;
		}
	}

	public static string Get(string sourceDatabase, string sourceTable, object sourceKey, string sourceField, string originalText)
	{
		if (originalText == null || string.IsNullOrEmpty(sourceDatabase) || string.IsNullOrEmpty(sourceTable) ||
			sourceKey == null || string.IsNullOrEmpty(sourceField))
		{
			return originalText;
		}

		string key = MakeKey(sourceDatabase, sourceTable, Convert.ToString(sourceKey), sourceField);
		lock (SyncRoot)
		{
			if (_entries.TryGetValue(key, out Entry entry) && string.Equals(entry.OriginalText, originalText, StringComparison.Ordinal))
			{
				return entry.VietnameseText;
			}
		}
		return originalText;
	}

	private static string MakeKey(string sourceDatabase, string sourceTable, string sourceKey, string sourceField)
	{
		return (sourceDatabase ?? string.Empty).Trim().ToUpperInvariant() + "\u001f" +
			(sourceTable ?? string.Empty).Trim().ToUpperInvariant() + "\u001f" +
			(sourceKey ?? string.Empty).Trim() + "\u001f" +
			(sourceField ?? string.Empty).Trim().ToUpperInvariant();
	}

	private static void EnsureSchema()
	{
		lock (SyncRoot)
		{
			if (_schemaEnsured)
			{
				return;
			}
		}

		const string sql = @"
IF OBJECT_ID(N'dbo.GAME_TEXT_VI', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GAME_TEXT_VI
    (
        LocalizationId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_GAME_TEXT_VI PRIMARY KEY,
        SourceDatabase varchar(32) NOT NULL,
        SourceTable varchar(128) NOT NULL,
        SourceKey varchar(128) NOT NULL,
        SourceField varchar(128) NOT NULL,
        OriginalText nvarchar(max) NOT NULL,
        VietnameseText nvarchar(max) NOT NULL,
        IsApproved bit NOT NULL CONSTRAINT DF_GAME_TEXT_VI_IsApproved DEFAULT (0),
        UpdatedAt datetime NOT NULL CONSTRAINT DF_GAME_TEXT_VI_UpdatedAt DEFAULT (GETDATE())
    );
END;
IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.GAME_TEXT_VI')
      AND name = N'UX_GAME_TEXT_VI_Source'
)
BEGIN
    CREATE UNIQUE INDEX UX_GAME_TEXT_VI_Source
        ON dbo.GAME_TEXT_VI(SourceDatabase, SourceTable, SourceKey, SourceField);
END;";

		int result = DBA.ExeSqlCommand(sql, "PublicDb");
		if (result >= 0)
		{
			lock (SyncRoot)
			{
				_schemaEnsured = true;
			}
		}
	}
}
