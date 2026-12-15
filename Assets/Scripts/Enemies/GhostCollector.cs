using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public class GhostCollector
    {
        private const int BossId = 0;
        private readonly BurrowSpawner _burrows;
        private readonly BossSpawner _bosses;

        public GhostCollector(BurrowSpawner burrows, BossSpawner bosses)
        {
            _burrows = burrows;
            _bosses = bosses;
        }

        public int Collect(GhostFrame[] buffer)
        {
            var count = 0;
            var live = _burrows.Live;
            for (var index = 0; index < live.Count && count < buffer.Length - 1; index++)
            {
                var crawler = live[index];
                var body = crawler.transform;
                var tag = new GhostTag(GhostKind.Crawler, crawler.GhostState, (int)crawler.Kind);
                var frame = new GhostFrame(crawler.EnemyId, tag, body.position, body.eulerAngles.y);
                buffer[count++] = frame;
            }

            return AddBoss(buffer, count);
        }

        private int AddBoss(GhostFrame[] buffer, int count)
        {
            var boss = _bosses.Active;
            if (boss == null || !boss.gameObject.activeSelf)
            {
                return count;
            }

            var state = boss.Health.IsDead ? GhostState.Dying : GhostState.Moving;
            var body = boss.transform;
            var tag = new GhostTag(GhostKind.Boss, state, (int)boss.Attack);
            buffer[count] = new GhostFrame(BossId, tag, body.position, body.eulerAngles.y);
            return count + 1;
        }
    }
}
