using System;
using System.Collections.Generic;
using ALS.Core;

namespace ALS.Enemies
{
    public static class WaveComposition
    {
        private const float BaseBudget = 10f;
        private const float BudgetGrowth = 8f;
        private const float BossBudgetScale = 0.5f;
        private const float MinCost = 0.7f;
        private const float DefaultSpitterCap = 0.25f;
        private const float AcidBarrageSpitterCap = 0.30f;
        private const float ThemeBoost = 2.5f;
        private const int BossInterval = 5;
        private const int BossCount = 6;
        private const int ThemeInterval = 3;
        private const int ThemeCount = 3;
        private const int MaxMimics = 2;
        private const string SwarmRushTag = "SWARM RUSH";
        private const string AcidBarrageTag = "ACID BARRAGE";
        private const string ArmoredPushTag = "ARMORED PUSH";

        private static readonly (StoryEnemyKind Kind, int MinWave, float Cost, float Weight)[] _archetypes =
        {
            (StoryEnemyKind.Crawler, 1, 1.0f, 1.2f),
            (StoryEnemyKind.Sporeling, 1, 0.7f, 1.0f),
            (StoryEnemyKind.Spitter, 3, 1.8f, 0.9f),
            (StoryEnemyKind.Burrower, 3, 1.5f, 1.0f),
            (StoryEnemyKind.Carapace, 6, 3.0f, 0.8f),
            (StoryEnemyKind.Stalker, 6, 2.0f, 1.0f),
            (StoryEnemyKind.Hollow, 8, 2.5f, 0.9f),
            (StoryEnemyKind.Mimic, 8, 4.5f, 0.5f),
        };

        public static int BossIndexForWave(int wave) =>
            wave < BossInterval ? 0 : ((wave / BossInterval) - 1) % BossCount;

        public static string PlanWave(int wave, IRandomSource random, List<StoryEnemyKind> output)
        {
            if (output == null)
            {
                return string.Empty;
            }

            output.Clear();
            var safeWave = wave < 1 ? 1 : wave;
            var theme = ThemeForWave(safeWave);
            var state = new RollState(safeWave, theme, BudgetForWave(safeWave));
            while (state.Remaining >= MinCost)
            {
                var entry = _archetypes[PickIndex(state, random)];
                output.Add(entry.Kind);
                state.Record(entry.Kind, entry.Cost);
            }

            Shuffle(output, random);
            return theme;
        }

        private static float BudgetForWave(int wave) =>
            (BaseBudget + (wave * BudgetGrowth)) * (wave % BossInterval == 0 ? BossBudgetScale : 1f);

        private static string ThemeForWave(int wave)
        {
            if (wave % BossInterval == 0)
            {
                return string.Empty;
            }

            var nonBossOrdinal = wave - (wave / BossInterval);
            if (nonBossOrdinal <= 0 || nonBossOrdinal % ThemeInterval != 0)
            {
                return string.Empty;
            }

            return (((nonBossOrdinal / ThemeInterval) - 1) % ThemeCount) switch
            {
                0 => SwarmRushTag,
                1 => AcidBarrageTag,
                _ => ArmoredPushTag,
            };
        }

        private static int PickIndex(RollState state, IRandomSource random)
        {
            var totalWeight = 0f;
            for (var index = 0; index < _archetypes.Length; index++)
            {
                totalWeight += CandidateWeight(index, state);
            }

            var target = NextRoll(random) * totalWeight;
            var cursor = 0f;
            for (var index = 0; index < _archetypes.Length; index++)
            {
                var weight = CandidateWeight(index, state);
                if (weight <= 0f)
                {
                    continue;
                }

                cursor += weight;
                if (target <= cursor)
                {
                    return index;
                }
            }

            return 1;
        }

        private static float CandidateWeight(int index, RollState state)
        {
            var entry = _archetypes[index];
            if (state.Wave < entry.MinWave || entry.Cost > state.Remaining)
            {
                return 0f;
            }

            if (entry.Kind == StoryEnemyKind.Mimic && state.Mimics >= MaxMimics)
            {
                return 0f;
            }

            if (entry.Kind == StoryEnemyKind.Spitter && !state.CanAddSpitter())
            {
                return 0f;
            }

            return entry.Weight * ThemeMultiplier(entry.Kind, state.Theme);
        }

        private static float ThemeMultiplier(StoryEnemyKind kind, string theme) =>
            (theme, kind) switch
            {
                (SwarmRushTag, StoryEnemyKind.Sporeling or StoryEnemyKind.Stalker) => ThemeBoost,
                (AcidBarrageTag, StoryEnemyKind.Spitter) => ThemeBoost,
                (ArmoredPushTag, StoryEnemyKind.Carapace or StoryEnemyKind.Hollow) => ThemeBoost,
                _ => 1f,
            };

        private static void Shuffle(List<StoryEnemyKind> output, IRandomSource random)
        {
            for (var index = output.Count - 1; index > 0; index--)
            {
                var swapIndex = Math.Min(index, (int)(NextRoll(random) * (index + 1)));
                (output[index], output[swapIndex]) = (output[swapIndex], output[index]);
            }
        }

        private static float NextRoll(IRandomSource random) =>
            random == null ? 0.5f : Math.Min(0.999999f, Math.Max(0f, random.NextValue()));

        private struct RollState
        {
            private readonly float _spitterCap;
            private int _spitters;
            private int _count;

            public RollState(int wave, string theme, float remaining)
            {
                Wave = wave;
                Theme = theme;
                Remaining = remaining;
                _spitterCap = theme == AcidBarrageTag ? AcidBarrageSpitterCap : DefaultSpitterCap;
                _spitters = 0;
                Mimics = 0;
                _count = 0;
            }

            public int Wave { get; }
            public string Theme { get; }
            public float Remaining { get; private set; }
            public int Mimics { get; private set; }

            public bool CanAddSpitter() => _spitters + 1 <= (int)Math.Floor((_count + 1) * _spitterCap);

            public void Record(StoryEnemyKind kind, float cost)
            {
                Remaining -= cost;
                _count++;
                _spitters += kind == StoryEnemyKind.Spitter ? 1 : 0;
                Mimics += kind == StoryEnemyKind.Mimic ? 1 : 0;
            }
        }
    }
}
