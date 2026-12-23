using ALS.Combat;
using ALS.Enemies;
using ALS.Weapons;

namespace ALS.Game
{
    public class NoiseWiring
    {
        private readonly AlienWorld _world;

        public NoiseWiring(BurrowSpawner burrows)
        {
            _world = burrows.World;
        }

        public void BindPlayer(WeaponMount weapon, Health player)
        {
            weapon.Fired += () => _world.EmitNoise(weapon.transform.position, _world.Hearing.ShotRadius);
            player.Damaged += _ => _world.EmitNoise(weapon.transform.position, _world.Hearing.HitRadius);
        }

        public void BindHeavy(HeavyMount heavy)
        {
            if (heavy != null)
            {
                heavy.Fired += () => _world.EmitNoise(heavy.transform.position, _world.Hearing.HeavyShotRadius);
            }
        }
    }
}
