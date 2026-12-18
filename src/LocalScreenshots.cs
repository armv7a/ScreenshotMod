using System;
using System.Globalization;
using System.IO;
using MelonLoader;
using MelonLoader.Utils;

namespace ResultScreenshot
{
    internal static class LocalScreenshots
    {
        private const string Timestamp = "yyyyMMdd_HHmmss_fff";
        private static readonly string Folder = Path.Combine(MelonEnvironment.GameRootDirectory, "Screenshots");
        private static readonly string[] FileNames =
        {
            Timestamp + "'_P1_with_frame.png'", Timestamp + "'_P1_no_frame.png'",
            Timestamp + "'_P2_with_frame.png'", Timestamp + "'_P2_no_frame.png'"
        };

        internal static bool Save(DateTimeOffset now, int player, byte[] full, byte[] square)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                var path = Path.Combine(Folder, now.ToString(Timestamp, CultureInfo.InvariantCulture) + "_P" + (player + 1));
                WritePng(path + "_with_frame.png", full);
                WritePng(path + "_no_frame.png", square);
                return true;
            }
            catch (Exception e)
            {
                MelonLogger.Error("Screenshot failed: " + e);
                return false;
            }
        }

        private static void WritePng(string path, byte[] png)
        {
            using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                file.Write(png, 0, png.Length);
        }

        internal static void DeleteExpired()
        {
            try
            {
                var folder = new DirectoryInfo(Folder);
                if (!folder.Exists || (folder.Attributes & FileAttributes.ReparsePoint) != 0) return;

                var now = DateTime.UtcNow;
                foreach (var file in folder.EnumerateFiles("*_frame.png"))
                {
                    try
                    {
                        DateTime timestamp;
                        if ((file.Attributes & FileAttributes.ReparsePoint) != 0 ||
                            (now - file.LastWriteTimeUtc).TotalDays < ScreenshotConfig.RetentionDays ||
                            !DateTime.TryParseExact(file.Name, FileNames, CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp))
                            continue;
                        file.Delete();
                    }
                    catch (Exception e)
                    {
                        MelonLogger.Warning("Cannot delete screenshot " + file.Name + ": " + e.Message);
                    }
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("Screenshot cleanup failed: " + e.Message);
            }
        }
    }
}
