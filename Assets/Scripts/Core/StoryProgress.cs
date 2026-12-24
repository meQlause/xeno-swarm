using System;
using System.Collections.Generic;

namespace ALS.Core
{
    public class StoryProgress
    {
        private readonly HashSet<string> _completed = new HashSet<string>();

        public StoryProgress(StorySave save)
        {
            Inventory = save?.Inventory ?? new StoryInventory();
            Inventory.Medkits = Inventory.CheckpointMedkits;
            UpgradeIdMigration.Apply(Inventory);
            if (save == null)
            {
                return;
            }

            foreach (var id in save.Completed)
            {
                _completed.Add(id);
            }
        }

        public event Action<string> Completed;

        public StoryInventory Inventory { get; }

        public int MedkitsAtSave => Inventory.CheckpointMedkits;

        public bool IsCompleted(string id)
        {
            return _completed.Contains(id);
        }

        public void Complete(string id)
        {
            if (_completed.Add(id))
            {
                Completed?.Invoke(id);
            }
        }

        public void ReopenUnfinished(string begin, string finish)
        {
            if (!_completed.Contains(finish))
            {
                _completed.Remove(begin);
            }
        }

        public StorySave ToSave(string chapterId, string checkpointId)
        {
            Inventory.CheckpointMedkits = Inventory.Medkits;
            return ToAutosave(chapterId, checkpointId);
        }

        public StorySave ToAutosave(string chapterId, string checkpointId)
        {
            return new StorySave(chapterId, checkpointId, _completed, Inventory);
        }
    }
}
