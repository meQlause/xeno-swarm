using ALS.Combat;
using ALS.UI;

namespace ALS.Game
{
    public class StoryVitalsHud
    {
        private readonly StoryVitalsView _view;
        private readonly Health _health;

        public StoryVitalsHud(StoryVitalsView view, Health health)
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
            _view.SetVitals(current, max, _health.Shield);
        }
    }
}
