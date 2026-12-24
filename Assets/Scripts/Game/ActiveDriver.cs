using ALS.Audio;
using ALS.Core;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class ActiveDriver
    {
        private readonly SkillRig _rig;
        private readonly ActiveSkillData _data;
        private readonly SkillBlast _blast;
        private readonly StoryHudView _hud;
        private readonly ActiveSlot _slot = new ActiveSlot();
        private readonly Decoy _decoy;
        private ActiveKind _equipped;

        public ActiveDriver(SkillRig rig, ActiveSkillData data, SkillBlast blast, StoryHudView hud)
        {
            _rig = rig;
            _data = data;
            _blast = blast;
            _hud = hud;
            _decoy = new Decoy(data.EchoPulseSeconds);
        }

        public void Bind()
        {
            _hud.ActivePressed += OnPressed;
            _decoy.Pulsed += point => _blast.Lure(point, _data.EchoLureRadius, _data.EchoPulseSeconds * 2f);
            _decoy.Exploded += OnDecoyExploded;
            _rig.World.Burrows.CrawlerDied += _ => OnKill();
            _rig.World.Bosses.Died += (_, _) => OnKill();
        }

        public void Tick(float deltaTime)
        {
            _slot.Cooldown.Tick(deltaTime);
            _decoy.Tick(deltaTime);
            var equipped = Equipped();
            if (equipped != _equipped)
            {
                _equipped = equipped;
                _hud.ShowActive(equipped != ActiveKind.None);
                _hud.SetActiveIcon(equipped);
            }

            _hud.SetActiveCharge(_slot.Cooldown.Charge);
        }

        private ActiveKind Equipped()
        {
            var chosen = _rig.World.Chapter.Progress.Inventory.ActiveSkill;
            return ActiveSlot.Resolve(
                chosen,
                _rig.Stats.IsActive(UpgradeEffect.Shockwave),
                _rig.Stats.IsActive(UpgradeEffect.Echo)
            );
        }

        private void OnPressed()
        {
            var kind = Equipped();
            if (!_slot.CanUse(kind))
            {
                return;
            }

            var origin = _rig.Scene.Player.transform.position;
            if (kind == ActiveKind.Shockwave)
            {
                Shockwave(origin);
            }
            else
            {
                PlaceEcho(origin);
            }
        }

        private void Shockwave(Vector3 origin)
        {
            _slot.Cooldown.Start(_data.ShockwaveCooldown);
            var spec = new PushSpec(_data.ShockwavePush, 0f, _data.ShockwaveStunSeconds);
            _blast.Push(origin, _data.ShockwaveRadius, spec);
            _rig.Feedback.Effects.Shockwave(origin);
            _rig.Feedback.Shaker.Shake(_data.ShakeStrength);
            _rig.Feedback.Sfx.Play(SoundId.Shockwave, origin);
        }

        private void PlaceEcho(Vector3 origin)
        {
            _slot.Cooldown.Start(_data.EchoCooldown);
            _decoy.Place(origin, _data.EchoSeconds);
            _rig.Feedback.Effects.Echo(origin, _data.ToHologramSpec());
            _rig.Feedback.Sfx.Play(SoundId.EchoDeploy, origin);
        }

        private void OnDecoyExploded(Vector3 point)
        {
            var damage = Mathf.RoundToInt(_data.EchoDamage * (1f + _rig.Stats.DamageBonus));
            _blast.Hurt(point, _data.EchoBlastRadius, damage);
            _rig.Feedback.Effects.Explosion(point);
            _rig.Feedback.Shaker.Shake(_data.ShakeStrength);
            _rig.Feedback.Sfx.Play(SoundId.EchoBlast, point);
        }

        private void OnKill()
        {
            if (_rig.Stats.IsActive(UpgradeEffect.Rampage))
            {
                _slot.Cooldown.Reduce(_data.RampageCutSeconds);
            }
        }
    }
}
