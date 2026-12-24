using System;
using ALS.Core;
using UnityEngine;

namespace ALS.UI
{
    public class LoadingScreen : MonoBehaviour
    {
        private const int SortingOrder = 1200;
        private const float FadePerSecond = 5f;
        private const string Kicker = "LOADING";

        private static readonly Color _backColor = new Color32(4, 9, 14, 255);

        private AsyncOperation _operation;
        private CanvasGroup _group;
        private ProgressDial _dial;
        private Action _leaving;

        public static void Follow(AsyncOperation operation, string title, Action leaving)
        {
            var root = OverlayParts.Canvas("LoadingScreen", SortingOrder);
            DontDestroyOnLoad(root);
            var screen = root.AddComponent<LoadingScreen>();
            screen._operation = operation;
            screen._leaving = leaving;
            operation.allowSceneActivation = false;
            screen._group = root.AddComponent<CanvasGroup>();
            OverlayParts.Fill(OverlayParts.Box(root.transform, "Back", Vector2.zero, Vector2.one), _backColor);
            screen._dial = ProgressDial.Create(root.transform);
            screen._dial.Begin(Kicker, title, () => LoadingRules.Real(operation.progress));
        }

        private void Release()
        {
            if (_dial.IsFull && !_operation.allowSceneActivation)
            {
                _leaving();
                _operation.allowSceneActivation = true;
            }
        }

        private void Update()
        {
            if (!_operation.isDone)
            {
                Release();
                return;
            }

            _group.alpha -= FadePerSecond * Time.unscaledDeltaTime;
            if (_group.alpha <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}
