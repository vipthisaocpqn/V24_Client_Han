using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RxjhServer.DbClss
{
    public static class Config
    {
        private static string iniPath = Application.StartupPath + "\\config\\config.ini";
        private static readonly object fileLock = new object();

        public static string Path
        {
            set { iniPath = value; }
        }

        /// <summary>
        /// Đọc giá trị từ file INI (Unicode / UTF-8)
        /// </summary>
        public static string IniReadValue(string section, string key)
        {
            try
            {
                if (!File.Exists(iniPath))
                    return string.Empty;

                string[] lines = File.ReadAllLines(iniPath, Encoding.UTF8);
                bool inSection = false;

                foreach (string rawLine in lines)
                {
                    string line = rawLine.Trim();

                    if (line.StartsWith(";") || string.IsNullOrEmpty(line))
                        continue;

                    if (line.StartsWith("[") && line.EndsWith("]"))
                    {
                        string sec = line.Substring(1, line.Length - 2).Trim();
                        inSection = sec.Equals(section, StringComparison.OrdinalIgnoreCase);
                        continue;
                    }

                    if (inSection && line.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase))
                    {
                        return line.Substring(key.Length + 1).Trim();
                    }
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"[Config Error] Đọc giá trị [{section}] {key} lỗi: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Ghi giá trị vào file INI (Unicode / UTF-8)
        /// </summary>
        public static void IniWriteValue(string section, string key, string value)
        {
            lock (fileLock)
            {
                try
                {
                    List<string> lines = new List<string>();
                    if (File.Exists(iniPath))
                        lines = File.ReadAllLines(iniPath, Encoding.UTF8).ToList();

                    bool sectionFound = false;
                    bool keyWritten = false;
                    int sectionStartIndex = -1;

                    for (int i = 0; i < lines.Count; i++)
                    {
                        string line = lines[i].Trim();

                        if (line.StartsWith("[") && line.EndsWith("]"))
                        {
                            string sec = line.Substring(1, line.Length - 2).Trim();
                            if (sec.Equals(section, StringComparison.OrdinalIgnoreCase))
                            {
                                sectionFound = true;
                                sectionStartIndex = i;
                                continue;
                            }
                            else if (sectionFound)
                            {
                                // Kết thúc section hiện tại
                                break;
                            }
                        }

                        if (sectionFound && line.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase))
                        {
                            lines[i] = $"{key}={value}";
                            keyWritten = true;
                            break;
                        }
                    }

                    if (!sectionFound)
                    {
                        lines.Add("");
                        lines.Add($"[{section}]");
                        lines.Add($"{key}={value}");
                    }
                    else if (!keyWritten)
                    {
                        if (sectionStartIndex >= 0)
                        {
                            int insertIndex = sectionStartIndex + 1;
                            while (insertIndex < lines.Count && !lines[insertIndex].StartsWith("["))
                                insertIndex++;
                            lines.Insert(insertIndex, $"{key}={value}");
                        }
                        else
                        {
                            lines.Add($"{key}={value}");
                        }
                    }

                    File.WriteAllLines(iniPath, lines, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, $"[Config Error] Ghi giá trị [{section}] {key} lỗi: {ex.Message}");
                }
            }
        }
    }
}
