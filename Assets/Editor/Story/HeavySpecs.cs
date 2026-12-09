using ALS.Weapons;

namespace ALS.Editor
{
    public static class HeavySpecs
    {
        public static readonly HeavySpec[] All =
        {
            new HeavySpec
            {
                WeaponId = "rifle",
                Title = "Assault Rifle",
                Style = FireStyle.Volley,
                Category = WeaponCategory.Automatic,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 10f),
                    ("_magazineSize", 30f),
                    ("_maxReserve", 150f),
                    ("_reloadSeconds", 1.6f),
                    ("_scrapPrice", 200f),
                    ("_refillPrice", 60f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 14f),
                    ("_boltSpeed", 55f),
                    ("_range", 24f),
                    ("_spreadDegrees", 0.8f),
                },
                Signature = SignatureMod.PiercingRounds,
                SignatureTitle = "Piercing Rounds",
                SignatureText = "Rounds punch through the first two enemies in line.",
                TrackCosts = new[] { 40, 80, 140 },
            },
            new HeavySpec
            {
                WeaponId = "shotgun",
                Title = "Shotgun",
                Style = FireStyle.Volley,
                Category = WeaponCategory.CloseQuarters,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 1.6f),
                    ("_magazineSize", 6f),
                    ("_maxReserve", 36f),
                    ("_reloadSeconds", 2.2f),
                    ("_pellets", 8f),
                    ("_pelletFanDegrees", 4.5f),
                    ("_scrapPrice", 250f),
                    ("_refillPrice", 50f),
                    ("_isListedInShop", 1f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 9f),
                    ("_boltSpeed", 45f),
                    ("_range", 9f),
                    ("_spreadDegrees", 3f),
                    ("_alwaysStagger", 1f),
                    ("_staggerDistance", 1.5f),
                    ("_critChance", 0.05f),
                },
                Signature = SignatureMod.IncendiaryPellets,
                SignatureTitle = "Incendiary Pellets",
                SignatureText = "Pellets set enemies alight for a short burn.",
                TrackCosts = new[] { 40, 80, 140 },
            },
            new HeavySpec
            {
                WeaponId = "launcher",
                Title = "Plasma Grenade Launcher",
                Style = FireStyle.Lob,
                Category = WeaponCategory.Explosive,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 1.2f),
                    ("_magazineSize", 4f),
                    ("_maxReserve", 16f),
                    ("_reloadSeconds", 2.5f),
                    ("_lobRange", 14f),
                    ("_lobSeconds", 0.8f),
                    ("_scrapPrice", 350f),
                    ("_refillPrice", 90f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 20f),
                    ("_blastRadius", 3.5f),
                    ("_blastDamageFraction", 3f),
                    ("_poolSize", 6f),
                },
                Signature = SignatureMod.ClusterBomblets,
                SignatureTitle = "Cluster Bomblets",
                SignatureText = "Each grenade splits into small bomblets on impact.",
                TrackCosts = new[] { 60, 120, 200 },
            },
            new HeavySpec
            {
                WeaponId = "railgun",
                Title = "Railgun",
                Style = FireStyle.Volley,
                Category = WeaponCategory.Precision,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 1f),
                    ("_chargeSeconds", 1.2f),
                    ("_magazineSize", 3f),
                    ("_maxReserve", 15f),
                    ("_reloadSeconds", 2.8f),
                    ("_scrapPrice", 600f),
                    ("_refillPrice", 100f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 90f),
                    ("_boltSpeed", 140f),
                    ("_range", 40f),
                    ("_spreadDegrees", 0f),
                    ("_boltRadius", 0.15f),
                    ("_critChance", 0.15f),
                    ("_basePierce", 99f),
                    ("_piercesEnemiesOnly", 1f),
                },
                Signature = SignatureMod.ChainArc,
                SignatureTitle = "Chain Arc",
                SignatureText = "The slug arcs lightning to enemies near every target it pierces.",
                TrackCosts = new[] { 70, 140, 240 },
            },
            new HeavySpec
            {
                WeaponId = "flamer",
                Title = "Flamer",
                Style = FireStyle.Cone,
                Category = WeaponCategory.CloseQuarters,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 12f),
                    ("_magazineSize", 100f),
                    ("_maxReserve", 300f),
                    ("_reloadSeconds", 3f),
                    ("_coneRange", 5.5f),
                    ("_coneHalfAngle", 20f),
                    ("_burnDamagePerTick", 2f),
                    ("_scrapPrice", 400f),
                    ("_refillPrice", 70f),
                },
                Bolt = new (string, float)[] { ("_damage", 5f), ("_critChance", 0f) },
                Signature = SignatureMod.LingeringFire,
                SignatureTitle = "Lingering Fire",
                SignatureText = "Flames leave burning patches on the ground.",
                TrackCosts = new[] { 50, 100, 170 },
            },
        };
    }
}
