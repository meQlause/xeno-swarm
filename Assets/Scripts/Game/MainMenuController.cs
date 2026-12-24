using System;
using ALS.Core;
using ALS.Net;
using ALS.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public class MainMenuController : MonoBehaviour
    {
        private const string DefaultBestWaveKey = "BestWave";
        private const string JoiningStatus = "Joining...";

        private CoopEntryView _coop;

        [SerializeField]
        private GameData _data;

        [SerializeField]
        private NetLaunchData _netDefaults;

        private void Start()
        {
            if (
                NetLaunchParser.Parse(Environment.GetCommandLineArgs(), _netDefaults.ToLaunch()).Mode != NetMode.Offline
            )
            {
                SceneManager.LoadScene(GameModeRules.SceneFor(GameModeKind.Wave));
                return;
            }

            var view = MainMenuView.Create(transform);
            var key = _data != null ? _data.BestWaveKey : DefaultBestWaveKey;
            view.SetBestWave(GameModeRules.BestWaveLabel(PlayerPrefs.GetInt(key, 0)));
            view.SetStoryDetail(StoryCampaign.ContinueLabel());
            view.SinglePlayerPressed += StoryCampaign.Continue;
            view.WavePressed += () => SceneTravel.Load(GameModeRules.SceneFor(GameModeKind.Wave));
            view.QuitPressed += Application.Quit;
            view.CoopPressed += OpenCoop;
            _coop = CoopEntryView.Create(transform);
            _coop.ConnectPressed += JoinCoop;
            _coop.BackPressed += _coop.Hide;
        }

        private void OpenCoop()
        {
            var last = NetLaunchPrefs.LoadLast(_netDefaults.ToLaunch());
            _coop.Show(last.Address, last.Port.ToString());
        }

        private void JoinCoop(string addressText, string portText)
        {
            var entry = CoopEntryRules.Validate(addressText, portText, _netDefaults.ToLaunch().Port);
            if (!entry.IsValid)
            {
                _coop.SetStatus(entry.Message, true);
                return;
            }

            NetLaunchPrefs.QueueClient(entry.Address, entry.Port);
            _coop.SetStatus(JoiningStatus, false);
            SceneTravel.Load(GameModeRules.SceneFor(GameModeKind.Wave));
        }
    }
}
