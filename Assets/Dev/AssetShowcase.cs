using System.Collections;
using UnityEngine;

namespace ALS.Dev
{
    public class AssetShowcase : MonoBehaviour
    {
        private const float DefaultClipLength = 0.5f;
        private const float SpatialBlend = 0.6f;
        private const float PitchMin = 0.9f;
        private const float PitchMax = 1.1f;
        private const float VolumeJitterMin = 0.85f;
        private const float VfxLifetime = 4f;
        private const float ProjectileLifetime = 1.5f;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private string _loopClip = "Idle";

        [SerializeField]
        private ShowcaseAction[] _actions;

        [SerializeField]
        private float _pause = 0.8f;

        private AudioSource _source;
        private AudioClip _lastClip;

        private static Transform FindChild(Transform root, string childName)
        {
            if (root.name == childName)
            {
                return root;
            }

            foreach (Transform child in root)
            {
                Transform found = FindChild(child, childName);
                if (found)
                {
                    return found;
                }
            }

            return null;
        }

        private IEnumerator Start()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.spatialBlend = SpatialBlend;
            while (true)
            {
                foreach (ShowcaseAction action in _actions)
                {
                    for (int index = 0; index < action.Repeat; index++)
                    {
                        _animator.Play(action.Clip, 0, 0f);
                        StartCoroutine(PlayEffects(action));
                        yield return new WaitForSeconds(action.Interval);
                    }

                    yield return new WaitForSeconds(ClipLength(action.Clip));
                    _animator.Play(_loopClip);
                    yield return new WaitForSeconds(_pause);
                }
            }
        }

        private IEnumerator PlayEffects(ShowcaseAction action)
        {
            if (action.Delay > 0f)
            {
                yield return new WaitForSeconds(action.Delay);
            }

            Transform anchor = string.IsNullOrEmpty(action.Socket)
                ? transform
                : (FindChild(transform, action.Socket) ?? transform);
            PlaySound(action.Sfx);
            SpawnVfx(action, anchor);
            SpawnProjectile(action, anchor);
        }

        private void PlaySound(AudioClip[] sounds)
        {
            if (sounds == null || sounds.Length == 0)
            {
                return;
            }

            AudioClip clip = sounds[Random.Range(0, sounds.Length)];
            if (clip == _lastClip && sounds.Length > 1)
            {
                clip = sounds[(System.Array.IndexOf(sounds, clip) + 1) % sounds.Length];
            }

            _lastClip = clip;
            _source.pitch = Random.Range(PitchMin, PitchMax);
            _source.PlayOneShot(clip, Random.Range(VolumeJitterMin, 1f));
        }

        private void SpawnVfx(ShowcaseAction action, Transform anchor)
        {
            if (action.Vfx)
            {
                GameObject effect = Instantiate(
                    action.Vfx,
                    anchor.position,
                    Quaternion.LookRotation(transform.forward)
                );
                Destroy(effect, VfxLifetime);
            }
        }

        private void SpawnProjectile(ShowcaseAction action, Transform anchor)
        {
            if (!action.Projectile)
            {
                return;
            }

            GameObject shot = Instantiate(
                action.Projectile,
                anchor.position,
                Quaternion.LookRotation(transform.forward)
            );
            Rigidbody body = shot.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.linearVelocity = transform.forward * action.ProjectileSpeed;
            Destroy(shot, ProjectileLifetime);
        }

        private float ClipLength(string clipName)
        {
            foreach (AnimationClip clip in _animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == clipName)
                {
                    return clip.length;
                }
            }

            return DefaultClipLength;
        }
    }
}
