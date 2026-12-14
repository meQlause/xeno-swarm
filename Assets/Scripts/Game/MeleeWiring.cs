using ALS.Feedback;
using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public static class MeleeWiring
    {
        private const float StrikeShakeStrength = 0.12f;

        public static PlayerMelee Bind(PlayerController player, WeaponMount weapon, CameraShaker shaker)
        {
            var playerObject = player.gameObject;
            var melee = playerObject.GetComponent<PlayerMelee>();
            if (melee == null)
            {
                melee = playerObject.AddComponent<PlayerMelee>();
            }

            var slashVfx = new GameObject("MeleeSlashVfx").AddComponent<MeleeSlashVfx>();
            melee.Bind(player, weapon);
            var visuals = playerObject.GetComponentInChildren<PlayerVisuals>(true);
            if (visuals != null)
            {
                melee.Struck += visuals.PlayMelee;
            }

            if (shaker != null)
            {
                melee.Struck += () => shaker.Shake(StrikeShakeStrength);
            }

            melee.StruckAt += slashVfx.Play;
            return melee;
        }

        public static void Bind(SkillScene scene, SkillOutputs outputs, StoryHudView storyHud)
        {
            var melee = Bind(scene.Player, scene.Weapon, outputs.Shaker);
            var playerTransform = scene.Player.transform;
            storyHud.MeleePressed += () => melee.TryStrike(playerTransform.position, playerTransform.forward);
            melee.CooldownChanged += storyHud.SetMeleeFill;
            storyHud.SetMeleeFill(1f);
        }
    }
}
