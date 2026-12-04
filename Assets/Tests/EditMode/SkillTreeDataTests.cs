using System.Collections.Generic;
using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class SkillTreeDataTests
    {
        private SkillTree _tree;

        [SetUp]
        public void SetUp()
        {
            _tree = StoryDataAssets.LoadTree();
        }

        [Test]
        public void HasEveryNodeOfTheStoryDesignWithUniqueIds()
        {
            var ids = new HashSet<string>();
            foreach (var node in _tree.Nodes)
            {
                Assert.IsTrue(ids.Add(node.NodeId), node.NodeId);
            }

            Assert.AreEqual(23, _tree.Nodes.Length);
            Assert.AreEqual(SkillBranch.Core, _tree.Root.Branch);
        }

        [Test]
        public void EveryNodeCanBeUnlockedFromTheRoot()
        {
            var inventory = new StoryInventory { Ember = 100000 };
            var ledger = new SkillLedger(_tree.ToGraph(), inventory, new Wallet(inventory));
            var progressed = true;
            while (progressed)
            {
                progressed = false;
                foreach (var node in _tree.Nodes)
                {
                    progressed |= ledger.TryUnlock(node.NodeId);
                }
            }

            Assert.AreEqual(_tree.Nodes.Length - 1, inventory.Skills.Count);
        }

        [Test]
        public void AboutSixtyPercentOfTheTreeIsAffordableWithTheEmberBudget()
        {
            var total = 0;
            foreach (var node in _tree.Nodes)
            {
                total += node.EmberCost;
            }

            var share = (float)_tree.EmberBudget / total;
            Assert.That(share, Is.InRange(0.55f, 0.65f));
        }

        [Test]
        public void EveryHybridNeedsTwoOtherBranches()
        {
            var graph = _tree.ToGraph();
            var hybrids = 0;
            foreach (var node in _tree.Nodes)
            {
                if (node.Branch == SkillBranch.Hybrid)
                {
                    hybrids++;
                    Assert.GreaterOrEqual(DistinctBranches(graph, node.NodeId), 2, node.NodeId);
                }
            }

            Assert.AreEqual(4, hybrids);
        }

        [Test]
        public void GhostRollCutsTheRollCooldownFromTwoPointFiveToOnePointSix()
        {
            var ghostRoll = System.Array.Find(_tree.Nodes, node => node.NodeId == "ghost_roll");
            Assert.AreEqual(UpgradeEffect.RollCooldown, ghostRoll.Effects[0].Effect);
            Assert.AreEqual(2.5f - 1.6f, ghostRoll.Effects[0].Amount, 0.0001f);
        }

        private static int DistinctBranches(SkillGraph graph, string id)
        {
            var branches = new HashSet<SkillBranch>();
            foreach (var neighbour in graph.Neighbours(id))
            {
                branches.Add(graph.Branch(neighbour));
            }

            return branches.Count;
        }
    }
}
