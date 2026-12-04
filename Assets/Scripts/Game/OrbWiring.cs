using ALS.Combat;
using ALS.Enemies;
using ALS.Map;
using ALS.Progression;
using UnityEngine;

namespace ALS.Game
{
    public class OrbWiring
    {
        private readonly XpOrbField _orbs;

        public OrbWiring(XpOrbField orbs)
        {
            _orbs = orbs;
        }

        public void Bind(BurrowSpawner burrows, BossSpawner bosses, PropField props, Health playerHealth)
        {
            burrows.CrawlerDied += _orbs.Drop;
            bosses.Died += DropOrbs;
            props.CrystalShattered += DropOrbs;
            playerHealth.Died += () => _orbs.enabled = false;
        }

        private void DropOrbs(Vector3 position, int count)
        {
            for (var index = 0; index < count; index++)
            {
                _orbs.Drop(position);
            }
        }
    }
}
