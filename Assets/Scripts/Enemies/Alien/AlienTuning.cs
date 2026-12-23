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

        public StandoffTuning Spitter => _spitter;

        public BurrowTuning Burrower => _burrower;

        public StalkerTuning Stalker => _stalker;

        public ArmorTuning Carapace => _carapace;

        public MimicTuning Mimic => _mimic;

        public HearingTuning Hollow => _hollow;

        public SporeTuning Sporeling => _sporeling;
    }
}
