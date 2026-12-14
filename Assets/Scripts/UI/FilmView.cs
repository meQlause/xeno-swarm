using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace ALS.UI
{
    public class FilmView : MonoBehaviour
    {
        private const int SortingOrder = 1100;
        private const int Width = 1280;
        private const int Height = 720;

        private VideoPlayer _player;
        private RenderTexture _target;

        public bool IsFinished { get; private set; }

        public float Seconds => (float)_player.time;

        public static FilmView Play(VideoClip clip)
        {
            var root = OverlayParts.Canvas("Film", SortingOrder);
            var view = root.AddComponent<FilmView>();
            view.Build(root.transform, clip);
            return view;
        }

        public void Close()
        {
            _player.Stop();
            _target.Release();
            Destroy(gameObject);
        }

        private void Build(Transform root, VideoClip clip)
        {
            OverlayParts.Fill(OverlayParts.Box(root, "Back", Vector2.zero, Vector2.one), Color.black);
            _target = new RenderTexture(Width, Height, 0);
            var screen = OverlayParts.Box(root, "Screen", Vector2.zero, Vector2.one);
            screen.gameObject.AddComponent<RawImage>().texture = _target;
            var fitter = screen.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = (float)Width / Height;
            _player = gameObject.AddComponent<VideoPlayer>();
            _player.playOnAwake = false;
            _player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
            _player.targetTexture = _target;
            _player.clip = clip;
            _player.loopPointReached += _ => IsFinished = true;
            _player.errorReceived += (_, _) => IsFinished = true;
            _player.Play();
        }
    }
}
