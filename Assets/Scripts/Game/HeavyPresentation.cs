using ALS.Audio;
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
            _models.Show(loadout.IsHeavyActive ? loadout.HeavyId : string.Empty);
        }

        public void PlayShot(string weaponId)
        {
            var entry = _feel.Find(weaponId);
            if (entry == null)
            {
                return;
            }

            _sfx.Play(entry.Sound);
            _shaker.Shake(entry.Shake);
        }
    }
}
