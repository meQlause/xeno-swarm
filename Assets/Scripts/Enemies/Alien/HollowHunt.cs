using System;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class HollowHunt
    {
        private readonly HearingTuning _tuning;
        private float _timer;

        public HollowHunt(HearingTuning tuning)
        {
            _tuning = tuning;
        }

        public event Action Shrieked;

        public HollowMood Mood { get; private set; }

        public Vector3 Goal { get; private set; }

        public void Reset() => Enter(HollowMood.Patrol);

        public void Touch(Vector3 target)
        {
            Goal = target;
            StartHunt();
        }

        public void Tick(float deltaTime, bool hasHeard, Vector3 noise)
        {
            _timer += deltaTime;
            if (hasHeard)
            {
                Goal = noise;
                React();
            }
            else
            {
                Settle();
            }
        }

        private void React()
        {
            if (Mood == HollowMood.Patrol)
            {
                Enter(HollowMood.Alerted);
            }
            else if (Mood != HollowMood.Alerted || _timer >= _tuning.AlertSeconds)
            {
                StartHunt();
            }
        }

        private void Settle()
        {
            switch (Mood)
            {
                case HollowMood.Alerted when _timer >= _tuning.AlertSeconds:
                    Enter(HollowMood.Investigate);
                    break;
                case HollowMood.Investigate when _timer >= _tuning.InvestigateSeconds:
                case HollowMood.Hunt when _timer >= _tuning.SilenceSeconds:
                    Enter(HollowMood.Search);
                    break;
                case HollowMood.Search when _timer >= _tuning.SearchSeconds:
                    Enter(HollowMood.Patrol);
                    break;
            }
        }

        private void StartHunt()
        {
            var isNew = Mood != HollowMood.Hunt;
            Enter(HollowMood.Hunt);
            if (isNew)
            {
                Shrieked?.Invoke();
            }
        }

        private void Enter(HollowMood mood)
        {
            Mood = mood;
            _timer = 0f;
        }
    }
}
