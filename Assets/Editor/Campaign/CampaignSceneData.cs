using System;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    [Serializable]
    internal sealed class CampaignSceneData
    {
        [SerializeField]
        private string _scene;

        [SerializeField]
        private int _index;

        [SerializeField]
        private string _label;

        [SerializeField]
        private Vector3 _origin;

        [SerializeField]
        private Vector3 _size;

        [SerializeField]
        private Vector3 _start;

        [SerializeField]
        private Vector3 _exit;

        [SerializeField]
        private int _resolution;

        [SerializeField]
        private CampaignAreaData[] _areas;

        [SerializeField]
        private CampaignMarker[] _markers;

        [SerializeField]
        private CampaignFeature[] _features;

        internal string Scene => _scene;
        internal int Index => _index;
        internal string Label => _label;
        internal string Prefix => $"Ch{_index}";
        internal string Folder => $"Assets/Scenes/Story/{_scene}";
        internal string MainScene => $"{Folder}.unity";
        internal string DataFolder => $"Assets/Data/Story/{Prefix}";
        internal Vector3 Origin => _origin;
        internal Vector3 Size => _size;
        internal Vector3 Start => _start;
        internal Vector3 Exit => _exit;
        internal int Resolution => _resolution;
        internal CampaignAreaData[] Areas => _areas;
        internal CampaignMarker[] Markers => _markers;
        internal CampaignFeature[] Features => _features;
    }
}
