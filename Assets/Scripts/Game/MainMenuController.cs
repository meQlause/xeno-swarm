using ALS.Core;
using ALS.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class MainMenuController : MonoBehaviour
    {
        private const string DefaultBestWaveKey = "BestWave";

        [SerializeField]
        private GameData _data;

        private void Start()
        {
            var view = MainMenuView.Create(transform);
            var key = _data != null ? _data.BestWaveKey : DefaultBestWaveKey;
            view.SetBestWave(GameModeRules.BestWaveLabel(PlayerPrefs.GetInt(key, 0)));
            view.SinglePlayerPressed += () => SceneManager.LoadScene(GameModeRules.SceneFor(GameModeKind.SinglePlayer));
            view.WavePressed += () => SceneManager.LoadScene(GameModeRules.SceneFor(GameModeKind.Wave));
            view.QuitPressed += Application.Quit;
        }
    }
}
