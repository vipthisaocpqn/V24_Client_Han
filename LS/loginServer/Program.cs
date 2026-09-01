using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace loginServer
{
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			try
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(defaultValue: false);
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
				// WinExe processes have no console. Persist the complete loader chain so
				// startup failures (especially WinForms resource loads) are diagnosable.
				try
				{
					File.WriteAllText(
						Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup_crash.log"),
						FormatException(ex),
						Encoding.UTF8);
				}
				catch
				{
				}
				throw;
			}
		}

		private static string FormatException(Exception exception)
		{
			StringBuilder text = new StringBuilder();
			int depth = 0;
			for (Exception current = exception; current != null; current = current.InnerException)
			{
				text.AppendLine("=== exception depth " + depth + " ===");
				text.AppendLine(current.ToString());
				FileLoadException fileLoad = current as FileLoadException;
				if (fileLoad != null && !string.IsNullOrWhiteSpace(fileLoad.FusionLog))
				{
					text.AppendLine("=== fusion log ===");
					text.AppendLine(fileLoad.FusionLog);
				}
				depth++;
			}
			return text.ToString();
		}
	}
}
