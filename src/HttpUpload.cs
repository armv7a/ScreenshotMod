using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Manager;
using MelonLoader;

namespace ResultScreenshot
{
    internal static class HttpUpload
    {
        internal static string Header(DateTimeOffset now, int player, GameScoreList score)
        {
            if (ScreenshotConfig.ServerUrl == null) return null;
            if (score == null)
            {
                MelonLogger.Error("HttpUpload: no score available for P" + (player + 1));
                return null;
            }

            ulong userId = UserData.IsGuest(score.UserType) || score.IsTrial() || Net.UserID.IsGuest(score.UserID)
                ? 0UL : score.UserID;
            int musicId = score.SessionInfo.musicId;
            int difficulty = musicId >= 100000 ? 10 : score.SessionInfo.difficulty;
            return string.Format(CultureInfo.InvariantCulture,
                "{{\"userId\":{0},\"time\":{1},\"track\":{2},\"playSide\":{3},\"musicId\":{4},\"difficulty\":{5},\"data\":\"",
                userId, now.ToUnixTimeSeconds(), Math.Max(1, score.TrackNo), player + 1, musicId, difficulty);
        }

        internal static bool Send(int player, string header, byte[] full, byte[] square)
        {
            if (header == null) return false;
            try
            {
                int code = Post(player, header, full, square);
                if (code >= 200 && code < 300) return true;
                MelonLogger.Error("HttpUpload: unexpected HTTP " + code);
            }
            catch (WebException e)
            {
                using (var response = e.Response as HttpWebResponse)
                    MelonLogger.Error("HttpUpload: " + (response == null ? e.Status.ToString() : "HTTP " + (int)response.StatusCode));
            }
            catch (Exception e)
            {
                MelonLogger.Error("HttpUpload failed: " + e.GetType().Name);
            }
            return false;
        }

        private static int Post(int player, string header, byte[] full, byte[] square)
        {
            var request = WebRequest.CreateHttp(ScreenshotConfig.ServerUrl);
            request.Method = "POST";
            request.ContentType = "application/json; charset=utf-8";
            request.Accept = "application/json, */*";
            request.UserAgent = "ResultScreenshot/" + ScreenshotMod.Version;
            request.AllowAutoRedirect = false;
            request.KeepAlive = false;
            request.ConnectionGroupName = "ResultScreenshot/P" + (player + 1);
            request.ServicePoint.Expect100Continue = false;
            request.Timeout = request.ReadWriteTimeout = ScreenshotConfig.TimeoutMs;
            const string middle = "\",\"dataNoFrame\":\"";
            const string end = "\"}";
            request.AllowWriteStreamBuffering = false;
            request.ContentLength = header.Length + middle.Length + end.Length
                + 4 * ((full.Length + 2) / 3 + (square.Length + 2) / 3);
            var buffer = new char[16384];
            using (var writer = new StreamWriter(request.GetRequestStream(), Encoding.ASCII, buffer.Length))
            {
                writer.Write(header);
                WriteBase64(writer, full, buffer);
                writer.Write(middle);
                WriteBase64(writer, square, buffer);
                writer.Write(end);
            }
            using (var response = (HttpWebResponse)request.GetResponse())
                return (int)response.StatusCode;
        }

        private static void WriteBase64(StreamWriter writer, byte[] data, char[] buffer)
        {
            int chunk = buffer.Length / 4 * 3;
            for (int offset = 0; offset < data.Length; offset += chunk)
            {
                int count = Math.Min(chunk, data.Length - offset);
                int length = Convert.ToBase64CharArray(data, offset, count, buffer, 0);
                writer.Write(buffer, 0, length);
            }
        }
    }
}
