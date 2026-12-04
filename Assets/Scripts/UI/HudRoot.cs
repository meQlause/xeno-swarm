using UnityEngine;

namespace ALS.UI
{
    public class HudRoot : MonoBehaviour
    {
        [SerializeField]
        private HealthBar _health;

        [SerializeField]
        private WaveLabel _wave;

        [SerializeField]
        private BannerView _banner;

        [SerializeField]
        private WeaponBar _weapons;

        [SerializeField]
        private DamageNumbers _damageNumbers;

        [SerializeField]
        private PauseButton _pauseButton;

        [SerializeField]
        private PauseMenu _pauseMenu;

        [SerializeField]
        private GameOverScreen _gameOver;

        [SerializeField]
        private ExperienceBar _experience;

        [SerializeField]
        private LevelUpPanel _levelUp;

        [SerializeField]
        private BossBar _boss;

        [SerializeField]
        private DodgeButton _dodge;

        [SerializeField]
        private OverheatLabel _overheat;

        public HealthBar Health => _health;

        public WaveLabel Wave => _wave;

        public BannerView Banner => _banner;

        public WeaponBar Weapons => _weapons;

        public DamageNumbers DamageNumbers => _damageNumbers;

        public PauseButton PauseButton => _pauseButton;

        public PauseMenu PauseMenu => _pauseMenu;

        public GameOverScreen GameOver => _gameOver;

        public ExperienceBar Experience => _experience;

        public LevelUpPanel LevelUp => _levelUp;

        public BossBar Boss => _boss;

        public DodgeButton Dodge => _dodge;

        public OverheatLabel Overheat => _overheat;
    }
}
