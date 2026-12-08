using ALS.Core;
using ALS.Map;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class GrenadeKit
    {
        private readonly StoryInventory _inventory;
        private readonly ExtrasHudView _hud;
        private readonly LootTuning _tuning;
        private readonly Transform _thrower;
        private readonly GrenadeQueue _queue;
        private readonly GrenadeBlast _blast;
        private readonly BreakableEffects _effects;

        public GrenadeKit(StoryInventory inventory, ExtrasHudView hud, LootTuning tuning, GrenadeParts parts)
        {
            _inventory = inventory;
            _hud = hud;
            _tuning = tuning;
            _thrower = parts.Thrower;
            _effects = parts.Effects;
            _blast = new GrenadeBlast(parts.BlastData);
            _queue = new GrenadeQueue(tuning.GrenadesInFlight, tuning.GrenadeFuseSeconds);
        }

        public void Bind()
        {
            _hud.GrenadePressed += Throw;
            _hud.SetGrenades(_inventory.Grenades);
        }

        public void Refresh()
        {
            _hud.SetGrenades(_inventory.Grenades);
        }

        public void Tick(float deltaTime)
        {
            while (_queue.TryDetonate(deltaTime, out var target))
            {
                _effects.Blast.Play(target, Quaternion.identity);
                _effects.PlayBlastSound(target);
                _blast.Detonate(target);
                deltaTime = 0f;
            }
        }

        private void Throw()
        {
            var target = _thrower.position + (_thrower.forward * _tuning.GrenadeRange);
            if (_inventory.Grenades > 0 && _queue.TryThrow(target))
            {
                _inventory.Grenades--;
                Refresh();
            }
        }
    }
}
