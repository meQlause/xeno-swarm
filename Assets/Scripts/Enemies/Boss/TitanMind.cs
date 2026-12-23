using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class TitanMind : BossMind
    {
        private const int StompLook = 0;
        private const int SpitLook = 1;
        private const int SpawnLook = 2;

        private readonly BossData _data;
        private readonly BossArea[] _ground = new BossArea[1];
        private BossBrain _brain;

        internal TitanMind(BossRig rig, BossData data, AcidSpitter spitter)
            : base(rig, spitter)
        {
            _data = data;
        }

        internal override BossAttack Attack => _brain.CurrentAttack;

        internal override bool IsMoving => _brain.IsMoving;

        internal override void Begin()
        {
            _brain = new BossBrain(_data.ToSettings());
            _brain.StompTelegraphed += () => CueStomp(BossCueKind.Telegraph, _data.Stomp.TelegraphSeconds);
            _brain.Stomped += Stomp;
            _brain.Spat += Spit;
            _brain.Spawned += Spawn;
        }

        internal override void Tick(float deltaTime, Vector3 target, float healthShare)
        {
            var toTarget = Vector3.ProjectOnPlane(target - Rig.Body.position, Vector3.up);
            _brain.Tick(deltaTime, toTarget.magnitude);
        }

        internal override void Stop() => _brain.Stop();

        private void Spit()
        {
            Rig.Signals.Cue(new BossCue(BossCueKind.Volley, SpitLook, _data.Spit.Seconds, 0f));
            Volley();
        }

        private void Spawn()
        {
            Rig.Signals.Cue(new BossCue(BossCueKind.Strike, SpawnLook, 0f, 0f));
            Rig.Signals.Summon(Rig.Body.position, StoryEnemyKind.Crawler, _data.SummonCount);
        }

        private void Stomp()
        {
            CueStomp(BossCueKind.Strike, _data.Stomp.RecoverySeconds);
            Rig.Signals.Stomp();
            Rig.Context.StompAt(Rig.Body.position, _data.Stomp);
        }

        private void CueStomp(BossCueKind kind, float seconds)
        {
            var size = new Vector2(0f, _data.Stomp.Radius);
            _ground[0] = new BossArea(BossShape.Circle, Rig.Body.position, Rig.Body.forward, size);
            Rig.Signals.Cue(new BossCue(kind, (StompLook, seconds, 0f), _ground));
        }
    }
}
