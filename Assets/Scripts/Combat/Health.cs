using System;

namespace ALS.Combat
{
    public class Health
    {
        private const float MinVulnerability = 0.1f;
        private const float MaxVulnerability = 5f;

        private IDeathSave _deathSave;
        private IDamageGuard _guard;
        private float _vulnerability = 1f;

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

        public int Shield { get; private set; }

        public bool IsDead => Current <= 0;

        public void SetDeathSave(IDeathSave deathSave)
        {
            _deathSave = deathSave;
        }

        public void SetGuard(IDamageGuard guard)
        {
            _guard = guard;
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

            var hit = _guard == null ? info : _guard.Filter(info);
            Current = Math.Max(0, Current - Absorb(Mitigated(hit.Amount)));
            var isRescued = IsDead && TryRescue();
            Damaged?.Invoke(hit);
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

        public void SetShield(int amount)
        {
            Shield = Math.Max(0, amount);
            Changed?.Invoke(Current, Max);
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

        public void Mirror(int current)
        {
            Current = Math.Clamp(current, 0, Max);
            Changed?.Invoke(Current, Max);
        }

        public void SetVulnerability(float multiplier)
        {
            _vulnerability = Math.Clamp(multiplier, MinVulnerability, MaxVulnerability);
        }

        public void Reset(int newMax)
        {
            Max = newMax;
            Current = newMax;
            Shield = 0;
            _vulnerability = 1f;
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

        private bool TryRescue()
        {
            if (_deathSave == null || !_deathSave.TryRescue(Max, out var rescuedHealth))
            {
                return false;
            }

            Current = rescuedHealth;
            return true;
        }

        private int Absorb(int amount)
        {
            var absorbed = Math.Min(Shield, amount);
            Shield -= absorbed;
            return amount - absorbed;
        }

        private int Mitigated(int amount)
        {
            var scaled = amount * (1f - Armor) * _vulnerability;
            return Armor <= 0f && _vulnerability <= 1f ? amount : Math.Max(1, (int)Math.Round(scaled));
        }
    }
}
