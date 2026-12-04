using System.Collections.Generic;

namespace ALS.Core
{
    public class StoryProgress
    {
        private readonly HashSet<string> _completed = new HashSet<string>();

        public StoryProgress(StorySave save)
        {
            Inventory = save?.Inventory ?? new StoryInventory();
            MedkitsAtSave = Inventory.Medkits;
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

        public StoryInventory Inventory { get; }

        public int MedkitsAtSave { get; private set; }

        public bool IsCompleted(string id)
        {
            return _completed.Contains(id);
        }

        public void Complete(string id)
        {
            _completed.Add(id);
        }

        public StorySave ToSave(string chapterId, string checkpointId)
        {
            MedkitsAtSave = Inventory.Medkits;
            return new StorySave(chapterId, checkpointId, _completed, Inventory);
        }
    }
}
