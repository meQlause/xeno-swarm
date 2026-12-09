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

        public static void Bind(SkillScene scene, SkillOutputs outputs, StoryHudView storyHud)
        {
            var playerObject = scene.Player.gameObject;
            var melee = playerObject.GetComponent<PlayerMelee>();
            if (melee == null)
            {
                melee = playerObject.AddComponent<PlayerMelee>();
            }

            var slashVfx = new GameObject("MeleeSlashVfx").AddComponent<MeleeSlashVfx>();
            melee.Bind(scene.Player, scene.Weapon);
            var playerTransform = scene.Player.transform;
            storyHud.MeleePressed += () => melee.TryStrike(playerTransform.position, playerTransform.forward);
            melee.CooldownChanged += storyHud.SetMeleeFill;
            storyHud.SetMeleeFill(1f);
            var visuals = playerObject.GetComponentInChildren<PlayerVisuals>(true);
            if (visuals != null)
            {
                melee.Struck += visuals.PlayMelee;
            }

            if (outputs.Shaker != null)
            {
                melee.Struck += () => outputs.Shaker.Shake(StrikeShakeStrength);
            }

            melee.StruckAt += slashVfx.Play;
        }
    }
}
