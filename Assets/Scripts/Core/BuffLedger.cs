using System;

namespace ALS.Core
{
    public class BuffLedger
    {
        private readonly float[] _remaining = new float[Enum.GetValues(typeof(BuffKind)).Length];

        public event Action<BuffKind, bool> Changed;

        public static bool TryFrom(ItemKind item, out BuffKind buff)
        {
            buff = BuffKind.Overdrive;
            switch (item)
            {
                case ItemKind.Overdrive:
                    return true;
                case ItemKind.Shield:
                    buff = BuffKind.Shield;
                    return true;
                case ItemKind.Piercing:
                    buff = BuffKind.Piercing;
                    return true;
                default:
                    return false;
            }
        }

        public bool IsActive(BuffKind kind)
        {
            return _remaining[(int)kind] > 0f;
        }

        public float Remaining(BuffKind kind)
        {
            return _remaining[(int)kind];
        }

        public void Activate(BuffKind kind, float seconds)
        {
            var wasActive = IsActive(kind);
            _remaining[(int)kind] = Math.Max(0f, seconds);
            if (!wasActive && IsActive(kind))
            {
                Changed?.Invoke(kind, true);
            }
        }

        public void Tick(float deltaTime)
        {
            for (var index = 0; index < _remaining.Length; index++)
            {
                if (_remaining[index] <= 0f)
                {
                    continue;
                }

                _remaining[index] = Math.Max(0f, _remaining[index] - deltaTime);
                if (_remaining[index] <= 0f)
                {
                    Changed?.Invoke((BuffKind)index, false);
                }
            }
        }

        public void Clear()
        {
            for (var index = 0; index < _remaining.Length; index++)
            {
                _remaining[index] = 0f;
                Changed?.Invoke((BuffKind)index, false);
            }
        }
    }
}
