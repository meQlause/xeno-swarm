using ALS.Map;
using ALS.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class HazardWiring
    {
        private readonly HazardContext _context;
        private readonly SkillScene _scene;
        private readonly BreakableEffects _effects;
        private readonly DeviceContext _devices;

        public HazardWiring(HazardContext context, SkillScene scene, BreakableEffects effects, Wallet wallet)
        {
            _context = context;
            _scene = scene;
            _effects = effects;
            _devices = new DeviceContext(cost => wallet.TrySpend(Currency.Scrap, cost));
        }

        public void Bind()
        {
            for (var index = 0; index < SceneManager.sceneCount; index++)
            {
                BindScene(SceneManager.GetSceneAt(index), LoadSceneMode.Additive);
            }

            SceneManager.sceneLoaded += BindScene;
        }

        public void Release()
        {
            SceneManager.sceneLoaded -= BindScene;
        }

        private void BindScene(Scene scene, LoadSceneMode mode)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                BindShootables(root.GetComponentsInChildren<ShootableHazard>(true));
                BindSpans(root.GetComponentsInChildren<FragileSpan>(true));
                BindPads(root.GetComponentsInChildren<BouncePad>(true));
                BindTurrets(root.GetComponentsInChildren<Turret>(true));
            }
        }

        private void BindShootables(ShootableHazard[] hazards)
        {
            foreach (var hazard in hazards)
            {
                hazard.Bind(_context);
                hazard.Triggered += _effects.PlayBlastSound;
            }
        }

        private void BindSpans(FragileSpan[] spans)
        {
            foreach (var span in spans)
            {
                span.Bind(_context);
            }
        }

        private void BindPads(BouncePad[] pads)
        {
            foreach (var pad in pads)
            {
                pad.Bind(_scene.Player);
            }
        }

        private void BindTurrets(Turret[] turrets)
        {
            foreach (var turret in turrets)
            {
                turret.Bind(_devices);
            }
        }
    }
}
