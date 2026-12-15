using System;

namespace ALS.Game
{
    public class SessionStats
    {
        public int Wave { get; private set; }

        public int Kills { get; private set; }

        public float Seconds { get; private set; }

        public void Load(int wave, int kills, float seconds)
        {
            Wave = wave;
            Kills = kills;
            Seconds = seconds;
        }

        public void Reset() => Load(0, 0, 0f);

        public void StartWave(int wave)
        {
            Wave = wave;
        }

        public void AddKill()
        {
            Kills++;
        }

        public void Tick(float deltaTime)
        {
            Seconds += deltaTime;
        }

        public int BestWave(int savedBest)
        {
            return Math.Max(savedBest, Wave);
        }
    }
}
