using ALS.Combat;
using ALS.Map;
using ALS.Navigation;
using UnityEngine;

namespace ALS.Game
{
    public class NavigationWiring
    {
        private readonly FlowFieldService _flow;

        public NavigationWiring(FlowFieldService flow)
        {
            _flow = flow;
        }

        public void Bind(PropField props, PlayerTargets targets)
        {
            _flow.Bind(targets);
            props.BarricadeBroken += _flow.MarkDirty;
            props.BarrelExploded += _flow.MarkDirty;
            props.CrystalShattered += OnCrystalShattered;
        }

        private void OnCrystalShattered(Vector3 position, int orbs)
        {
            _flow.MarkDirty(position);
        }
    }
}
