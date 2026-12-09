using System;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    [Serializable]
    internal sealed class CampaignAreaData
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _label;

        [SerializeField]
        private Vector4 _bounds;

        [SerializeField]
        private CampaignProp[] _props;

        internal string AreaId => _id;
        internal string Label => _label;
        internal Rect Bounds => new Rect(_bounds.x, _bounds.y, _bounds.z, _bounds.w);
        internal CampaignProp[] Props => _props;
    }
}
