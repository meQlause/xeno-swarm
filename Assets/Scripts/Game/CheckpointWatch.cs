using System;
using UnityEngine;

namespace ALS.Game
{
    public sealed class CheckpointWatch
    {
        private readonly Checkpoint[] _checkpoints;
        private readonly ChapterSaver _saver;
        private readonly CheckpointSignals _signals;

        public CheckpointWatch(Checkpoint[] checkpoints, ChapterSaver saver, CheckpointSignals signals)
        {
            _checkpoints = checkpoints;
            _saver = saver;
            _signals = signals;
            _signals.Light(checkpoints, saver.Track);
            foreach (var checkpoint in checkpoints)
            {
                checkpoint.Reached += OnReached;
            }
        }

        public event Action Reached;

        public void Tick(Vector3 position)
        {
            foreach (var checkpoint in _checkpoints)
            {
                checkpoint.Tick(position);
            }
        }

        private void OnReached(Checkpoint checkpoint)
        {
            if (!_saver.Track.TryReach(checkpoint.CheckpointId))
            {
                return;
            }

            _signals.Announce(checkpoint);
            _saver.SaveCheckpoint();
            Reached?.Invoke();
        }
    }
}
