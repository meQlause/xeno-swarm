using ALS.Core;
using ALS.Player;

namespace ALS.Game
{
    public readonly struct SessionServices
    {
        public SessionServices(StatModifiers stats, IRandomSource random, ISpawner spawner)
        {
            Stats = stats;
            Random = random;
            Spawner = spawner;
        }

        public StatModifiers Stats { get; }

        public IRandomSource Random { get; }

        public ISpawner Spawner { get; }

        public void BindPlayer(PlayerController player, PlayerRegen regen, DodgeController dodge)
        {
            player.Bind(Stats);
            regen.Bind(Stats);
            dodge.Bind(Stats);
        }
    }
}
