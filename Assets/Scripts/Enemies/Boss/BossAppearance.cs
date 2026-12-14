using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossAppearance
    {
        private readonly Transform _armature;
        private readonly Quaternion _inverseArmatureRotation;
        private readonly Renderer _baseBody;
        private readonly Animator _baseAnimator;
        private readonly Renderer[] _baseRenderers;
        private readonly Dictionary<GameObject, Entry> _models = new Dictionary<GameObject, Entry>();
        private readonly List<Renderer> _buffer = new List<Renderer>();
        private GameObject _current;

        internal BossAppearance(Transform armature, Renderer baseBody, Animator baseAnimator)
        {
            _armature = armature;
            _inverseArmatureRotation =
                armature != null ? Quaternion.Inverse(armature.localRotation) : Quaternion.identity;
            _baseBody = baseBody;
            _baseAnimator = baseAnimator;
            _baseRenderers = baseBody != null ? new[] { baseBody } : Array.Empty<Renderer>();
        }

        internal (Renderer Body, Animator Animator, Renderer[] Renderers) Show(
            GameObject model,
            RuntimeAnimatorController controller,
            ISpawner spawner
        )
        {
            if (_current != null)
            {
                _current.SetActive(false);
            }

            if (_baseBody != null)
            {
                _baseBody.enabled = model == null;
            }

            if (model == null)
            {
                _current = null;
                SetAnimatorEnabled(_baseAnimator, true);
                return (_baseBody, _baseAnimator, _baseRenderers);
            }

            if (!_models.TryGetValue(model, out var entry))
            {
                entry = CreateEntry(model, spawner);
                _models.Add(model, entry);
            }

            return ActivateEntry(entry, controller);
        }

        private static void SetAnimatorEnabled(Animator animator, bool isEnabled)
        {
            if (animator != null)
            {
                animator.enabled = isEnabled;
            }
        }

        private (Renderer Body, Animator Animator, Renderer[] Renderers) ActivateEntry(
            Entry entry,
            RuntimeAnimatorController controller
        )
        {
            _current = entry.Root;
            _current.SetActive(true);
            if (entry.Animator != null)
            {
                if (controller != null)
                {
                    entry.Animator.runtimeAnimatorController = controller;
                }

                entry.Animator.applyRootMotion = false;
            }

            var hasAnimator = entry.Animator != null && entry.Animator.runtimeAnimatorController != null;
            SetAnimatorEnabled(_baseAnimator, !hasAnimator);
            SetAnimatorEnabled(entry.Animator, hasAnimator);
            var renderers = entry.Renderers.Length > 0 ? entry.Renderers : _baseRenderers;
            var body = renderers.Length > 0 ? renderers[0] : _baseBody;
            return (body, hasAnimator ? entry.Animator : _baseAnimator, renderers);
        }

        private Entry CreateEntry(GameObject model, ISpawner spawner)
        {
            var instance = spawner.Spawn(model);
            instance.transform.SetParent(_armature, false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = _inverseArmatureRotation;
            var animator = instance.GetComponentInChildren<Animator>(true);
            _buffer.Clear();
            instance.GetComponentsInChildren(true, _buffer);
            return new Entry(instance, animator, _buffer.ToArray());
        }

        private readonly struct Entry
        {
            public Entry(GameObject root, Animator animator, Renderer[] renderers)
            {
                Root = root;
                Animator = animator;
                Renderers = renderers;
            }

            public GameObject Root { get; }
            public Animator Animator { get; }
            public Renderer[] Renderers { get; }
        }
    }
}
