using System;
using System.Collections.Generic;

namespace ALS.Weapons
{
    public class HeavyArsenal
    {
        private readonly Dictionary<string, IHeavyFire> _fires = new Dictionary<string, IHeavyFire>();
        private readonly List<IHeavyTicker> _tickers = new List<IHeavyTicker>();

        public HeavyArsenal(
            WeaponCatalog catalog,
            Func<HeavyWeaponData, FireContext> contextFor,
            HeavyPrefabs prefabs
        )
        {
            foreach (var data in catalog.Heavies)
            {
                _fires[data.WeaponId] = Create(data, contextFor(data), prefabs);
            }
        }

        public IHeavyFire For(string weaponId)
        {
            return _fires.TryGetValue(weaponId, out var fire) ? fire : null;
        }

        public void Tick(float deltaTime)
        {
            for (var index = 0; index < _tickers.Count; index++)
            {
                _tickers[index].Tick(deltaTime);
            }
        }

        private IHeavyFire Create(HeavyWeaponData data, FireContext context, HeavyPrefabs prefabs)
        {
            return data.Style switch
            {
                FireStyle.Lob => new LobFire(data, prefabs.Grenade, context),
                FireStyle.Cone => RegisterCone(data, context),
                FireStyle.Arc => new ArcFire(data, context),
                FireStyle.Saw => new SawFire(data, context),
                FireStyle.Mine => Register(new MineFire(data, context)),
                FireStyle.Vortex => Register(new VortexFire(data, context)),
                FireStyle.Drone => Register(new DroneFire(data, prefabs.Bolt, context)),
                _ => new VolleyFire(
                    data,
                    new BoltPool(prefabs.Bolt, data.Bolt, context, new BoltSkin(data)),
                    context.Services
                ),
            };
        }

        private IHeavyFire RegisterCone(HeavyWeaponData data, FireContext context)
        {
            var burn = new FlameBurn(data, context.Services);
            _tickers.Add(burn);
            return Register(new ConeFire(data, context, burn));
        }

        private IHeavyFire Register<TFire>(TFire fire)
            where TFire : IHeavyFire, IHeavyTicker
        {
            _tickers.Add(fire);
            return fire;
        }
    }
}
