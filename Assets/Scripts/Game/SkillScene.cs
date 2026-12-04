using ALS.Combat;
using ALS.Player;
using ALS.Weapons;

namespace ALS.Game
{
    public readonly struct SkillScene
    {
        public SkillScene(PlayerController player, DodgeController dodge, HealthComponent health, WeaponMount weapon)
        {
            Player = player;
            Dodge = dodge;
            Health = health;
            Weapon = weapon;
        }

        public PlayerController Player { get; }

        public DodgeController Dodge { get; }

        public HealthComponent Health { get; }

        public WeaponMount Weapon { get; }
    }
}
