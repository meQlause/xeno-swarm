using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Preview driver: loops through every HUD feature so the UI can be judged without gameplay.
public class UIDemo : MonoBehaviour
{
    public HudView hud;
    public Sprite[] icons; // damage, multishot, explosive

    static WaitForSecondsRealtime Wait(float s) => new WaitForSecondsRealtime(s);

    IEnumerator Start()
    {
        var crawlers = new List<Transform>();
        foreach (var a in FindObjectsByType<Animator>(FindObjectsSortMode.None))
            if (a.name.Contains("Crawler")) crawlers.Add(a.transform);

        hud.SetWave(7); hud.SetXP(0.6f, 12); hud.SetHP(200, 200);
        hud.SetWeaponLocked(3, true); hud.SetWeapon(0);
        yield return Wait(1);

        while (true)
        {
            foreach (int hp in new[] { 144, 110, 70, 45 }) { hud.SetHP(hp, 200); yield return Wait(0.9f); }
            yield return Wait(2.5f); // low-HP pulse + heartbeat
            hud.SetHP(200, 200);

            for (int i = 6; i <= 10; i++) { hud.SetXP(i / 10f, 12); yield return Wait(0.3f); }
            hud.SetXP(0, 13);

            hud.SetWave(8); hud.ShowBanner("WAVE 8");
            yield return Wait(3);

            hud.ShowBanner("BOSS INCOMING");
            yield return Wait(1.5f);
            hud.ShowBoss("BROOD TITAN");
            for (float b = 1; b > 0.35f; b -= 0.13f) { hud.SetBossHP(b); yield return Wait(0.6f); }
            yield return Wait(1);
            hud.HideBoss();

            hud.ShowLevelUp(new[]
            {
                new CardData { title = "Sharp Rounds", description = "+15% bullet damage", icon = icons[0], rarity = Rarity.Common },
                new CardData { title = "Triple Tap", description = "Fire 3 bullets per shot in a spread", icon = icons[1], rarity = Rarity.Epic },
                new CardData { title = "Blast Radius", description = "Bullets explode on impact for area damage", icon = icons[2], rarity = Rarity.Legendary },
            }, i => Debug.Log("picked " + i));
            yield return Wait(4);
            hud.cards[1].button.onClick.Invoke();
            yield return Wait(1);

            for (int i = 0; i < 14; i++)
            {
                if (crawlers.Count > 0)
                    hud.ShowDamageNumber(crawlers[i % crawlers.Count].position + Vector3.up, Random.Range(12, 90), i % 4 == 3);
                yield return Wait(0.3f);
            }

            for (int i = 1; i < 3; i++) { hud.SetWeapon(i); yield return Wait(0.8f); }
            for (float c = 1; c > 0; c -= 0.05f) { hud.SetCooldown(2, c); yield return Wait(0.05f); }
            hud.SetCooldown(2, 0);
            hud.SetWeapon(0);
            yield return Wait(1);
        }
    }
}
