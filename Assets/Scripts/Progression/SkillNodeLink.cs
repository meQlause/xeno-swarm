using System;
using UnityEngine;

namespace ALS.Progression
{
    [Serializable]
    public struct SkillNodeLink
    {
        [SerializeField]
        private SkillNode _first;

        [SerializeField]
        private SkillNode _second;

        public SkillNode First => _first;

        public SkillNode Second => _second;
    }
}
