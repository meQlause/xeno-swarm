using UnityEngine;

namespace ALS.Map
{
    [CreateAssetMenu(menuName = "ALS/Breakable", fileName = "Breakable")]
    public class BreakableData : ScriptableObject
    {
        [SerializeField]
        [Min(1)]
        private int _health = 20;

        [SerializeField]
        private BreakKind _kind;

        [SerializeField]
        private ParticleSystem _debrisPrefab;

        [SerializeField]
        private DropTable _drops;

        [SerializeField]
        [Min(1)]
        private int _poolSize = 6;

        public int Health => _health;

        public BreakKind Kind => _kind;

        public ParticleSystem DebrisPrefab => _debrisPrefab;

        public DropTable Drops => _drops;

        public int PoolSize => _poolSize;
    }
}
