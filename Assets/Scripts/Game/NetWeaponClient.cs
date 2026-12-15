using ALS.Core;
using ALS.Net;
using ALS.UI;

namespace ALS.Game
{
    public class NetWeaponClient
    {
        private readonly NetFireChannel _fire;
        private readonly WaveArsenal _arsenal;
        private readonly HudRoot _hud;
        private readonly GameData _data;

        public NetWeaponClient(NetFireChannel fire, WaveArsenal arsenal, HudRoot hud, GameData data)
        {
            _fire = fire;
            _arsenal = arsenal;
            _hud = hud;
            _data = data;
        }

        public void Bind()
        {
            _arsenal.Flow.EnterCoop();
            _fire.ArmReceived += OnArm;
            _fire.PodReceived += OnPod;
        }

        public void Reset()
        {
            _arsenal.Flow.Loadout.Clear();
            if (_arsenal.Flow.Pod != null)
            {
                _arsenal.Flow.Pod.Withdraw();
            }
        }

        private void OnArm(ArmNotice notice)
        {
            if (notice.Kind == ArmKind.Refill)
            {
                _arsenal.Flow.Loadout.Refill();
                return;
            }

            _arsenal.Flow.Choice.ApplyOffer(_arsenal.Catalog.Heavies[notice.WeaponIndex]);
        }

        private void OnPod(PodNotice notice)
        {
            var pod = _arsenal.Flow.Pod;
            if (pod == null)
            {
                return;
            }

            if (!notice.IsActive)
            {
                pod.Withdraw();
                return;
            }

            var weapon = _arsenal.Catalog.Heavies[notice.WeaponIndex];
            pod.Launch(notice.Position, weapon.WeaponId, _arsenal.FindPodModel(weapon.WeaponId), null);
            _hud.Banner.Show(string.Format(_data.PodBannerFormat, weapon.Title.ToUpperInvariant()));
        }
    }
}
