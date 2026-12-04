using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class StoryInventory
    {
        [SerializeField]
        private int _scrap;

        [SerializeField]
        private int _ember;

        [SerializeField]
        private List<string> _skills = new List<string>();

        [SerializeField]
        private List<string> _upgrades = new List<string>();

        [SerializeField]
        private ActiveKind _activeSkill;

        [SerializeField]
        private int _medkits;

        [SerializeField]
        private List<string> _weapons = new List<string>();

        [SerializeField]
        private string _heavyId;

        [SerializeField]
        private int _heavyMagazine;

        [SerializeField]
        private int _heavyReserve;

        public int Medkits
        {
            get => _medkits;
            set => _medkits = value;
        }

        public ActiveKind ActiveSkill
        {
            get => _activeSkill;
            set => _activeSkill = value;
        }

        public int Scrap
        {
            get => _scrap;
            set => _scrap = value;
        }

        public int Ember
        {
            get => _ember;
            set => _ember = value;
        }

        public string HeavyId
        {
            get => _heavyId ?? string.Empty;
            set => _heavyId = value;
        }

        public int HeavyMagazine
        {
            get => _heavyMagazine;
            set => _heavyMagazine = value;
        }

        public int HeavyReserve
        {
            get => _heavyReserve;
            set => _heavyReserve = value;
        }

        public List<string> Skills => _skills ??= new List<string>();

        public List<string> Upgrades => _upgrades ??= new List<string>();

        public List<string> Weapons => _weapons ??= new List<string>();

        public bool OwnsWeapon(string weaponId)
        {
            return weaponId == WeaponIds.Pistol || Weapons.Contains(weaponId);
        }

        public void AddWeapon(string weaponId)
        {
            if (!OwnsWeapon(weaponId))
            {
                Weapons.Add(weaponId);
            }
        }
    }
}
