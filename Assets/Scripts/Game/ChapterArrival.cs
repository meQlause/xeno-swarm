using System;
using ALS.Atmosphere;
using ALS.Navigation;
using ALS.Player;
using ALS.Streaming;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class ChapterArrival
    {
        private readonly MonoBehaviour _host;
        private readonly PlayerRespawn _player;
        private readonly FlowFieldService _flow;
        private StreamedArrival _streamed;

        public ChapterArrival(MonoBehaviour host, PlayerRespawn player, FlowFieldService flow)
        {
            _host = host;
            _player = player;
            _flow = flow;
        }

        public bool IsStreamed => _streamed != null;

        public bool IsPending { get; private set; }

        public void BindStreaming(ZoneStreamer streamer, VegetationRenderer vegetation)
        {
            if (streamer != null)
            {
                new StreamingWiring(streamer, vegetation).Bind(_player.transform);
                _streamed = new StreamedArrival(streamer, ScreenFade.Create());
            }
        }

        public void Begin(string checkpointId, Vector3 point, Action placed)
        {
            IsPending = true;
            if (_streamed == null)
            {
                Place(point, placed);
                return;
            }

            _host.StartCoroutine(_streamed.Run(checkpointId, point, () => Place(point, placed)));
        }

        private void Place(Vector3 point, Action placed)
        {
            _flow.Recentre(point);
            _player.Respawn(point);
            IsPending = false;
            placed();
        }
    }
}
