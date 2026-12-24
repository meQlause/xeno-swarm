using ALS.Audio;
using ALS.Core;
using ALS.Feedback;
using ALS.Weapons;

namespace ALS.Game
{
    public class HeavyPresentation
    {
        private readonly HeavyFeel _feel;
        private readonly SfxPlayer _sfx;
        private readonly CameraShaker _shaker;
        private readonly HeavyModels _models;

        public HeavyPresentation(HeavyFeel feel, SfxPlayer sfx, CameraShaker shaker, HeavyModels models)
        {
            _feel = feel;
            _sfx = sfx;
            _shaker = shaker;
            _models = models;
        }

        public void ShowActive(WeaponLoadout loadout)
        {
            if (_models != null)
            {
                _models.Show(loadout.IsHeavyActive ? loadout.HeavyId : string.Empty);
            }
        }

        public void PlayShot(string weaponId)
        {
            if (_models != null && _models.ActiveAnimator != null)
            {
                _models.ActiveAnimator.PlayFire();
            }

            var entry = _feel != null ? _feel.Find(weaponId) : null;
            if (entry == null)
            {
                return;
            }

            if (_models != null && _models.Recoil != null)
            {
                _models.Recoil.Kick(entry.RecoilKick);
            }

            if (weaponId != WeaponIds.Pistol)
            {
                PlayImpact(entry);
            }
        }

        public void PlayReload(string weaponId, float seconds)
        {
            if (_models != null && _models.ActiveAnimator != null)
            {
                _models.ActiveAnimator.PlayReload(seconds);
            }

            var entry = _feel != null ? _feel.Find(weaponId) : null;
            if (entry != null && _sfx != null)
            {
                _sfx.Play(entry.ReloadSound);
            }
        }

        public void SetOverheated(bool isOverheated)
        {
            if (_models != null && _models.ActiveAnimator != null)
            {
                _models.ActiveAnimator.SetOverheated(isOverheated);
            }
        }

        public void SetWeaponState(bool isCharging, bool isSpinning)
        {
            if (_models == null || _models.ActiveAnimator == null)
            {
                return;
            }

            _models.ActiveAnimator.SetCharging(isCharging);
            _models.ActiveAnimator.SetSpinning(isSpinning);
        }

        private void PlayImpact(HeavyFeelEntry entry)
        {
            if (_sfx != null)
            {
                _sfx.Play(entry.Sound);
            }

            if (_shaker != null)
            {
                _shaker.Shake(entry.Shake);
            }
        }
    }
}
