using ALS.Core;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class WorkbenchFlow
    {
        private readonly GameStateMachine _states;
        private readonly StoryUi _ui;
        private readonly ChapterDirector _chapter;
        private readonly SkillScreenPresenter _presenter;
        private Workbench[] _benches;

        public WorkbenchFlow(
            GameStateMachine states,
            StoryUi ui,
            ChapterDirector chapter,
            SkillScreenPresenter presenter
        )
        {
            _states = states;
            _ui = ui;
            _chapter = chapter;
            _presenter = presenter;
            ui.Hud.InteractPressed += Open;
            ui.Screen.Closed += Close;
        }

        public void Bind(Workbench[] benches, Transform player)
        {
            _benches = benches;
            foreach (var bench in benches)
            {
                bench.Bind(player);
                bench.PresenceChanged += _ => RefreshPrompt();
            }
        }

        private void RefreshPrompt()
        {
            var isNear = false;
            foreach (var bench in _benches)
            {
                isNear |= bench.IsInside;
            }

            _ui.Hud.ShowInteract(isNear);
        }

        private void Open()
        {
            if (!_states.TryEnter(GameState.Workbench))
            {
                return;
            }

            _ui.Hud.ShowInteract(false);
            _presenter.Refresh();
            _ui.Screen.Open();
        }

        private void Close()
        {
            _ui.Screen.Close();
            _states.TryEnter(GameState.Playing);
            _chapter.SaveProgress();
            RefreshPrompt();
        }
    }
}
