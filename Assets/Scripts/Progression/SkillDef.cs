using ALS.Core;

namespace ALS.Progression
{
    public readonly struct SkillDef
    {
        public SkillDef(string id, SkillBranch branch, int cost)
        {
            SkillId = id;
            Branch = branch;
            Cost = cost;
        }

        public string SkillId { get; }

        public SkillBranch Branch { get; }

        public int Cost { get; }
    }
}
