using System.Collections;
using DB;
using HarmonyLib;
using Manager;
using MelonLoader;
using Process;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace ResultScreenshot
{
    [HarmonyPatch(typeof(ResultProcess), "OnUpdate")]
    internal static class ResultInput
    {
        private static void Postfix(ResultProcess.ResultSequence ____sequence,
            Monitor.ResultMonitor[] ____monitors, bool[] ____isButtonActive, bool[] ____isNextWait,
            GameScoreList[] ____gameScoreLists, ProcessDataContainer ___container)
        {
            if (!ScreenshotConfig.Enabled) return;
            foreach (var monitor in ____monitors)
            {
                if (!monitor || !monitor.IsActive()) continue;
                int player = monitor.MonitorIndex;
                bool skipStarted = ScreenshotConfig.Manual && ____sequence == ResultProcess.ResultSequence.Staging
                                   && ____isButtonActive[player];
                bool ready = !____isNextWait[player] && (skipStarted || ____sequence == ResultProcess.ResultSequence.Update);
                var overlay = monitor.GetComponent<ResultOverlay>();
                if (!overlay && ready) overlay = monitor.gameObject.AddComponent<ResultOverlay>();
                if (overlay) overlay.Tick(player, ready, ___container.processManager, ____gameScoreLists[player]);
            }
        }
    }

    internal sealed class ResultOverlay : MonoBehaviour
    {
        private static Sprite buttonFace;
        private static TMP_FontAsset japaneseFont;
        private static Material captionMaterial;
        private CommonButtonObject button;
        private Image buttonImage;
        private bool used;

        private void Awake()
        {
            if (!ScreenshotConfig.Manual) return;
            var slot = transform.Find("Canvas/Main/UI_Buttons/UI_Button05");
            if (!slot)
            {
                MelonLogger.Warning("Result button 05 not found.");
                return;
            }

            var next = slot.parent.Find("UI_Button04");
            if (next) slot.localPosition = Vector3.Scale(next.localPosition, new Vector3(-1, 1, 1));

            var info = ButtonControllerBase.GetFlatButtonParam(ButtonControllerBase.FlatButtonType.Ok);
            if (!buttonFace) buttonFace = WithoutCaption(info.Image);
            info.Image = buttonFace;
            button = Instantiate(CommonPrefab.GetFlatButtonObject(), slot);
            button.Initialize(GetComponent<Monitor.ResultMonitor>().MonitorIndex,
                InputManager.ButtonSetting.Button05, info.LedColor);
            button.SetSymbol(info, false);

            buttonImage = button.GetComponentInChildren<Image>();
            buttonImage.raycastTarget = false;
            AddCaption(buttonImage.transform);
        }

        private static void AddCaption(Transform parent)
        {
            bool japanese = ScreenshotMod.GameId == "SDEZ";
            var label = new GameObject("Caption", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.rectTransform.SetParent(parent, false);
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.enableWordWrapping = false;
            label.enableAutoSizing = !japanese;
            if (japanese)
            {
                if (!japaneseFont)
                    japaneseFont = System.Array.Find(Resources.FindObjectsOfTypeAll<TMP_FontAsset>(),
                        font => font.name.StartsWith("SEGA_NewRodin")) ?? label.font;
                label.font = japaneseFont;
                label.rectTransform.sizeDelta = new Vector2(178, 88);
                label.rectTransform.anchoredPosition = new Vector2(1, 19);
                label.fontSize = 30;
                label.characterSpacing = -2;
                label.lineSpacing = -1;
                var yellow = new Color32(255, 249, 145, 255);
                label.enableVertexGradient = true;
                label.colorGradient = new VertexGradient(Color.white, Color.white, yellow, yellow);
            }
            else
            {
                label.rectTransform.sizeDelta = new Vector2(178, 70);
                label.rectTransform.anchoredPosition = new Vector2(0, 15);
                label.fontSizeMin = 16;
                label.fontSizeMax = 38;
                label.color = new Color32(255, 255, 200, 255);
            }

            if (!captionMaterial)
            {
                captionMaterial = new Material(label.fontSharedMaterial);
                captionMaterial.SetColor(ShaderUtilities.ID_OutlineColor, new Color32(215, 68, 13, 255));
                captionMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, japanese ? 0.42f : 0.26f);
                captionMaterial.SetFloat(ShaderUtilities.ID_FaceDilate, japanese ? 0.25f : 0.105f);
                if (japanese) captionMaterial.SetFloat(ShaderUtilities.ID_OutlineSoftness, 0.1f);
                captionMaterial.EnableKeyword("UNDERLAY_ON");
                captionMaterial.SetColor(ShaderUtilities.ID_UnderlayColor, new Color32(255, 208, 83, 220));
                captionMaterial.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.34f);
                captionMaterial.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.92f);
            }
            label.fontSharedMaterial = captionMaterial;
            label.extraPadding = true;
            label.UpdateMeshPadding();
            label.text = Localize("截图", "Screenshot", "<size=16>SCREENSHOT</size>\nスクリーン\nショット");
        }

        private static Sprite WithoutCaption(Sprite original)
        {
            var source = original.texture;
            var texture = new Texture2D(source.width, source.height, source.format, false);
            texture.Apply(false, true);
            Graphics.CopyTexture(source, 0, 0, texture, 0, 0);
            for (int x = 112; x < 244; x += 12)
                Graphics.CopyTexture(source, 0, 0, 100, 60, 12, 92, texture, 0, 0, x, 60);
            return Sprite.Create(texture, original.rect, new Vector2(0.5f, 0.5f), original.pixelsPerUnit,
                0, SpriteMeshType.FullRect);
        }

        private static string Localize(string chinese, string english, string japanese)
        {
            switch (ScreenshotMod.GameId)
            {
                case "SDGB": return chinese;
                case "SDEZ": return japanese;
                default: return english;
            }
        }

        internal void Tick(int player, bool ready, ProcessManager manager, GameScoreList score)
        {
            if (used) return;
            if (ScreenshotConfig.Manual)
            {
                if (!button) return;
                if (button.IsVisible() != ready) button.SetActiveButton(ready);
                if (!ready || !button.isActiveAndEnabled ||
                    !InputManager.GetButtonDown(player, InputManager.ButtonSetting.Button05))
                    return;

                buttonImage.gameObject.SetActive(false);
            }
            else if (!ready) return;

            used = true;
            StartCoroutine(SaveAtEndOfFrame(player, manager, score));
        }

        private IEnumerator SaveAtEndOfFrame(int player, ProcessManager manager, GameScoreList score)
        {
            yield return new WaitForEndOfFrame();
            var save = Capture.SaveAsync(transform.position, player, score);
            if (!ScreenshotConfig.Manual) yield break;

            button.Pressed();
            button.SetActiveImmediateButton(false);
            button.gameObject.SetActive(false);
            while (!save.IsCompleted) yield return null;
            ShowToast(manager, player, save.Result);
        }

        private static void ShowToast(ProcessManager manager, int player, bool saved)
        {
            var id = WindowMessageIDEnum.FindID("AddFavoriteMusic");
            if (!id.IsValid())
            {
                MelonLogger.Warning("Result notification not found.");
                return;
            }
            var message = saved
                ? Localize("截图已保存", "Screenshots saved", "スクリーンショットを保存しました")
                : Localize("截图保存失败", "Save failed", "保存に失敗しました");
            manager.EnqueueMessage(player, id, new WindowParam
            {
                replaceText = true,
                text = message,
                changeKind = true,
                kindID = saved ? WindowKindID.Common : WindowKindID.Attention
            });
        }
    }
}
