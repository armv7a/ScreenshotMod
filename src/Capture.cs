using System;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Manager;
using MelonLoader;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Bitmap = System.Drawing.Bitmap;
using Object = UnityEngine.Object;

namespace ResultScreenshot
{
    internal static class Capture
    {
        private const int Width = 1080;
        private const int Height = 1920;
        private const int Stride = Width * 4;
        private static readonly byte[][] Buffers = new byte[2][];

        internal static async Task<bool> SaveAsync(Vector3 center, int player, GameScoreList score)
        {
            try
            {
                var now = DateTimeOffset.Now;
                var header = ScreenshotConfig.HttpUpload ? HttpUpload.Header(now, player, score) : null;
                var pixels = await ReadMonitor(center, player);
                return await Task.Run(() => Save(pixels, now, player, header));
            }
            catch (Exception e)
            {
                MelonLogger.Error("Screenshot failed: " + e);
                return false;
            }
        }

        private static async Task<byte[]> ReadMonitor(Vector3 center, int player)
        {
            var target = RenderTexture.GetTemporary(Width, Height, 24);
            try
            {
                RenderMonitor(center, target);
                if (SystemInfo.supportsAsyncGPUReadback)
                {
                    var pending = new TaskCompletionSource<byte[]>();
                    AsyncGPUReadback.Request(target, 0, TextureFormat.RGBA32, request =>
                    {
                        try { pending.SetResult(request.hasError ? null : CopyPixels(request.GetData<byte>(), player)); }
                        catch (Exception e) { pending.SetException(e); }
                    });
                    GL.Flush();
                    var data = await pending.Task;
                    if (data != null) return data;
                }
                return ReadPixels(target, player);
            }
            finally
            {
                RenderTexture.ReleaseTemporary(target);
            }
        }

        private static void RenderMonitor(Vector3 center, RenderTexture target)
        {
            var source = Camera.main;
            var camera = new GameObject("ResultScreenshotCamera").AddComponent<Camera>();
            try
            {
                camera.CopyFrom(source);
                camera.enabled = false;
                camera.transform.position = new Vector3(center.x, center.y, source.transform.position.z);
                camera.rect = new Rect(0, 0, 1, 1);
                camera.orthographicSize = Height / 2f;
                camera.aspect = (float)Width / Height;
                camera.targetTexture = target;
                camera.Render();
            }
            finally
            {
                camera.targetTexture = null;
                Object.Destroy(camera.gameObject);
            }
        }

        private static byte[] ReadPixels(RenderTexture target, int player)
        {
            var previous = RenderTexture.active;
            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            try
            {
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
                return CopyPixels(texture.GetRawTextureData<byte>(), player);
            }
            finally
            {
                RenderTexture.active = previous;
                Object.Destroy(texture);
            }
        }

        private static byte[] CopyPixels(NativeArray<byte> data, int player)
        {
            if (data.Length != Stride * Height) throw new IOException("Unexpected screenshot size.");
            var pixels = Interlocked.Exchange(ref Buffers[player], null) ?? new byte[data.Length];
            data.CopyTo(pixels);
            return pixels;
        }

        private static bool Save(byte[] pixels, DateTimeOffset now, int player, string header)
        {
            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte red = pixels[i];
                pixels[i] = pixels[i + 2];
                pixels[i + 2] = red;
            }
            byte[] full, square;
            var pin = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                var top = IntPtr.Add(pin.AddrOfPinnedObject(), (Height - 1) * Stride);
                using (var image = new Bitmap(Width, Height, -Stride, PixelFormat.Format32bppRgb, top))
                {
                    full = Encode(image, Height);
                    square = Encode(image, Width);
                }
            }
            finally
            {
                pin.Free();
                Interlocked.Exchange(ref Buffers[player], pixels);
            }

            bool saved = !ScreenshotConfig.LocalSave || LocalScreenshots.Save(now, player, full, square);
            if (ScreenshotConfig.HttpUpload) saved &= HttpUpload.Send(player, header, full, square);
            return saved;
        }

        private static byte[] Encode(Bitmap image, int height)
        {
            var area = new System.Drawing.Rectangle(0, Height - height, Width, height);
            using (var rgb = image.Clone(area, PixelFormat.Format24bppRgb))
            using (var png = new MemoryStream(Width * height))
            {
                rgb.Save(png, ImageFormat.Png);
                if (png.Length == 0) throw new IOException("PNG encoding failed.");
                return png.ToArray();
            }
        }
    }
}
