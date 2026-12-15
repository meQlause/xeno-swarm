using ALS.Core;
using ALS.Player;
using ALS.Weapons;

namespace ALS.Game
{
    public class NetShotClient
    {
        private readonly NetCombatLinks _links;
        private readonly PlayerController _player;
        private readonly HeavyMount _heavy;

        public NetShotClient(NetCombatLinks links, PlayerController player, HeavyMount heavy)
        {
            _links = links;
            _player = player;
            _heavy = heavy;
        }

        public void Bind()
        {
            _links.TeammateFx.Bind(new PrefabSpawner());
            _links.SceneWeapon.Fired += () => SendShot(NetShotServer.PrimarySlot);
            _heavy.Fired += () => SendShot(NetShotServer.HeavySlot);
            _links.Fire.ShotReceived += OnTeammateShot;
        }

        private void OnTeammateShot(ShotRequest request)
        {
            if (request.WeaponSlot <= NetShotServer.HeavySlot)
            {
                _links.TeammateFx.Play(request);
            }
        }

        private void SendShot(int slot)
        {
            var yaw = ShotRules.YawOf(_player.AimDirection);
            _links.Fire.SendFire(new ShotRequest(slot, _links.SceneWeapon.Muzzle.position, yaw));
        }
    }
}
