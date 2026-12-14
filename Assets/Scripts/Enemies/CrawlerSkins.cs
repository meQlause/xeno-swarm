using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class CrawlerSkins
    {
        private readonly Transform _armature;
        private readonly Quaternion _inverseArmatureRotation;
        private readonly Animator _baseAnimator;
        private readonly Renderer _original;
        private readonly Renderer[] _originalRenderers;
        private readonly Dictionary<
            StoryEnemyKind,
            (GameObject Root, Animator Animator, Renderer[] Renderers)
        > _models = new Dictionary<StoryEnemyKind, (GameObject, Animator, Renderer[])>();

        private readonly List<Renderer> _buffer = new List<Renderer>();
        private GameObject _current;

        internal CrawlerSkins(Transform armature, Animator baseAnimator, Renderer original)
        {
            _armature = armature;
            _inverseArmatureRotation =
                armature != null ? Quaternion.Inverse(armature.localRotation) : Quaternion.identity;
            _baseAnimator = baseAnimator;
            _original = original;
            _originalRenderers = original != null ? new[] { original } : Array.Empty<Renderer>();
        }

        internal (Animator Animator, Renderer[] Renderers) Show(StoryEnemyKind kind, GameObject model, ISpawner spawner)
        {
            if (_current != null)
            {
                _current.SetActive(false);
            }

            if (_original != null)
            {
                _original.enabled = model == null;
            }

            if (model == null)
            {
                _current = null;
                SetAnimatorEnabled(_baseAnimator, true);
                return (_baseAnimator, _originalRenderers);
            }

            if (!_models.TryGetValue(kind, out var entry))
            {
                entry = CreateEntry(model, spawner);
                _models.Add(kind, entry);
            }

            _current = entry.Root;
            _current.SetActive(true);
            var hasController = entry.Animator != null && entry.Animator.runtimeAnimatorController != null;
            SetAnimatorEnabled(_baseAnimator, !hasController);
            SetAnimatorEnabled(entry.Animator, hasController);
            var renderers = entry.Renderers.Length > 0 ? entry.Renderers : _originalRenderers;
            return (hasController ? entry.Animator : _baseAnimator, renderers);
        }

        private static void SetAnimatorEnabled(Animator animator, bool isEnabled)
        {
            if (animator != null)
            {
                animator.enabled = isEnabled;
            }
        }

        private (GameObject Root, Animator Animator, Renderer[] Renderers) CreateEntry(
            GameObject model,
            ISpawner spawner
        )
        {
            var instance = spawner.Spawn(model);
            instance.transform.SetParent(_armature, false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = _inverseArmatureRotation;
            var animator = instance.GetComponentInChildren<Animator>(true);
            if (animator != null)
            {
                animator.applyRootMotion = false;
            }

            _buffer.Clear();
            instance.GetComponentsInChildren(true, _buffer);
            return (instance, animator, _buffer.ToArray());
        }
    }
}
