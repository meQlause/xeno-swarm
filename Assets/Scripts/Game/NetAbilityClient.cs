using ALS.Core;
using ALS.Feedback;
using ALS.Player;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class NetAbilityClient
    {
        private readonly NetCombatLinks _links;
        private readonly PlayerMelee _melee;
        private readonly DodgeController _dodge;
        private readonly ITargetSource _targets;
        private MeleeSlashVfx _teammateSlash;

        public NetAbilityClient(
            NetCombatLinks links,
            (PlayerMelee Melee, DodgeController Dodge) own,
            ITargetSource targets
        )
        {
            _links = links;
            _melee = own.Melee;
            _dodge = own.Dodge;
            _targets = targets;
        }

        public void Bind()
        {
            var probe = new GhostMeleeProbe(_targets, _melee.Range, _melee.ArcDegrees);
            _melee.UseRemoteTargets(probe.HasTarget);
            _melee.StruckAt += OnStruck;
            _dodge.Launched += OnDodged;
            _teammateSlash = new GameObject("TeammateSlashVfx").AddComponent<MeleeSlashVfx>();
            _links.Fire.ShotReceived += OnTeammateShot;
        }

        private void OnStruck(Vector3 origin, Vector3 direction) => Send(NetShotServer.MeleeSlot, origin, direction);

        private void OnDodged() => Send(NetShotServer.DodgeSlot, _dodge.transform.position, _dodge.Direction);

        private void Send(int slot, Vector3 origin, Vector3 direction)
        {
            _links.Fire.SendFire(new ShotRequest(slot, origin, ShotRules.YawOf(direction)));
        }

        private void OnTeammateShot(ShotNotice notice)
        {
            var request = notice.Request;
            if (request.WeaponSlot == NetShotServer.MeleeSlot)
            {
                _teammateSlash.Play(request.Origin, ShotRules.DirectionFromYaw(request.YawDegrees));
            }
        }
    }
}
