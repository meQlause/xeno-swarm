using System.Collections;
using System.Collections.Generic;
using ALS.UI;
using UnityEngine;

namespace ALS.Dev
{
    public class UIDemo : MonoBehaviour
    {
        private readonly List<Transform> _crawlers = new List<Transform>();

        [SerializeField]
        private HealthBar _health;

        [SerializeField]
        private DamageFlash _flash;

        [SerializeField]
        private ExperienceBar _experience;

        [SerializeField]
        private WaveLabel _wave;

        [SerializeField]
        private BossBar _boss;

        [SerializeField]
        private BannerView _banner;

        [SerializeField]
        private LevelUpPanel _levelUp;

        [SerializeField]
        private WeaponBar _weapons;

        [SerializeField]
        private DamageNumbers _damageNumbers;

        [SerializeField]
        private PauseMenu _pause;

        [SerializeField]
        private GameOverScreen _gameOver;

        [SerializeField]
        private Sprite[] _icons;

        private static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        private IEnumerator Start()
        {
            FindCrawlers();
            LogEvents();
            _wave.SetWave(7);
            _experience.SetExperience(0.6f, 12);
            _health.SetHealth(200, 200);
            _weapons.SetLocked(3, true);
            _weapons.Select(0);
            yield return Wait(1);
            while (true)
            {
                yield return RunHealth();
                yield return RunExperience();
                yield return RunWave();
                yield return RunBoss();
                yield return RunLevelUp();
                yield return RunDamageNumbers();
                yield return RunWeapons();
                yield return RunMenus();
            }
        }

        private void FindCrawlers()
        {
            foreach (var animator in FindObjectsByType<Animator>())
            {
                if (animator.name.Contains("Crawler"))
                {
                    _crawlers.Add(animator.transform);
                }
            }
        }

        private void LogEvents()
        {
            _weapons.Selected += index => Debug.Log("weapon " + index);
            _pause.Resumed += () => Debug.Log("resume");
            _pause.RestartRequested += () => Debug.Log("restart");
            _pause.QuitRequested += () => Debug.Log("quit");
            _gameOver.RetryRequested += () => Debug.Log("retry");
        }

        private IEnumerator RunHealth()
        {
            foreach (int hp in new[] { 144, 110, 70, 45 })
            {
                _health.SetHealth(hp, 200);
                yield return Wait(0.9f);
            }

            yield return Wait(2.5f);
            _health.SetHealth(200, 200);
            _flash.Play();
        }

        private IEnumerator RunExperience()
        {
            for (int step = 6; step <= 10; step++)
            {
                _experience.SetExperience(step / 10f, 12);
                yield return Wait(0.3f);
            }

            _experience.SetExperience(0, 13);
        }

        private IEnumerator RunWave()
        {
            _wave.SetWave(8);
            _banner.Show("WAVE 8");
            yield return Wait(3);
            _banner.Show("BOSS INCOMING");
            yield return Wait(1.5f);
        }

        private IEnumerator RunBoss()
        {
            _boss.Show("BROOD TITAN");
            for (float ratio = 1; ratio > 0.35f; ratio -= 0.13f)
            {
                _boss.SetHealth(ratio);
                yield return Wait(0.6f);
            }

            yield return Wait(1);
            _boss.Hide();
        }

        private IEnumerator RunLevelUp()
        {
            _levelUp.Show(CreateCards(), index => Debug.Log("picked " + index));
            yield return Wait(4);
            _levelUp.Pick(1);
            yield return Wait(1);
        }

        private CardData[] CreateCards()
        {
            return new[]
            {
                new CardData("Sharp Rounds", "+15% bullet damage", _icons[0], Rarity.Common),
                new CardData("Triple Tap", "Fire 3 bullets per shot in a spread", _icons[1], Rarity.Epic),
                new CardData("Blast Radius", "Bullets explode on impact for area damage", _icons[2], Rarity.Legendary),
            };
        }

        private IEnumerator RunDamageNumbers()
        {
            for (int index = 0; index < 14; index++)
            {
                if (_crawlers.Count > 0)
                {
                    var target = _crawlers[index % _crawlers.Count];
                    _damageNumbers.Show(target.position + Vector3.up, Random.Range(12, 90), index % 4 == 3);
                }

                yield return Wait(0.3f);
            }
        }

        private IEnumerator RunWeapons()
        {
            for (int slot = 1; slot < 3; slot++)
            {
                _weapons.Select(slot);
                yield return Wait(0.8f);
            }

            for (float remaining = 1; remaining > 0; remaining -= 0.05f)
            {
                _weapons.SetCooldown(2, remaining);
                yield return Wait(0.05f);
            }

            _weapons.SetCooldown(2, 0);
            _weapons.Select(0);
        }

        private IEnumerator RunMenus()
        {
            _pause.Show();
            yield return Wait(1.5f);
            _pause.Hide();
            _gameOver.Show(8, 142, 312);
            yield return Wait(2);
            _gameOver.Hide();
        }
    }
}
