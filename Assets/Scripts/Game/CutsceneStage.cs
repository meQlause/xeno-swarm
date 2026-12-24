using ALS.Combat;
using ALS.Core;
using ALS.Player;
using UnityEngine;

namespace ALS.Game
{
    public sealed class CutsceneStage
    {
        private readonly PlayerController _player;
        private readonly HealthComponent _health;
        private readonly HudCurtain _curtain;
        private CrawlOut _crawl;

        public CutsceneStage(GameObject player, Canvas hud)
        {
            _player = player.GetComponent<PlayerController>();
            _health = player.GetComponent<HealthComponent>();
            _curtain = new HudCurtain(hud);
        }

        public Transform Actor => _player.transform;

        public bool IsCrawling => _crawl != null && _crawl.IsCrawling;

        public void BeginCrawl(Vector3 offset, CrawlTiming timing)
        {
            _crawl = _player.gameObject.AddComponent<CrawlOut>();
            _crawl.Begin(_player.transform.position + offset, timing);
        }

        public void EndCrawl() => _crawl.Finish();

        public void Hold() => SetHeld(true);

        public void Face(Vector3 point) => _player.Face(point);

        public void Free() => SetHeld(false);

        public void Protect(float seconds) => _health.GrantInvulnerability(seconds);

        private void SetHeld(bool isHeld)
        {
            _player.IsLocked = isHeld;
            _curtain.Set(isHeld);
        }
    }
}
