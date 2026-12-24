using ALS.Combat;
using ALS.UI;

namespace ALS.Game
{
    public class StoryShieldHud
    {
        private readonly ShieldBarView _view;
        private readonly Health _health;

        public StoryShieldHud(ShieldBarView view, Health health)
        {
            _view = view;
            _health = health;
        }

        public void Bind()
        {
            _health.Changed += OnHealthChanged;
            OnHealthChanged(_health.Current, _health.Max);
        }

        public void Release()
        {
            _health.Changed -= OnHealthChanged;
        }

        private void OnHealthChanged(int current, int max)
        {
            _view.Set(_health.Shield, max);
        }
    }
}
