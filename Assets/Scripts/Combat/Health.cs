using System;

namespace ALS.Combat
{
    public class Health
    {
        private IDeathSave _deathSave;

        public Health(int maxHealth)
        {
            Max = maxHealth;
            Current = maxHealth;
        }

        public event Action<int, int> Changed;

        public event Action<DamageInfo> Damaged;

        public event Action Died;

        public event Action Rescued;

        public int Current { get; private set; }

        public int Max { get; private set; }

        public float Armor { get; private set; }

        public bool IsDead => Current <= 0;

        public void SetDeathSave(IDeathSave deathSave)
        {
            _deathSave = deathSave;
        }

        public void SetArmor(float fraction)
        {
            Armor = Math.Clamp(fraction, 0f, 0.9f);
        }

        public void Damage(DamageInfo info)
        {
            if (IsDead)
            {
                return;
            }

            Current = Math.Max(0, Current - Mitigated(info.Amount));
            var rescuedHealth = 0;
            var isRescued = IsDead && _deathSave != null && _deathSave.TryRescue(Max, out rescuedHealth);
            Current = isRescued ? rescuedHealth : Current;
            Damaged?.Invoke(info);
            Changed?.Invoke(Current, Max);
            if (isRescued)
            {
                Rescued?.Invoke();
            }
            else if (IsDead)
            {
                Died?.Invoke();
            }
        }

        public void Heal(int amount)
        {
            if (IsDead)
            {
                return;
            }

            Current = Math.Min(Max, Current + amount);
            Changed?.Invoke(Current, Max);
        }

        public void Reset(int newMax)
        {
            Max = newMax;
            Current = newMax;
            Changed?.Invoke(Current, Max);
        }

        public void SetMax(int newMax, bool fillDifference)
        {
            var difference = newMax - Max;
            Max = newMax;
            Current = fillDifference && !IsDead ? Current + difference : Current;
            Current = Math.Clamp(Current, IsDead ? 0 : 1, Max);
            Changed?.Invoke(Current, Max);
        }

        private int Mitigated(int amount)
        {
            return Armor <= 0f ? amount : Math.Max(1, (int)Math.Round(amount * (1f - Armor)));
        }
    }
}
