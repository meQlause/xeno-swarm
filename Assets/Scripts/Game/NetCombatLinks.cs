using ALS.Net;
using ALS.Player;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class NetCombatLinks : MonoBehaviour
    {
        [SerializeField]
        private NetFireChannel _fire;

        [SerializeField]
        private NetHitRelay _hits;

        [SerializeField]
        private NetTeamRelay _team;

        [SerializeField]
        private WeaponData _weaponData;

        [SerializeField]
        private ShotLimits _shotLimits;

        [SerializeField]
        private TeammateShotFx _teammateFx;

        [SerializeField]
        private WeaponMount _sceneWeapon;

        [SerializeField]
        private DodgeData _dodgeData;

        public NetFireChannel Fire => _fire;

        public NetHitRelay Hits => _hits;

        public NetTeamRelay Team => _team;

        public DodgeData DodgeData => _dodgeData;

        public WeaponData WeaponData => _weaponData;

        public ShotLimits ShotLimits => _shotLimits;

        public TeammateShotFx TeammateFx => _teammateFx;

        public WeaponMount SceneWeapon => _sceneWeapon;
    }
}
