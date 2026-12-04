using UnityEngine;

namespace ALS.UI
{
    public class StoryUi : MonoBehaviour
    {
        [SerializeField]
        private StoryHudView _hud;

        [SerializeField]
        private SkillTreeScreen _screen;

        public StoryHudView Hud => _hud;

        public SkillTreeScreen Screen => _screen;
    }
}
