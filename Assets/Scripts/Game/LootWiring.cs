using ALS.Core;
using ALS.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class LootWiring
    {
        private const string KeyPrefix = "brk:";
        private readonly StoryProgress _progress;
        private readonly LootActors _actors;
        private readonly BreakableEffects _effects;
        private readonly LootDrops _drops;

        public LootWiring(StoryProgress progress, LootActors actors, BreakableEffects effects, LootDrops drops)
        {
            _progress = progress;
            _actors = actors;
            _effects = effects;
            _drops = drops;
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
                BindBreakables(root.GetComponentsInChildren<Breakable>(true));
                if (scene != SceneManager.GetActiveScene())
                {
                    BindBarrels(root.GetComponentsInChildren<Barrel>(true));
                }

                BindEggs(root.GetComponentsInChildren<EggSac>(true));
            }
        }

        private void BindBreakables(Breakable[] breakables)
        {
            foreach (var breakable in breakables)
            {
                var key = KeyPrefix + breakable.BreakId;
                if (_progress.IsCompleted(key))
                {
                    breakable.Restore();
                    continue;
                }

                breakable.Bind(_effects.DebrisFor(breakable.Data), _actors.Random);
                breakable.Finished += _ => _progress.Complete(key);
                breakable.Broken += OnBroken;
            }
        }

        private void BindBarrels(Barrel[] barrels)
        {
            var context = new BarrelContext(_effects.Blast, _actors.Player, _actors.Victim);
            foreach (var barrel in barrels)
            {
                barrel.Bind(context);
                barrel.Exploded += _effects.PlayBlastSound;
            }
        }

        private void BindEggs(EggSac[] eggs)
        {
            foreach (var egg in eggs)
            {
                egg.Bind(_actors.Player, _actors.Random);
                egg.Hatched += OnHatched;
                egg.CrawlerReleased += _actors.Burrows.SpawnAt;
            }
        }

        private void OnBroken(Breakable breakable)
        {
            _drops.Drop(breakable.Position, breakable.Loot);
            _effects.PlaySound(breakable.Data.Kind, breakable.Position);
        }

        private void OnHatched(Vector3 position)
        {
            _effects.Hatch.Play(position, Quaternion.identity);
            _effects.PlayHatchSound(position);
        }
    }
}
