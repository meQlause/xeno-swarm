using System;
using System.Collections;
using ALS.Streaming;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class StreamedArrival
    {
        private readonly ZoneStreamer _streamer;
        private readonly ScreenFade _fade;

        public StreamedArrival(ZoneStreamer streamer, ScreenFade fade)
        {
            _streamer = streamer;
            _fade = fade;
        }

        public IEnumerator Run(string checkpointId, Vector3 point, Action place)
        {
            var layout = _streamer.Layout;
            yield return _fade.FadeTo(1f, layout.FadeSeconds);
            _streamer.Focus(checkpointId, point);
            yield return _streamer.Settled;
            yield return new WaitForSecondsRealtime(layout.HoldSeconds);
            place();
            _streamer.Follow();
            yield return _fade.FadeTo(0f, layout.FadeSeconds);
        }
    }
}
