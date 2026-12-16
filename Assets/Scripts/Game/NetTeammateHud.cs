using ALS.Net;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class NetTeammateHud
    {
        private readonly TeammateHudView _view;
        private readonly WaveRadar _radar;
        private readonly GameData _data;
        private NetPlayerAvatar _teammate;
        private string _label;

        public NetTeammateHud(TeammateHudView view, WaveRadar radar, GameData data)
        {
            _view = view;
            _radar = radar;
            _data = data;
        }

        public void Add(NetPlayerAvatar avatar)
        {
            if (avatar.IsOwner || _teammate != null)
            {
                return;
            }

            _teammate = avatar;
            _label = string.Format(_data.TeammateLabelFormat, avatar.OwnerClientId);
            avatar.Health.Health.Changed += OnChanged;
            OnChanged(avatar.Health.Health.Current, avatar.Health.Health.Max);
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            if (avatar != _teammate || _view == null)
            {
                return;
            }

            _teammate = null;
            _view.Hide();
            SetRadarTarget(null);
        }

        private void OnChanged(int current, int max)
        {
            _view.Show(_label, current, max);
            SetRadarTarget(current > 0 ? _teammate.transform : null);
        }

        private void SetRadarTarget(Transform target)
        {
            if (_radar != null)
            {
                _radar.Teammate = target;
            }
        }
    }
}
