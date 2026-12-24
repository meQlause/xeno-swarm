using UnityEngine;

namespace ALS.UI
{
    public class ButtonArtSource : MonoBehaviour
    {
        private ButtonArt _art;
        private HudSkin _skin;

        public ButtonArt Art => _art ??= new ButtonArt();

        public HudSkin Skin
        {
            get
            {
                if (_skin == null)
                {
                    _skin = HudSkin.Load();
                }

                return _skin;
            }
        }

        public static ButtonArtSource For(Transform part)
        {
            var source = part.GetComponentInParent<ButtonArtSource>(true);
            return source != null ? source : part.root.gameObject.AddComponent<ButtonArtSource>();
        }

        private void OnDestroy() => _art?.Release();
    }
}
