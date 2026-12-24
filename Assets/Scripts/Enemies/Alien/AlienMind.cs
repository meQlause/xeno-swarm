using System.Collections.Generic;
using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class AlienMind : IDamageGuard
    {
        private readonly Dictionary<StoryEnemyKind, AlienBehaviour> _behaviours =
            new Dictionary<StoryEnemyKind, AlienBehaviour>();
        private readonly AlienTuning _tuning;
        private readonly AlienWorld _world;
        private readonly Transform _body;
        private AlienBehaviour _current = new SwarmBehaviour();
        private AlienIntent _last;

        internal AlienMind(AlienTuning tuning, AlienWorld world, Transform body)
        {
            _tuning = tuning;
            _world = world;
            _body = body;
        }

        internal float TurnScale => _current.TurnScale;

        public DamageInfo Filter(DamageInfo info)
        {
            var scale = _current.DamageScale(_body.forward, info.Direction);
            return Mathf.Approximately(scale, 1f)
                ? info
                : info.WithAmount(Mathf.Max(1, Mathf.RoundToInt(info.Amount * scale)));
        }

        internal void Become(StoryEnemyKind kind)
        {
            if (!_behaviours.TryGetValue(kind, out _current))
            {
                _current = Create(kind);
                _behaviours.Add(kind, _current);
            }

            _current.Reset();
            _last = AlienIntent.Wait;
        }

        internal void Alarm() => _current.Alarm();

        internal AlienIntent Think(AlienSense sense, bool isStopped)
        {
            if (isStopped)
            {
                return AlienIntent.Wait.Showing(_last.Form, _last.Cue);
            }

            _last = _current.Think(sense);
            return _last;
        }

        private AlienBehaviour Create(StoryEnemyKind kind)
        {
            return kind switch
            {
                StoryEnemyKind.Spitter => new SpitterBehaviour(_tuning.Spitter),
                StoryEnemyKind.Burrower => new BurrowerBehaviour(_tuning.Burrower, _world),
                StoryEnemyKind.Stalker => new StalkerBehaviour(_tuning.Stalker),
                StoryEnemyKind.Carapace => new CarapaceBehaviour(_tuning.Carapace),
                StoryEnemyKind.Mimic => new MimicBehaviour(_tuning.Mimic),
                StoryEnemyKind.Hollow => new HollowBehaviour(_tuning.Hollow, _world),
                _ => new SwarmBehaviour(),
            };
        }
    }
}
