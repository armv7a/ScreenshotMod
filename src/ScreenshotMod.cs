using System;
using System.Threading;
using MelonLoader;

[assembly: MelonInfo(typeof(ResultScreenshot.ScreenshotMod), "ResultScreenshot", ResultScreenshot.ScreenshotMod.Version, "Alice")]
[assembly: MelonGame("sega-interactive", "Sinmai")]

namespace ResultScreenshot
{
    public sealed class ScreenshotMod : MelonMod
    {
        internal const string Version = "1.4.0";

        private Timer cleanupTimer;

        public override void OnInitializeMelon()
        {
            ScreenshotConfig.Load();
            var id = typeof(MAI2System.ConstParameter).GetField("GameIDStr");
            GameId = id == null ? null : (string)id.GetValue(null);

            if (ScreenshotConfig.Enabled && ScreenshotConfig.LocalSave && ScreenshotConfig.RetentionDays > 0)
                cleanupTimer = new Timer(_ => LocalScreenshots.DeleteExpired(), null, TimeSpan.Zero, TimeSpan.FromDays(1));
        }

        public override void OnDeinitializeMelon()
        {
            if (cleanupTimer != null) cleanupTimer.Dispose();
        }

        internal static string GameId { get; private set; }
    }
}
