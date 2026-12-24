using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class HudCurtain
    {
        private readonly CanvasGroup[] _groups;

        public HudCurtain(Canvas hud)
        {
            var story = Object.FindAnyObjectByType<StoryUi>();
            _groups =
                story == null
                    ? new[] { GroupOf(hud.gameObject) }
                    : new[] { GroupOf(hud.gameObject), GroupOf(story.gameObject) };
        }

        public void Set(bool isHidden)
        {
            foreach (var group in _groups)
            {
                group.alpha = isHidden ? 0f : 1f;
                group.blocksRaycasts = !isHidden;
                group.interactable = !isHidden;
            }
        }

        private static CanvasGroup GroupOf(GameObject root) =>
            root.TryGetComponent<CanvasGroup>(out var group) ? group : root.AddComponent<CanvasGroup>();
    }
}
