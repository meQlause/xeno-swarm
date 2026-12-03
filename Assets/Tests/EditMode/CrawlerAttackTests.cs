using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class CrawlerAttackTests
    {
        private const float WindUpStep = 0.2f;
        private const float CooldownStep = 0.5f;
        private CrawlerAttack _attack;

        [SetUp]
        public void Create()
        {
            _attack = new CrawlerAttack(0.4f, 1f);
        }

        [Test]
        public void StaysInChaseWhileOutOfRange()
        {
            Assert.AreEqual(AttackPhase.Chase, _attack.Tick(5f, false));
        }

        [Test]
        public void InRangeStartsWindUp()
        {
            Assert.AreEqual(AttackPhase.WindUp, _attack.Tick(WindUpStep, true));
        }

        [Test]
        public void StrikesAfterWindUpThenCoolsDownThenChases()
        {
            _attack.Tick(WindUpStep, true);
            Assert.AreEqual(AttackPhase.WindUp, _attack.Tick(WindUpStep, true));
            Assert.AreEqual(AttackPhase.Strike, _attack.Tick(WindUpStep, true));
            Assert.AreEqual(AttackPhase.Cooldown, _attack.Tick(CooldownStep, true));
            Assert.AreEqual(AttackPhase.Cooldown, _attack.Tick(CooldownStep, true));
            Assert.AreEqual(AttackPhase.Chase, _attack.Tick(CooldownStep, true));
        }

        [Test]
        public void NoStrikeWhenTargetLeftRangeDuringWindUp()
        {
            _attack.Tick(WindUpStep, true);
            _attack.Tick(WindUpStep, true);
            Assert.AreEqual(AttackPhase.Chase, _attack.Tick(WindUpStep, false));
        }

        [Test]
        public void ResetReturnsToChase()
        {
            _attack.Tick(WindUpStep, true);
            _attack.Reset();
            Assert.AreEqual(AttackPhase.Chase, _attack.Phase);
        }
    }
}
