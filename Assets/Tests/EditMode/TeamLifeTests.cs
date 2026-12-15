using System.Collections.Generic;
using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class TeamLifeTests
    {
        [Test]
        public void EmptyTeamIsNotWiped()
        {
            Assert.IsFalse(new TeamLife().IsWiped);
        }

        [Test]
        public void JoinTwiceCountsOnce()
        {
            var life = Pair();
            life.Join(1UL);
            Assert.AreEqual(2, life.Count);
        }

        [Test]
        public void OneDeathLeavesTheTeamAlive()
        {
            var life = Pair();
            Assert.IsFalse(life.MarkDead(1UL));
            Assert.IsTrue(life.IsDead(1UL));
            Assert.AreEqual(1, life.AliveCount);
        }

        [Test]
        public void LastDeathWipesTheTeam()
        {
            var life = Pair();
            life.MarkDead(1UL);
            Assert.IsTrue(life.MarkDead(2UL));
            Assert.IsTrue(life.IsWiped);
        }

        [Test]
        public void ReviveAllReturnsOnlyTheDead()
        {
            var life = Pair();
            life.MarkDead(2UL);
            var revived = new List<ulong>();
            life.ReviveAll(revived);
            CollectionAssert.AreEqual(new[] { 2UL }, revived);
            Assert.AreEqual(2, life.AliveCount);
        }

        [Test]
        public void ReviveAllClearsTheListFirst()
        {
            var revived = new List<ulong> { 9UL };
            Pair().ReviveAll(revived);
            Assert.IsEmpty(revived);
        }

        [Test]
        public void LeavingTheLastLivingPlayerWipesTheTeam()
        {
            var life = Pair();
            life.MarkDead(1UL);
            life.Leave(2UL);
            Assert.IsTrue(life.IsWiped);
        }

        [Test]
        public void UnknownPlayerIsNotDead()
        {
            Assert.IsFalse(Pair().IsDead(5UL));
        }

        private static TeamLife Pair()
        {
            var life = new TeamLife();
            life.Join(1UL);
            life.Join(2UL);
            return life;
        }
    }
}
