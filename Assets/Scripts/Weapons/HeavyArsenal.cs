using System.Collections.Generic;

namespace ALS.Weapons
{
    public class HeavyArsenal
    {
        private readonly Dictionary<string, IHeavyFire> _fires = new Dictionary<string, IHeavyFire>();
        private readonly List<FlameBurn> _burns = new List<FlameBurn>();

        public HeavyArsenal(WeaponCatalog catalog, FireContext context, HeavyPrefabs prefabs)
        {
            foreach (var data in catalog.Heavies)
            {
                _fires[data.WeaponId] = Create(data, context, prefabs);
            }
        }

        public IHeavyFire For(string weaponId)
        {
            return _fires.TryGetValue(weaponId, out var fire) ? fire : null;
        }

        public void Tick(float deltaTime)
        {
            for (var index = 0; index < _burns.Count; index++)
            {
                _burns[index].Tick(deltaTime);
            }
        }

        private IHeavyFire Create(HeavyWeaponData data, FireContext context, HeavyPrefabs prefabs)
        {
            switch (data.Style)
            {
                case FireStyle.Lob:
                    return new LobFire(data, prefabs.Grenade, context);
                case FireStyle.Cone:
                    var burn = new FlameBurn(data, context.Services);
                    _burns.Add(burn);
                    return new ConeFire(data, context, burn);
                default:
                    var bolts = new BoltPool(prefabs.Bolt, data.Bolt, context);
                    return new VolleyFire(data, bolts, context.Services);
            }
        }
    }
}
