using ALS.Weapons;

namespace ALS.Editor
{
    public static class HeavySpecsDeploy
    {
        public static readonly HeavySpec[] All =
        {
            new HeavySpec
            {
                WeaponId = "minelayer",
                Title = "Mine Layer",
                Style = FireStyle.Mine,
                Category = WeaponCategory.Explosive,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 1.5f),
                    ("_magazineSize", 5f),
                    ("_maxReserve", 25f),
                    ("_reloadSeconds", 2.4f),
                    ("_scrapPrice", 400f),
                    ("_refillPrice", 75f),
                    ("_special._maxActiveMines", 5f),
                    ("_special._mineTriggerRadius", 1.8f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 30f),
                    ("_blastRadius", 3.8f),
                    ("_blastDamageFraction", 2.5f),
                    ("_poolSize", 8f),
                },
                Signature = SignatureMod.ShrapnelMines,
                SignatureTitle = "Shrapnel Mines",
                SignatureText = "Detonations scatter secondary fragments outward.",
                TrackCosts = new[] { 50, 100, 170 },
            },
            new HeavySpec
            {
                WeaponId = "blackhole",
                Title = "Black-Hole Grenade",
                Style = FireStyle.Vortex,
                Category = WeaponCategory.Exotic,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 0.8f),
                    ("_magazineSize", 3f),
                    ("_maxReserve", 12f),
                    ("_reloadSeconds", 2.8f),
                    ("_lobRange", 13f),
                    ("_lobSeconds", 0.75f),
                    ("_scrapPrice", 550f),
                    ("_refillPrice", 95f),
                    ("_special._vortexRadius", 5f),
                    ("_special._vortexDuration", 3f),
                    ("_special._vortexPullSpeed", 6f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 35f),
                    ("_blastRadius", 5f),
                    ("_blastDamageFraction", 2.5f),
                    ("_poolSize", 4f),
                },
                Signature = SignatureMod.EventHorizon,
                SignatureTitle = "Event Horizon",
                SignatureText = "Enemies pulled to the core take amplified implosion damage.",
                TrackCosts = new[] { 65, 130, 220 },
            },
            new HeavySpec
            {
                WeaponId = "drone",
                Title = "Companion Drone",
                Style = FireStyle.Drone,
                Category = WeaponCategory.Exotic,
                Weapon = new (string, float)[]
                {
                    ("_fireRate", 0.6f),
                    ("_magazineSize", 2f),
                    ("_maxReserve", 8f),
                    ("_reloadSeconds", 2.6f),
                    ("_scrapPrice", 700f),
                    ("_refillPrice", 120f),
                    ("_special._droneDuration", 45f),
                    ("_special._droneOrbitRadius", 2.2f),
                    ("_special._droneRange", 12f),
                },
                Bolt = new (string, float)[]
                {
                    ("_damage", 12f),
                    ("_fireRate", 4f),
                    ("_boltSpeed", 45f),
                    ("_range", 16f),
                    ("_poolSize", 16f),
                },
                Signature = SignatureMod.TwinTurret,
                SignatureTitle = "Twin Turret",
                SignatureText = "Deployed drones fire paired bolts at nearby targets.",
                TrackCosts = new[] { 80, 160, 270 },
            },
        };
    }
}
