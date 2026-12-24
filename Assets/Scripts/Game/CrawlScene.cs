using System;
using System.Collections;

namespace ALS.Game
{
    public static class CrawlScene
    {
        private const float MidwayShare = 0.2f;

        public static IEnumerator Play(
            CutsceneStage stage,
            CutsceneCamera camera,
            CutsceneData data,
            Func<bool> isSkipped
        )
        {
            stage.BeginCrawl(data.CrawlOffset, data.Crawl);
            var midway = stage.Actor.position - (data.CrawlOffset * MidwayShare);
            camera.Frame(midway, data.CloseUp);
            while (stage.IsCrawling && !isSkipped())
            {
                yield return null;
            }

            stage.EndCrawl();
        }
    }
}
