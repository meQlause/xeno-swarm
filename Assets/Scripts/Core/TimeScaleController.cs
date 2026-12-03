using System;

namespace ALS.Core
{
    public class TimeScaleController
    {
        private readonly float[] _requests;

        public TimeScaleController()
        {
            _requests = new float[Enum.GetValues(typeof(TimeScaleSource)).Length];
            Array.Fill(_requests, 1f);
        }

        public event Action<float> Changed;

        public float Current { get; private set; } = 1f;

        public void Request(TimeScaleSource source, float scale)
        {
            _requests[(int)source] = scale;
            Refresh();
        }

        public void Release(TimeScaleSource source)
        {
            _requests[(int)source] = 1f;
            Refresh();
        }

        private void Refresh()
        {
            var lowest = 1f;
            for (var index = 0; index < _requests.Length; index++)
            {
                lowest = Math.Min(lowest, _requests[index]);
            }

            if (Math.Abs(lowest - Current) < float.Epsilon)
            {
                return;
            }

            Current = lowest;
            Changed?.Invoke(lowest);
        }
    }
}
