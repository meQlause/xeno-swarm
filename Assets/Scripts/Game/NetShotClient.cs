using ALS.Core;
using ALS.Player;
using ALS.Weapons;

namespace ALS.Game
{
    public class NetShotClient
    {
        private readonly NetCombatLinks _links;
        private readonly PlayerController _player;

        public NetShotClient(NetCombatLinks links, PlayerController player)
        {
            _links = links;
            _player = player;
        }

        public void Bind()
        {
            _links.TeammateFx.Bind(new PrefabSpawner());
            _links.SceneWeapon.Fired += SendShot;
            _links.Fire.ShotReceived += _links.TeammateFx.Play;
        }

        private void SendShot()
        {
            var yaw = ShotRules.YawOf(_player.AimDirection);
            _links.Fire.SendFire(new ShotRequest(NetShotServer.PrimarySlot, _links.SceneWeapon.Muzzle.position, yaw));
        }
    }
}
