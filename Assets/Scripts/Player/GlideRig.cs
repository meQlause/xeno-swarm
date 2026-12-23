using UnityEngine;

namespace ALS.Player
{
    public class GlideRig
    {
        private readonly Transform _body;
        private readonly GlideData _data;
        private readonly GlidePose _pose;
        private readonly GlideLeg _left;
        private readonly GlideLeg _right;
        private ParticleSystem _leftPlume;
        private ParticleSystem _rightPlume;
        private bool _isBurning;

        public GlideRig(Transform body, Transform armature, GlideData data)
        {
            _body = body;
            _data = data;
            _pose = new GlidePose(data);
            _left = new GlideLeg(armature, ".L", -1f);
            _right = new GlideLeg(armature, ".R", 1f);
        }

        public GlidePose Pose => _pose;

        public void LightJets()
        {
            _leftPlume = Mount(_left.Foot);
            _rightPlume = Mount(_right.Foot);
        }

        public void Burn(bool isBurning)
        {
            if (_isBurning == isBurning)
            {
                return;
            }

            _isBurning = isBurning;
            Toggle(_leftPlume);
            Toggle(_rightPlume);
        }

        public void ApplyLegs(Quaternion facing)
        {
            if (_pose.Weight <= 0f)
            {
                return;
            }

            _left.Apply(_pose, facing);
            _right.Apply(_pose, facing);
        }

        private ParticleSystem Mount(Transform foot)
        {
            var plume = Object.Instantiate(_data.PlumePrefab, foot);
            var nozzle = foot.position + (Vector3.down * _data.NozzleDrop);
            plume.transform.SetPositionAndRotation(nozzle, Quaternion.LookRotation(Vector3.down, _body.forward));
            return plume;
        }

        private void Toggle(ParticleSystem plume)
        {
            if (_isBurning)
            {
                plume.Play();
            }
            else
            {
                plume.Stop();
            }
        }
    }
}
