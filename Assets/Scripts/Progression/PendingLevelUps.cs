namespace ALS.Progression
{
    public class PendingLevelUps
    {
        private int _waiting;

        public bool IsOpen { get; private set; }

        public void Add()
        {
            _waiting++;
        }

        public bool TryOpen()
        {
            if (IsOpen || _waiting == 0)
            {
                return false;
            }

            _waiting--;
            IsOpen = true;
            return true;
        }

        public void Close()
        {
            IsOpen = false;
        }
    }
}
