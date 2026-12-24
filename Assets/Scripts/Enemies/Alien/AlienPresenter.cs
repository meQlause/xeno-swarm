using System;
using System.Collections.Generic;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class AlienPresenter
    {
        private static readonly int[] _cueIds = Array.ConvertAll(
            (AlienCue[])Enum.GetValues(typeof(AlienCue)),
            cue => Animator.StringToHash(cue.ToString())
        );

        private readonly AlienTuning _tuning;
        private Renderer[] _renderers = Array.Empty<Renderer>();
        private Material[][] _original = Array.Empty<Material[]>();
        private Material[][] _cloaked = Array.Empty<Material[]>();
        private AlienForm _form;
        private AlienCue _cue;
        private float _sink;

        internal AlienPresenter(AlienTuning tuning)
        {
            _tuning = tuning;
        }

        internal Vector3 Offset => Vector3.down * _sink;

        internal bool IsShifting { get; private set; }

        internal static int StateOf(AlienCue cue) => _cueIds[(int)cue];

        internal void SetRenderers(Renderer[] renderers)
        {
            if (_renderers == renderers)
            {
                return;
            }

            Dress(_original);
            _renderers = renderers;
            _original = Array.ConvertAll(renderers, OutfitOf);
            _cloaked = Array.ConvertAll(_original, CloakFor);
        }

        internal void SetForm(AlienForm form)
        {
            if (form == _form)
            {
                return;
            }

            var wasCloaked = _form == AlienForm.Cloaked;
            _form = form;
            if (_tuning.Stalker.Cloak != null && wasCloaked != (form == AlienForm.Cloaked))
            {
                Dress(wasCloaked ? _original : _cloaked);
            }
        }

        internal void Begin()
        {
            _cue = AlienCue.None;
            _sink = _form == AlienForm.Buried ? _tuning.Burrower.Depth : 0f;
            IsShifting = true;
        }

        internal bool TryChange(AlienCue cue)
        {
            var isNew = cue != _cue;
            _cue = cue;
            return isNew;
        }

        internal void Step(float deltaTime)
        {
            var goal = _form == AlienForm.Buried ? _tuning.Burrower.Depth : 0f;
            IsShifting = !Mathf.Approximately(_sink, goal);
            _sink = Mathf.MoveTowards(_sink, goal, _tuning.Burrower.SinkSpeed * deltaTime);
        }

        private static Material[] OutfitOf(Renderer body)
        {
            var materials = new List<Material>();
            body.GetSharedMaterials(materials);
            return materials.ToArray();
        }

        private Material[] CloakFor(Material[] materials)
        {
            return Array.ConvertAll(materials, _ => _tuning.Stalker.Cloak);
        }

        private void Dress(Material[][] outfit)
        {
            for (var index = 0; index < outfit.Length; index++)
            {
                if (_renderers[index] != null)
                {
                    _renderers[index].sharedMaterials = outfit[index];
                }
            }
        }
    }
}
