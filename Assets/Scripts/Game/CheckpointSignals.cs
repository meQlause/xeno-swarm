using System.Collections.Generic;
using ALS.Core;
using ALS.UI;

namespace ALS.Game
{
    public sealed class CheckpointSignals
    {
        private readonly Dictionary<Checkpoint, CheckpointLamp> _lamps = new Dictionary<Checkpoint, CheckpointLamp>();
        private readonly CheckpointFeel _feel;
        private readonly BannerView _banner;

        public CheckpointSignals(CheckpointFeel feel, BannerView banner)
        {
            _feel = feel;
            _banner = banner;
        }

        public void Light(Checkpoint[] checkpoints, CheckpointTrack track)
        {
            foreach (var checkpoint in checkpoints)
            {
                var isReached = track.IsReached(checkpoint.CheckpointId);
                _lamps[checkpoint] = CheckpointLamp.Create(checkpoint.transform, _feel, isReached);
            }
        }

        public void Announce(Checkpoint checkpoint)
        {
            _lamps[checkpoint].Flash();
            _banner.Show(_feel.SavedText);
        }

        public void AnnounceHalfway() => _banner.Show(_feel.HalfwayText);
    }
}
