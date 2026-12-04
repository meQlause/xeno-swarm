using ALS.Core;
using UnityEngine;

namespace ALS.UI
{
    public class SkillNodeData
    {
        public string NodeId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int Cost { get; set; }

        public SkillState State { get; set; }

        public SkillBranch Branch { get; set; }

        public Vector2 Position { get; set; }
    }
}
