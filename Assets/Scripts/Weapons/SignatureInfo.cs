using System;
using UnityEngine;

namespace ALS.Weapons
{
    [Serializable]
    public class SignatureInfo
    {
        [SerializeField]
        private SignatureMod _mod;

        [SerializeField]
        private string _title;

        [SerializeField]
        [TextArea]
        private string _description;

        public SignatureMod Mod => _mod;

        public string Title => _title;

        public string Description => _description;
    }
}
