namespace ALS.Map
{
    public class PowerSwitch
    {
        private readonly int _hitsRequired;
        private int _hits;

        public PowerSwitch(int hitsRequired)
        {
            _hitsRequired = hitsRequired;
        }

        public bool IsPowered => _hits >= _hitsRequired;

        public bool Hit()
        {
            if (IsPowered)
            {
                return false;
            }

            _hits++;
            return IsPowered;
        }
    }
}
