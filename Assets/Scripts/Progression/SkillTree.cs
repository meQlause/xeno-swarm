using System.Collections.Generic;
using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Skill Tree", fileName = "SkillTree")]
    public class SkillTree : ScriptableObject
    {
        [SerializeField]
        private SkillNode _root;

        [SerializeField]
        private SkillNode[] _nodes;

        [SerializeField]
        private SkillNodeLink[] _links;

        [SerializeField]
        [Min(1)]
        private int _emberBudget = 168;

        public SkillNode Root => _root;

        public SkillNode[] Nodes => _nodes;

        public SkillNodeLink[] Links => _links;

        public int EmberBudget => _emberBudget;

        public SkillGraph ToGraph()
        {
            var defs = new List<SkillDef>(_nodes.Length);
            foreach (var node in _nodes)
            {
                defs.Add(node.ToDef());
            }

            var links = new List<SkillLink>(_links.Length);
            foreach (var link in _links)
            {
                links.Add(new SkillLink(link.First.NodeId, link.Second.NodeId));
            }

            return new SkillGraph(_root.NodeId, defs, links);
        }
    }
}
