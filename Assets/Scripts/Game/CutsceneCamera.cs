using ALS.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace ALS.Game
{
    public sealed class CutsceneCamera
    {
        private const int Priority = 100;

        private readonly Camera _main;
        private readonly Transform _player;
        private readonly CutsceneData _data;
        private CinemachineCamera _shot;
        private float _range;

        public CutsceneCamera(Camera main, Transform player, CutsceneData data)
        {
            _data = data;
            _main = main;
            _player = player;
        }

        public Vector3 Focus(float focusX, float focusZ)
        {
            var origin = _player.position;
            var offset = new Vector3(focusX - origin.x, 0f, focusZ - origin.z);
            var point = origin + (offset * NarrationRules.FocusScale(offset.x, offset.z, _data.Reach));
            Frame(point, 1f);
            return point;
        }

        public void Frame(Vector3 point, float distance)
        {
            Prepare();
            var follow = -_main.transform.forward * (_range * distance);
            Show(new Pose(point + follow, _main.transform.rotation));
        }

        public void Reveal(Vector3 subject, EntranceShot entrance)
        {
            Prepare();
            Show(entrance.Place(subject, _player.position));
        }

        public void PushIn(float deltaTime)
        {
            if (_shot != null && _shot.gameObject.activeSelf)
            {
                var step = _data.PushInSpeed * deltaTime;
                _shot.transform.position += _shot.transform.forward * step;
            }
        }

        public void Release()
        {
            if (_shot != null)
            {
                _shot.gameObject.SetActive(false);
            }
        }

        private void Show(Pose pose)
        {
            _shot.transform.SetPositionAndRotation(pose.position, pose.rotation);
            _shot.Lens = LensSettings.FromCamera(_main);
            _shot.gameObject.SetActive(true);
        }

        private void Prepare()
        {
            if (_shot != null)
            {
                return;
            }

            var view = _main.transform;
            _range = (view.position.y - _player.position.y) / -view.forward.y;
            if (_main.TryGetComponent<CinemachineBrain>(out var brain))
            {
                brain.IgnoreTimeScale = true;
                brain.DefaultBlend = new CinemachineBlendDefinition(
                    CinemachineBlendDefinition.Styles.EaseInOut,
                    _data.BlendSeconds
                );
            }

            _shot = new GameObject("CutsceneShot").AddComponent<CinemachineCamera>();
            _shot.Priority = Priority;
            _shot.gameObject.SetActive(false);
        }
    }
}
