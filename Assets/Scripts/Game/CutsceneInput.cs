using System.Collections;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public sealed class CutsceneInput
    {
        private readonly NarrationView _view;
        private bool _isTapped;

        public CutsceneInput(NarrationView view)
        {
            _view = view;
            _view.Tapped += () => _isTapped = true;
            _view.Skipped += () => IsSkipped = true;
        }

        public bool IsSkipped { get; private set; }

        public void Clear() => IsSkipped = false;

        public IEnumerator Hold(float seconds)
        {
            _isTapped = false;
            for (var elapsed = 0f; elapsed < seconds && !IsSkipped; elapsed += ReadingTime())
            {
                if (_isTapped)
                {
                    _isTapped = false;
                    if (!_view.IsTyping)
                    {
                        break;
                    }

                    _view.Reveal();
                }

                yield return null;
            }
        }

        private float ReadingTime() => _view.IsTyping ? 0f : Time.unscaledDeltaTime;
    }
}
