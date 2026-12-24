using System.Collections.Generic;
using ALS.Core;

namespace ALS.Game
{
    public sealed class ChapterSaver
    {
        private readonly StorySaveFile _file;
        private readonly string _chapterId;
        private bool _isDue;
        private bool _hasLeft;

        public ChapterSaver(StorySaveFile file, string chapterId, IReadOnlyList<string> checkpointIds)
        {
            _file = file;
            _chapterId = chapterId;
            var save = file.Load(chapterId);
            IsNewGame = save == null;
            Progress = new StoryProgress(save);
            Track = new CheckpointTrack(checkpointIds);
            if (save != null)
            {
                Track.Restore(save.CheckpointId);
            }

            Progress.Completed += id => _isDue |= AutosaveRules.IsMilestone(id);
        }

        public bool IsNewGame { get; }

        public StoryProgress Progress { get; }

        public CheckpointTrack Track { get; }

        public void SaveCheckpoint() => Write(Progress.ToSave(_chapterId, Track.Current));

        public void Autosave() => Write(Progress.ToAutosave(_chapterId, Track.Current));

        public void Tick()
        {
            if (_isDue)
            {
                Autosave();
            }
        }

        public void Finish(string checkpointId) => Write(Progress.ToSave(_chapterId, checkpointId));

        public void Leave(string nextChapter)
        {
            Progress.Inventory.CheckpointMedkits = Progress.Inventory.Medkits;
            Write(StoryCampaign.Advance(Progress, nextChapter));
            _hasLeft = true;
        }

        private void Write(StorySave save)
        {
            _isDue = false;
            if (!_hasLeft)
            {
                _file.Write(save);
            }
        }
    }
}
