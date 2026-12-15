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
        private ActionButton _dodge;

        [SerializeField]
        private ActionButton _jump;

        [SerializeField]
        private OverheatLabel _overheat;

        [SerializeField]
        private TeamNoteView _teamNote;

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

        public ActionButton Dodge => _dodge;

        public ActionButton Jump => _jump;

        public OverheatLabel Overheat => _overheat;

        public TeamNoteView TeamNote => _teamNote;
    }
}
