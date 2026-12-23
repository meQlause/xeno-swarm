using ALS.Audio;
using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Map;
using ALS.Player;
using ALS.Progression;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class AudioWiring
    {
        private readonly SfxPlayer _sfx;
        private readonly MultiKillCounter _multiKill = new MultiKillCounter(MultiKillSettings.Default);
        private Transform _boss;

        public AudioWiring(SfxPlayer sfx)
        {
            _sfx = sfx;
        }

        public void BindPlayer(WeaponMount weapon, Health player, GameStateMachine states)
        {
            weapon.Fired += () => _sfx.Play(SoundId.PistolShot);
            weapon.Heat.Overheated += () => _sfx.Play(SoundId.Overheat);
            weapon.Heat.CooledDown += () => _sfx.Play(SoundId.WeaponReady);
            player.Damaged += _ => _sfx.Play(SoundId.PlayerHurt);
            player.Died += () => _sfx.Play(SoundId.PlayerDeath);
            states.Changed += OnStateChanged;
        }

        public void BindDodge(DodgeController dodge)
        {
            dodge.Launched += () => _sfx.Play(SoundId.Roll);
        }

        public void BindJump(JumpController jump)
        {
            jump.Launched += () => _sfx.Play(SoundId.JumpStart);
            jump.Landed += position => _sfx.Play(SoundId.JumpLand, position);
            jump.Refilled += () => _sfx.Play(SoundId.JumpReady);
        }

        public void BindCrawlers(BurrowSpawner burrows, WaveDirector director)
        {
            burrows.CrawlerCreated += BindCrawlerSteps;
            burrows.CrawlerDamaged += info => _sfx.Play(SoundId.CrawlerHit, info.Point);
            burrows.CrawlerAttacked += position => _sfx.Play(SoundId.CrawlerAttack, position);
            burrows.CrawlerDied += OnCrawlerDied;
            director.SpawnTelegraphed += _ => _sfx.Play(SoundId.BurrowRumble);
            director.BossRequested += () => _sfx.Play(SoundId.BurrowRumble);
        }

        public void BindBosses(BossSpawner bosses)
        {
            bosses.Created += OnBossCreated;
            bosses.Spawned += _ => _sfx.Play(SoundId.BossRoar, _boss.position);
            bosses.Died += (position, _) => _sfx.Play(SoundId.BossDeath, position);
        }

        public void BindSession(PropField props, XpOrbField orbs, DodgeController dodge, JumpController jump)
        {
            BindDodge(dodge);
            BindJump(jump);
            BindWorld(props, orbs);
        }

        public void BindEnemies(BurrowSpawner burrows, WaveDirector director, BossSpawner bosses)
        {
            BindCrawlers(burrows, director);
            BindBosses(bosses);
        }

        public void BindWorld(PropField props, XpOrbField orbs)
        {
            props.BarrelExploded += position => _sfx.Play(SoundId.Explosion, position);
            props.BarricadeHit += position => _sfx.Play(SoundId.BarricadeHit, position);
            props.BarricadeBroken += position => _sfx.Play(SoundId.BarricadeBreak, position);
            props.CrystalShattered += (position, _) => _sfx.Play(SoundId.CrystalShatter, position);
            orbs.Collected += position => _sfx.Play(SoundId.XpPickup, position);
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
            {
                _sfx.Play(SoundId.GameOver);
            }
        }

        private void BindCrawlerSteps(CrawlerController crawler)
        {
            crawler.GetComponent<Footsteps>().Bind(_sfx);
        }

        private void OnCrawlerDied(Vector3 position)
        {
            _sfx.Play(SoundId.CrawlerDeath, position);
            if (_multiKill.RegisterKill(Time.time))
            {
                _sfx.Play(SoundId.MultiKill);
            }
        }

        private void OnBossCreated(BossController boss)
        {
            _boss = boss.transform;
            boss.GetComponent<Footsteps>().Bind(_sfx);
            boss.Signals.Stomped += () => _sfx.Play(SoundId.BossStomp, _boss.position);
            boss.Signals.Spat += position => _sfx.Play(SoundId.BossSpit, position);
        }
    }
}
