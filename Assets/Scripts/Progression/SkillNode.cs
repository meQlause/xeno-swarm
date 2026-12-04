using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Skill Node", fileName = "SkillNode")]
    public class SkillNode : ScriptableObject
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _title;

        [SerializeField]
        [TextArea]
        private string _description;

        [SerializeField]
        private SkillBranch _branch;

        [SerializeField]
        [Min(0)]
        private int _emberCost;

        [SerializeField]
        private Vector2 _position;

        [SerializeField]
        private SkillEffectEntry[] _effects;

        public string NodeId => _id;

        public string Title => _title;

        public string Description => _description;

        public SkillBranch Branch => _branch;

        public int EmberCost => _emberCost;

        public Vector2 Position => _position;

        public SkillEffectEntry[] Effects => _effects;

        public SkillDef ToDef()
        {
            return new SkillDef(_id, _branch, _emberCost);
        }
    }
}
