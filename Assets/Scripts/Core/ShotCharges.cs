namespace ALS.Core
{
    public class ShotCharges
    {
        private int _remaining;

        public bool HasCharges => _remaining > 0;

        public void Grant(int count)
        {
            _remaining = count;
        }

        public void Consume()
        {
            if (_remaining > 0)
            {
                _remaining--;
            }
        }
    }
}
