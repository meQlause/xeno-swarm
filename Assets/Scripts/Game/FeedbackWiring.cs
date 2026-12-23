using ALS.Audio;
using ALS.Combat;
using ALS.Enemies;
using ALS.Feedback;
using ALS.Map;
using ALS.Player;
using ALS.Weapons;

namespace ALS.Game
{
    public class FeedbackWiring
    {
        private readonly Hitstop _hitstop;
        private readonly CameraShaker _shaker;
        private readonly FeedbackData _data;
        private readonly CombatVfxWiring _vfx;

        public FeedbackWiring(Hitstop hitstop, CameraShaker shaker, FeedbackData data)
        {
            _hitstop = hitstop;
            _shaker = shaker;
            _data = data;
            _shaker.Bind(data);
            _vfx = new CombatVfxWiring(shaker, data);
        }

        public void Bind(WeaponMount weapon, Health player, PropField props, BossSpawner bosses)
        {
            weapon.Fired += () => _shaker.Shake(_data.ShotImpulse);
            player.Damaged += _ => Hit(_data.PlayerHurtHitstop, _data.PlayerHurtImpulse);
            props.BarrelExploded += _ => Hit(_data.BarrelHitstop, _data.ExplosionImpulse);
            bosses.Spawned += _ => _shaker.Shake(_data.RoarImpulse);
            bosses.Created += boss => boss.GetComponent<Footsteps>().Stepped += BossStep;
            bosses.Stomped += () => _shaker.Shake(_data.StompImpulse);
            bosses.Died += (_, _) => _hitstop.Request(_data.BossDeathHitstop);
            _vfx.BindWorld(weapon, props, bosses);
        }

        public void BindUnits(BurrowSpawner burrows, HeavyMount heavy)
        {
            _vfx.BindUnits(burrows, heavy);
            new NoiseWiring(burrows).BindHeavy(heavy);
        }

        public void BindDodge(DodgeController dodge, LandingDust dust, RollFx roll)
        {
            dodge.Launched += () => roll.Begin(dodge.Direction);
            dodge.PhaseChanged += phase =>
            {
                if (phase == DodgePhase.Landing || phase == DodgePhase.Ready)
                {
                    roll.End();
                }
            };
            dodge.Landed += position =>
            {
                dust.Play(position);
                _shaker.Shake(_data.LandImpulse);
            };
        }

        public void BindJump(JumpController jump, LandingDust dust, JetFx jet)
        {
            jump.Launched += jet.Begin;
            jump.ThrustEnded += jet.Hang;
            jump.PhaseChanged += phase =>
            {
                if (phase == DodgePhase.Ready)
                {
                    jet.End();
                }
            };
            jump.Landed += position =>
            {
                jet.End();
                jet.Puff(position);
                dust.Play(position);
                _shaker.Shake(_data.LandImpulse);
            };
        }

        private void BossStep()
        {
            _shaker.Shake(_data.BossStepImpulse);
        }

        private void Hit(float hitstopSeconds, float impulse)
        {
            _hitstop.Request(hitstopSeconds);
            _shaker.Shake(impulse);
        }
    }
}
