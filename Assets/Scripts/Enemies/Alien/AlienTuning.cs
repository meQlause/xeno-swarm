using System;
using UnityEngine;

namespace ALS.Enemies
{
    [Serializable]
    public sealed class AlienTuning
    {
        [SerializeField]
        private StandoffTuning _spitter = new StandoffTuning();

        [SerializeField]
        private BurrowTuning _burrower = new BurrowTuning();

        [SerializeField]
        private StalkerTuning _stalker = new StalkerTuning();

        [SerializeField]
        private ArmorTuning _carapace = new ArmorTuning();

        [SerializeField]
        private MimicTuning _mimic = new MimicTuning();

        [SerializeField]
        private HearingTuning _hollow = new HearingTuning();

        [SerializeField]
        private SporeTuning _sporeling = new SporeTuning();

        [SerializeField]
        private StrikeLook[] _strikes = Array.Empty<StrikeLook>();

        public StandoffTuning Spitter => _spitter;

        public BurrowTuning Burrower => _burrower;

        public StalkerTuning Stalker => _stalker;

        public ArmorTuning Carapace => _carapace;

        public MimicTuning Mimic => _mimic;

        public HearingTuning Hollow => _hollow;

        public SporeTuning Sporeling => _sporeling;

        public float WindUpOf(StoryEnemyKind kind, float standardSeconds)
        {
            return kind switch
            {
                StoryEnemyKind.Stalker => _stalker.Lunge.WindUpSeconds,
                StoryEnemyKind.Mimic => _mimic.Lunge.WindUpSeconds,
                _ => standardSeconds,
            };
        }

        public StrikeLook StrikeOf(StoryEnemyKind kind) =>
            (int)kind < _strikes.Length ? _strikes[(int)kind] : null;
    }
}
