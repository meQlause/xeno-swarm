using System.Reflection;
using ALS.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Tests.EditMode
{
    public class PauseConfirmTests
    {
        private const string HudPrefabPath = "Assets/UI/Prefabs/HUD.prefab";

        private GameObject _instance;
        private PauseMenu _menu;

        [SetUp]
        public void SetUp()
        {
            _instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(HudPrefabPath));
            _menu = _instance.GetComponentInChildren<PauseMenu>(true);
            if (_menu.GetComponentInChildren<ConfirmDialog>(true) == null)
            {
                typeof(PauseMenu)
                    .GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(_menu, null);
            }
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_instance);

        [Test]
        public void QuitAsksFirstAndHappensOnlyAfterAYes()
        {
            var quits = 0;
            _menu.QuitRequested += () => quits++;
            _menu.Describe(new ConfirmText("AGAIN?", "One", "RESTART"), new ConfirmText("LEAVE?", "Two", "LEAVE"));
            Click("Quit");
            var dialog = _menu.GetComponentInChildren<ConfirmDialog>(true);
            Assert.IsTrue(dialog.IsOpen);
            Assert.AreEqual(0, quits);
            Assert.AreEqual("LEAVE?", dialog.transform.Find("Panel/Title").GetComponent<TMP_Text>().text);
            dialog.transform.Find("Panel/NO, GO BACK").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(dialog.IsOpen);
            Assert.AreEqual(0, quits);
            Click("Quit");
            dialog.transform.Find("Panel/Accept").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(1, quits);
        }

        private void Click(string label)
        {
            foreach (var button in _menu.GetComponentsInChildren<Button>(true))
            {
                if (button.name == label)
                {
                    button.onClick.Invoke();
                    return;
                }
            }

            Assert.Fail(label);
        }
    }
}
