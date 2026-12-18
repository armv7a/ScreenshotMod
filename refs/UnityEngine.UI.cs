namespace UnityEngine.UI
{
    public abstract class Graphic : MonoBehaviour
    {
        public virtual bool raycastTarget { get; set; }
        public virtual Color color { get; set; }
    }

    public abstract class MaskableGraphic : Graphic { }
    public class Image : MaskableGraphic { }
}
