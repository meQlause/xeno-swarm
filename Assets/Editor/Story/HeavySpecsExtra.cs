using ALS.Weapons;

namespace ALS.Editor
{
    public static class HeavySpecsExtra
    {
        public static readonly HeavySpec[] All =
        {
            new HeavySpec
            {
                WeaponId = "arcgun",
                Title = "Arc Gun",
                Style = FireStyle.Arc,
                Category = WeaponCategory.Exotic,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 2.5f),
                    ("_magazineSize", 20f),
                    ("_maxReserve", 80f),
                    ("_reloadSeconds", 2f),
                    ("_scrapPrice", 450f),
                    ("_refillPrice", 80f),
                    ("_special._chainTargets", 3f),
                    ("_special._chainRange", 12f),
                },
                Bolt = new (string, float)[] { ("_damage", 28f), ("_range", 16f), ("_critChance", 0.1f) },
                Signature = SignatureMod.OverloadChain,
                SignatureTitle = "Overload Chain",
                SignatureText = "Arcs stun targets briefly and leap one extra hop.",
                TrackCosts = new[] { 55, 110, 185 },
            },
            new HeavySpec
            {
                WeaponId = "cryo",
                Title = "Cryo Blaster",
                Style = FireStyle.Cone,
                Category = WeaponCategory.CloseQuarters,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 10f),
                    ("_magazineSize", 80f),
                    ("_maxReserve", 240f),
                    ("_reloadSeconds", 2.4f),
                    ("_coneRange", 6.5f),
                    ("_coneHalfAngle", 22f),
                    ("_burnDamagePerTick", 0f),
                    ("_scrapPrice", 500f),
                    ("_refillPrice", 80f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 6f),
                    ("_critChance", 0f),
                    ("_alwaysStagger", 1f),
                    ("_staggerDistance", 0f),
                    ("_staggerSlowScale", 0.45f),
                    ("_staggerSeconds", 2.5f),
                },
                Signature = SignatureMod.DeepFreeze,
                SignatureTitle = "Deep Freeze",
                SignatureText = "Chilled enemies slow further and shatter under heavy hits.",
                TrackCosts = new[] { 60, 120, 200 },
            },
            new HeavySpec
            {
                WeaponId = "sawlauncher",
                Title = "Saw Launcher",
                Style = FireStyle.Saw,
                Category = WeaponCategory.Precision,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 1.8f),
                    ("_magazineSize", 8f),
                    ("_maxReserve", 32f),
                    ("_reloadSeconds", 2.2f),
                    ("_scrapPrice", 600f),
                    ("_refillPrice", 90f),
                    ("_special._ricochetBounces", 3f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 36f),
                    ("_boltSpeed", 26f),
                    ("_range", 36f),
                    ("_boltRadius", 0.28f),
                    ("_critChance", 0.15f),
                },
                Signature = SignatureMod.SerratedBounce,
                SignatureTitle = "Serrated Bounce",
                SignatureText = "Saw blades gain bonus damage on each ricochet.",
                TrackCosts = new[] { 70, 140, 240 },
            },
            new HeavySpec
            {
                WeaponId = "minigun",
                Title = "Minigun",
                Style = FireStyle.Volley,
                Category = WeaponCategory.Automatic,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 18f),
                    ("_magazineSize", 120f),
                    ("_maxReserve", 480f),
                    ("_reloadSeconds", 3.2f),
                    ("_scrapPrice", 650f),
                    ("_refillPrice", 110f),
                    ("_special._spinUpSeconds", 1.2f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 10f),
                    ("_boltSpeed", 60f),
                    ("_range", 22f),
                    ("_spreadDegrees", 4.5f),
                },
                Signature = SignatureMod.DepletedRounds,
                SignatureTitle = "Depleted Rounds",
                SignatureText = "Sustained fire ramps armor penetration and stagger.",
                TrackCosts = new[] { 75, 150, 250 },
            },
        };

        public static HeavySpec[] Combined()
        {
            var baseSpecs = HeavySpecs.All;
            var deploySpecs = HeavySpecsDeploy.All;
            var result = new HeavySpec[baseSpecs.Length + All.Length + deploySpecs.Length];
            baseSpecs.CopyTo(result, 0);
            All.CopyTo(result, baseSpecs.Length);
            deploySpecs.CopyTo(result, baseSpecs.Length + All.Length);
            return result;
        }
    }
}
