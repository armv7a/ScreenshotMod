using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
    public enum TextAlignmentOptions { Center = 514 }
    public enum FontStyles { Bold = 1 }

    public class TMP_FontAsset : ScriptableObject { }
    public class TextMeshProUGUI : TMP_Text { }

    public abstract class TMP_Text : MaskableGraphic
    {
        public RectTransform rectTransform { get; }
        public string text { get; set; }
        public TMP_FontAsset font { get; set; }
        public Material fontSharedMaterial { get; set; }
        public TextAlignmentOptions alignment { get; set; }
        public FontStyles fontStyle { get; set; }
        public bool enableWordWrapping { get; set; }
        public bool enableAutoSizing { get; set; }
        public float fontSize { get; set; }
        public float fontSizeMin { get; set; }
        public float fontSizeMax { get; set; }
        public float characterSpacing { get; set; }
        public float lineSpacing { get; set; }
        public bool enableVertexGradient { get; set; }
        public VertexGradient colorGradient { get; set; }
        public bool extraPadding { get; set; }
        public virtual void UpdateMeshPadding() => throw null;
    }

    public struct VertexGradient
    {
        public VertexGradient(Color topLeft, Color topRight, Color bottomLeft, Color bottomRight) => throw null;
    }

    public static class ShaderUtilities
    {
        public static int ID_OutlineColor, ID_OutlineWidth, ID_OutlineSoftness, ID_FaceDilate;
        public static int ID_UnderlayColor, ID_UnderlayDilate, ID_UnderlaySoftness;
    }
}
