using System;
using System.IO;
using MelonLoader;
using MelonLoader.Utils;

namespace ResultScreenshot
{
    internal static class ScreenshotConfig
    {
        internal static bool Enabled { get; private set; }
        internal static bool Manual { get; private set; }

        internal static bool LocalSave { get; private set; }
        internal static int RetentionDays { get; private set; }
        internal static bool HttpUpload { get; private set; }
        internal static Uri ServerUrl { get; private set; }
        internal static int TimeoutMs { get; private set; }

        internal static void Load()
        {
            var path = Path.Combine(MelonEnvironment.UserDataDirectory, "ResultScreenshot.cfg");
            var core = MelonPreferences.CreateCategory("ResultScreenshot");
            core.SetFilePath(path);
            string mode = core.CreateEntry("Mode", "Manual", description:
                "Manual (default): Show the screenshot button. Press button 5 on the outer ring to capture. A message indicates success or failure.\n" +
                "Auto: Capture after the results animation ends. No button, manual input, or notifications.\n" +
                "Off: Do not capture, save, or upload screenshots.\n" +
                "Manual and Auto use the same output settings. With the default settings, switching to Auto still saves locally only.\n" +
                "Enabled settings (LocalSave / HttpUpload):\n" +
                "true  / false: Save locally only (default).\n" +
                "false / true: Upload only.\n" +
                "true  / true: Save locally and upload.\n" +
                "false / false: Disable screenshots (same as Off).").Value.Trim();

            var local = MelonPreferences.CreateCategory("ResultScreenshot_LocalSave");
            local.SetFilePath(path);
            LocalSave = local.CreateEntry("Enabled", true, description:
                "Save both PNGs (with and without the top frame) to the Screenshots folder in the game directory.").Value;
            bool autoDelete = local.CreateEntry("AutoDelete", false, description:
                "When local saving is active, clean up old screenshots at startup and every 24 hours (default: false).").Value;
            int days = local.CreateEntry("RetentionDays", 7, description:
                "Keep local screenshots for this many days after their last modification (default: 7). Values below 1 disable cleanup.").Value;
            RetentionDays = autoDelete && days > 0 ? days : 0;

            var http = MelonPreferences.CreateCategory("ResultScreenshot_HttpUpload");
            http.SetFilePath(path);
            HttpUpload = http.CreateEntry("Enabled", false, description:
                "Upload both PNGs, the player ID, and track details. Requires ServerUrl.").Value;
            string url = http.CreateEntry("ServerUrl", "", description:
                "Full HTTP or HTTPS endpoint URL. Setting this URL alone does not enable uploads.").Value.Trim();
            int seconds = http.CreateEntry("TimeoutSeconds", 10, description:
                "Upload timeout in seconds (default: 10, range: 2-60).").Value;
            TimeoutMs = Math.Max(2, Math.Min(60, seconds)) * 1000;

            core.SaveToFile(false);
            local.SaveToFile(false);
            http.SaveToFile(false);

            Manual = mode.Equals("Manual", StringComparison.OrdinalIgnoreCase);
            Enabled = Manual || mode.Equals("Auto", StringComparison.OrdinalIgnoreCase);
            if (!Enabled && !mode.Equals("Off", StringComparison.OrdinalIgnoreCase))
                MelonLogger.Warning("Invalid screenshot Mode. Use Manual, Auto or Off. Screenshots disabled.");
            if (!LocalSave && !HttpUpload) Enabled = false;
            if (!Enabled || !HttpUpload) return;

            Uri endpoint;
            if (Uri.TryCreate(url, UriKind.Absolute, out endpoint) &&
                (endpoint.Scheme == Uri.UriSchemeHttp || endpoint.Scheme == Uri.UriSchemeHttps))
                ServerUrl = endpoint;
            else
                MelonLogger.Error("HttpUpload requires a valid http:// or https:// ServerUrl.");
        }
    }
}
