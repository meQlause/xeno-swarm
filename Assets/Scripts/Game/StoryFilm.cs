using System;
using System.Collections;
using ALS.Core;
using ALS.UI;
using UnityEngine;
using UnityEngine.Video;

namespace ALS.Game
{
    public static class StoryFilm
    {
        private const string Folder = "Story/";

        public static IEnumerator Play(string name, NarrationView view, TimeScaleController scale, Func<bool> isSkipped)
        {
            var clip = Resources.Load<VideoClip>(Folder + name);
            if (clip == null)
            {
                yield break;
            }

            var asset = Resources.Load<TextAsset>(Folder + name.ToLowerInvariant());
            var captions = CaptionTrack.FromJson(asset != null ? asset.text : null);
            scale.Request(TimeScaleSource.Cutscene, 0f);
            var film = FilmView.Play(clip);
            while (!film.IsFinished && !isSkipped())
            {
                view.Say(captions.TextAt(film.Seconds));
                yield return null;
            }

            film.Close();
            scale.Release(TimeScaleSource.Cutscene);
            view.Say(string.Empty);
        }
    }
}
