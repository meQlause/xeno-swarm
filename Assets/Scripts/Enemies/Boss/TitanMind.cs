using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class TitanMind : BossMind
    {
        private readonly BossRig _rig;
        private readonly BossData _data;
        private readonly AcidSpitter _spitter;
        private BossBrain _brain;

        internal TitanMind(BossRig rig, BossData data, AcidSpitter spitter)
        {
            _rig = rig;
            _data = data;
            _spitter = spitter;
        }

        internal override BossAttack Attack => _brain.CurrentAttack;

        internal override bool IsMoving => _brain.IsMoving;

        internal override void Begin()
        {
            var diameter = _data.Stomp.Radius * 2f;
            _rig.WarningRing.localScale = new Vector3(diameter, 1f, diameter);
            _brain = new BossBrain(_data.ToSettings());
            _brain.StompTelegraphed += () => _rig.WarningRing.gameObject.SetActive(true);
            _brain.Stomped += Stomp;
            _brain.Spat += () => _rig.Fire(_spitter);
            _brain.Spawned += () =>
                _rig.Signals.Summon(_rig.Body.position, StoryEnemyKind.Crawler, _data.SummonCount);
        }

        internal override void Tick(float deltaTime, Vector3 target, float healthShare)
        {
            var toTarget = Vector3.ProjectOnPlane(target - _rig.Body.position, Vector3.up);
            _brain.Tick(deltaTime, toTarget.magnitude);
        }

        internal override void Stop() => _brain.Stop();

        private void Stomp()
        {
            _rig.WarningRing.gameObject.SetActive(false);
            _rig.Context.Effects.Stomp.Play(_rig.Body.position, Quaternion.identity);
            _rig.Signals.Stomp();
            _rig.Context.StompAt(_rig.Body.position, _data.Stomp);
        }
    }
}
