using System.Collections.Generic;
using ALS.Core;

namespace ALS.Enemies
{
    internal sealed class BossMinds
    {
        private readonly Dictionary<BossData, BossMind> _minds = new Dictionary<BossData, BossMind>();
        private readonly BossRig _rig;
        private readonly AcidGlob _glob;
        private readonly ISpawner _spawner;

        internal BossMinds(BossRig rig, AcidGlob glob, ISpawner spawner)
        {
            _rig = rig;
            _glob = glob;
            _spawner = spawner;
        }

        internal BossMind For(BossData data)
        {
            if (!_minds.TryGetValue(data, out var mind))
            {
                var spitter = new AcidSpitter(data.Spit, _rig.Context, _glob, _spawner);
                mind = data.HasPattern
                    ? new PatternMind(_rig, data.Pattern, spitter)
                    : new TitanMind(_rig, data, spitter);
                _minds.Add(data, mind);
            }

            return mind;
        }
    }
}
