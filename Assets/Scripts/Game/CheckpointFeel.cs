using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Checkpoint Feel", fileName = "CheckpointFeel")]
    public class CheckpointFeel : ScriptableObject
    {
        [SerializeField]
        private string _savedText = "CHECKPOINT SAVED";

        [SerializeField]
        private string _halfwayText = "HALFWAY, SAVED";

        [SerializeField]
        private Color _waitingColor = new Color(1f, 0.62f, 0.2f);

        [SerializeField]
        private Color _savedColor = new Color(0.25f, 1f, 0.75f);

        [SerializeField]
        [Min(0f)]
        private float _lampHeight = 4.2f;

        [SerializeField]
        [Min(0f)]
        private float _lampRange = 16f;

        [SerializeField]
        [Min(0f)]
        private float _waitingIntensity = 9f;

        [SerializeField]
        [Min(0f)]
        private float _dimIntensity = 4f;

        [SerializeField]
        [Min(0f)]
        private float _flashIntensity = 30f;

        [SerializeField]
        [Min(0.1f)]
        private float _breathSeconds = 1.4f;

        [SerializeField]
        [Min(0.1f)]
        private float _flashSeconds = 0.35f;

        public string SavedText => _savedText;

        public string HalfwayText => _halfwayText;

        public Color WaitingColor => _waitingColor;

        public Color SavedColor => _savedColor;

        public float LampHeight => _lampHeight;

        public float LampRange => _lampRange;

        public float WaitingIntensity => _waitingIntensity;

        public float DimIntensity => _dimIntensity;

        public float FlashIntensity => _flashIntensity;

        public float BreathSeconds => _breathSeconds;

        public float FlashSeconds => _flashSeconds;
    }
}
