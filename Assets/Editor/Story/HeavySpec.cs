using ALS.Weapons;

namespace ALS.Editor
{
    public class HeavySpec
    {
        public string WeaponId { get; set; }

        public string Title { get; set; }

        public FireStyle Style { get; set; }

        public WeaponCategory Category { get; set; }

        public (string Path, float Value)[] Weapon { get; set; }

        public (string Path, float Value)[] Bolt { get; set; }

        public SignatureMod Signature { get; set; }

        public string SignatureTitle { get; set; }

        public string SignatureText { get; set; }

        public int[] TrackCosts { get; set; }
    }
}
