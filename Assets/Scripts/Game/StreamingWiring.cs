using ALS.Atmosphere;
using ALS.Streaming;
using UnityEngine;

namespace ALS.Game
{
    public sealed class StreamingWiring
    {
        private readonly ZoneStreamer _streamer;
        private readonly VegetationRenderer _vegetation;

        public StreamingWiring(ZoneStreamer streamer, VegetationRenderer vegetation)
        {
            _streamer = streamer;
            _vegetation = vegetation;
        }

        public void Bind(Transform player)
        {
            if (_vegetation != null)
            {
                _streamer.AreaLoaded += area => _vegetation.Add(_streamer.Layout.Area(area).Vegetation);
                _streamer.AreaUnloaded += area => _vegetation.Remove(_streamer.Layout.Area(area).Vegetation);
            }

            _streamer.Bind(player);
        }
    }
}
