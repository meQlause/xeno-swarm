using System;
using System.Collections;
using ALS.Streaming;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class StreamedArrival
    {
        private const string FirstKicker = "ENTERING";
        private const string FirstTitle = "PREPARING THE AREA";
        private const string ReturnKicker = "KAI IS DOWN";
        private const string ReturnTitle = "BACK TO THE LAST CHECKPOINT";

        private readonly ZoneStreamer _streamer;
        private readonly ScreenFade _fade;
        private bool _hasArrived;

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
            _fade.ShowProgress(
                _hasArrived ? ReturnKicker : FirstKicker,
                _hasArrived ? ReturnTitle : FirstTitle,
                () => _streamer.Progress
            );
            yield return _streamer.Settled;
            yield return _fade.Filled;
            yield return new WaitForSecondsRealtime(layout.HoldSeconds);
            _hasArrived = true;
            place();
            _streamer.Follow();
            yield return _fade.FadeTo(0f, layout.FadeSeconds);
            _fade.HideProgress();
        }
    }
}
