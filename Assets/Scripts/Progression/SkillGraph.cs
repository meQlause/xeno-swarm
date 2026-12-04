using System.Collections.Generic;
using ALS.Core;

namespace ALS.Progression
{
    public class SkillGraph
    {
        private readonly Dictionary<string, SkillDef> _defs = new Dictionary<string, SkillDef>();
        private readonly Dictionary<string, List<string>> _neighbours = new Dictionary<string, List<string>>();

        public SkillGraph(string rootId, IEnumerable<SkillDef> defs, IEnumerable<SkillLink> links)
        {
            RootId = rootId;
            foreach (var def in defs)
            {
                _defs[def.SkillId] = def;
                _neighbours[def.SkillId] = new List<string>();
            }

            foreach (var link in links)
            {
                Connect(link.First, link.Second);
                Connect(link.Second, link.First);
            }
        }

        public string RootId { get; }

        public bool Contains(string id)
        {
            return _defs.ContainsKey(id);
        }

        public int Cost(string id)
        {
            return _defs[id].Cost;
        }

        public SkillBranch Branch(string id)
        {
            return _defs[id].Branch;
        }

        public IReadOnlyList<string> Neighbours(string id)
        {
            return _neighbours[id];
        }

        private void Connect(string source, string target)
        {
            if (_neighbours.TryGetValue(source, out var list) && _defs.ContainsKey(target))
            {
                list.Add(target);
            }
        }
    }
}
