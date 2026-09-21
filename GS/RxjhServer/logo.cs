using System;
using System.IO;

namespace RxjhServer;

public class logo
{
	private static readonly object V25AuditSync = new object();
	private static readonly string[] V25AuditCriticalPrefixes = new string[]
	{
		"V25UNHANDLED", "V25MANAGE_CASE", "V25TRACE", "V25DB_", "V25CHAR", "V25INIT",
		"V25STARTUP", "V25HANDSHAKE",
		"V25LOGIN", "V25RELOG", "V25SHOP", "V25ITEM", "V25EQUIP",
		"V25DEATH", "V25RESPAWN", "V25JOB14", "V25NPC_INVALID"
	};
	private static StreamWriter V25AuditWriter;
	private static string V25AuditDate;
	private static int V25AuditPending;

	private static bool IsV25AuditCritical(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		// Flush lifecycle, protocol gaps, and state-changing actions immediately
		// so a short repro is still usable even when the operator stops the GS
		// before the normal buffered batch reaches 64 records.  High-frequency
		// wire lines remain batched to avoid reintroducing movement/combat stalls.
		for (int i = 0; i < V25AuditCriticalPrefixes.Length; i++)
		{
			if (text.StartsWith(V25AuditCriticalPrefixes[i], StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static void GMToolLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\GMTool_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void kickid(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\踢号日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void 账号登陆记录(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\重复登陆日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(string.Concat(DateTime.Now, " ", ErrTxt, "\r\n"));
		}
		catch
		{
		}
	}

	public static void WGTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\外挂检测_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FileTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\错误日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void pzTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\帮战日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void cfzTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\非法物品日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void zhtfTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\wep抓包日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void zhjsTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\道具加锁解锁_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FileCQTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\CQLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FileLoninTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\登陆日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void sjhdLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\自动活动_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void bbcjLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\百宝抽奖_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void ljczLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\累计充值_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void jshdLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\活动结束_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void deleteLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\删除日志_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FileDropItmeTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\DropItme_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FileItmeTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\ItmeLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FileBugTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\BugLog_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void FilePakTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\封包_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	// V25 forensic evidence must not depend on the operator's Pak-log menu
	// flag.  Keep a separate append-only file so a loading-screen repro still
	// leaves a complete, machine-readable record even when jllog is disabled.
	public static void V25AuditLog(string ErrTxt)
	{
		try
		{
			// This method is called from packet and combat paths. Opening a file for
			// every single V25 line caused visible movement/combat stalls when the
			// short high-frequency capture was enabled. Keep one append stream per
			// day and flush in small batches; logging remains append-only but no
			// longer serialises every packet on a CreateFile/CloseHandle pair.
			string day = DateTime.Now.ToString("yyyy_MM_dd");
			lock (V25AuditSync)
			{
				if (V25AuditWriter == null || !string.Equals(V25AuditDate, day, StringComparison.Ordinal))
				{
					if (V25AuditWriter != null)
					{
						V25AuditWriter.Flush();
						V25AuditWriter.Dispose();
					}
					if (!Directory.Exists("logs"))
					{
						Directory.CreateDirectory("logs");
					}
					V25AuditWriter = new StreamWriter(new FileStream("logs\\V25_Audit_" + day + ".log", FileMode.Append, FileAccess.Write, FileShare.Read));
					V25AuditWriter.AutoFlush = false;
					V25AuditDate = day;
					V25AuditPending = 0;
				}
				V25AuditWriter.Write(DateTime.Now.ToString("O") + " " + (ErrTxt ?? string.Empty) + "\r\n");
				V25AuditPending++;
				if (V25AuditPending >= 64 || IsV25AuditCritical(ErrTxt))
				{
					V25AuditWriter.Flush();
					V25AuditPending = 0;
				}
			}
		}
		catch
		{
			// Evidence logging must never be allowed to break packet handling.
		}
	}

	public static void SeveTxtLog(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("logs"))
			{
				Directory.CreateDirectory("logs");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("logs\\存档_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

	public static void 寄售记录(string ErrTxt)
	{
		try
		{
			if (!Directory.Exists("寄售物品记录"))
			{
				Directory.CreateDirectory("寄售物品记录");
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream("物品记录\\寄售日志_" + DateTime.Now.ToString("yyyy_MMdd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read));
			streamWriter.Write(DateTime.Now.ToString() + " " + ErrTxt + "\r\n");
		}
		catch
		{
		}
	}

    public static void Logchat(string string_0)
    {
        try
        {
            if (!Directory.Exists("logs"))
                Directory.CreateDirectory("logs");
            using (StreamWriter streamWriter = new StreamWriter((Stream)new FileStream("logs\\Logchat_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
                streamWriter.Write(DateTime.Now.ToString() + " " + string_0 + "\r\n");
        }
        catch
        {
        }
    }

    public static void gmtools(string Txt, int Type)
    {
        try
        {
            if (Type != 321)
            {
                if (!Directory.Exists("log_GM"))
                {
                    Directory.CreateDirectory("log_GM");
                }
                using (StreamWriter writer = new StreamWriter(new FileStream(@"log_GM\GM_TOOLS_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
                {
                    writer.Write(string.Concat(new object[] { DateTime.Now, " ", Txt, "\r\n" }));
                }
            }
        }
        catch
        {
        }
    }

    public static void BugTxtLog(string ErrTxt)
    {
        try
        {
            if (!Directory.Exists("lichsu"))
            {
                Directory.CreateDirectory("lichsu");
            }
            using (StreamWriter writer = new StreamWriter(new FileStream(@"lichsu\BUG_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
            {
                writer.Write(string.Concat(new object[] { DateTime.Now, " ", ErrTxt, "\r\n" }));
            }
        }
        catch
        {
        }
    }

    public static void logaddcash(string Txt)
    {
        try
        {
            if (!Directory.Exists("lichsu"))
            {
                Directory.CreateDirectory("lichsu");
            }
            using (StreamWriter writer = new StreamWriter(new FileStream(@"lichsu\logaddcash.txt", FileMode.Append, FileAccess.Write, FileShare.Read)))
            {
                writer.Write(string.Concat(new object[] { DateTime.Now, " ", Txt, "\r\n" }));
            }
        }
        catch
        {
        }
    }
}
