using System.Collections;
using System.Collections.Generic;
using ALS.Core;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class StoryCutscenes : MonoBehaviour
    {
        private const string Folder = "Story/";
        private const string TuningName = Folder + "CutsceneData";

        private readonly Queue<NarrationBeat> _pending = new Queue<NarrationBeat>();
        private TimeScaleController _scale;
        private CutsceneData _data;
        private CutsceneStage _stage;
        private CutsceneEffect _effect;
        private NarrationScript _script;
        private CutsceneCamera _camera;
        private NarrationView _view;
        private CutsceneInput _input;
        private bool _isRunning;
        private bool _isHolding;
        private bool _hasArrived;

        public bool IsBusy => _isRunning;

        public static StoryCutscenes Create(string chapter, TimeScaleController scale, CutsceneStage stage)
        {
            var cutscenes = new GameObject("StoryCutscenes").AddComponent<StoryCutscenes>();
            var text = Resources.Load<TextAsset>(Folder + chapter);
            cutscenes._script = NarrationScript.FromJson(text != null ? text.text : null);
            cutscenes._scale = scale;
            cutscenes._data = Resources.Load<CutsceneData>(TuningName);
            cutscenes._camera = new CutsceneCamera(Camera.main, stage.Actor, cutscenes._data);
            cutscenes._stage = stage;
            cutscenes._effect = CutsceneEffect.Create(cutscenes._data);
            cutscenes._view = NarrationView.Create(cutscenes._data.CharactersPerSecond);
            cutscenes._input = new CutsceneInput(cutscenes._view);
            return cutscenes;
        }

        public bool Has(string zoneId) => _script.TryFind(zoneId, out _);

        public bool TryNarrate(string zoneId)
        {
            if (!_script.TryFind(zoneId, out var beat))
            {
                return false;
            }

            _pending.Enqueue(beat);
            Run();
            return true;
        }

        public bool TryNarrate(string zoneId, Vector3 spot)
        {
            if (_script.TryFind(zoneId, out var beat))
            {
                beat.LookAt(spot.x, spot.z);
            }

            return TryNarrate(zoneId);
        }

        public void PlayOpening(string name) => Launch(Opening(name));

        public bool TryIntroduce(Vector3 spot, string title)
        {
            if (_isRunning)
            {
                return false;
            }

            Launch(Introduction(spot, title));
            return true;
        }

        public void Arrive(bool isPlaced) => _hasArrived |= isPlaced;

        private void Run()
        {
            if (!_isRunning && _pending.Count > 0)
            {
                Launch(Narrate(_pending.Dequeue()));
            }
        }

        private void Launch(IEnumerator scene)
        {
            _isRunning = true;
            StartCoroutine(scene);
        }

        private IEnumerator Opening(string name)
        {
            Begin(false);
            yield return StoryFilm.Play(name, _view, _scale, () => _input.IsSkipped);
            _input.Clear();
            yield return new WaitUntil(() => _hasArrived);
            yield return CrawlScene.Play(_stage, _camera, _data, () => _input.IsSkipped);
            Finish();
        }

        private IEnumerator Introduction(Vector3 spot, string title)
        {
            Begin(false);
            _stage.Face(spot);
            _camera.Reveal(spot, _data.Entrance);
            _view.Say(title);
            yield return _input.Hold(_data.Entrance.Seconds);
            Finish();
        }

        private IEnumerator Narrate(NarrationBeat beat)
        {
            if (beat.IsDelayed)
            {
                yield return new WaitForSeconds(_data.AftermathSeconds);
            }

            if (beat.HasFilm)
            {
                Begin(false);
                yield return StoryFilm.Play(beat.Film, _view, _scale, () => _input.IsSkipped);
            }

            Begin(true);
            var spot = beat.HasFocus ? _camera.Focus(beat.FocusX, beat.FocusZ) : _stage.Actor.position;
            _stage.Face(spot);
            _effect.Play(beat.Effect, spot);
            if (beat.HasFocus)
            {
                yield return new WaitForSecondsRealtime(_data.LookSeconds);
            }

            foreach (var line in beat.Lines)
            {
                if (_input.IsSkipped)
                {
                    break;
                }

                _view.Say(line);
                yield return _input.Hold(NarrationRules.LineSeconds(line, _data.Timing));
            }

            Finish();
        }

        private void Begin(bool isDialogue)
        {
            _input.Clear();
            _isHolding = true;
            _stage.Hold();
            _view.Open(isDialogue);
        }

        private void Finish()
        {
            _isHolding = false;
            _stage.Free();
            _camera.Release();
            _effect.Stop();
            _view.Close();
            _isRunning = false;
            Run();
        }

        private void Update()
        {
            if (_isHolding)
            {
                _stage.Protect(_data.GraceSeconds);
                _camera.PushIn(Time.deltaTime);
            }
        }

        private void OnDestroy() => _scale?.Release(TimeScaleSource.Cutscene);
    }
}
