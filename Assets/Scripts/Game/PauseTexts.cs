using ALS.UI;

namespace ALS.Game
{
    public static class PauseTexts
    {
        private const string RestartTitle = "RESTART?";
        private const string QuitTitle = "QUIT TO MENU?";
        private const string RestartAccept = "YES, RESTART";
        private const string QuitAccept = "YES, QUIT";

        public static ConfirmText WaveRestart => new ConfirmText(
            RestartTitle,
            "This run ends here and won't count for your best wave.",
            RestartAccept
        );

        public static ConfirmText WaveQuit => new ConfirmText(
            QuitTitle,
            "This run ends here and won't count for your best wave.",
            QuitAccept
        );

        public static ConfirmText StoryRestart => new ConfirmText(
            "BACK TO CHECKPOINT?",
            "Your progress is saved. You start again at the last checkpoint.",
            RestartAccept
        );

        public static ConfirmText StoryQuit => new ConfirmText(
            QuitTitle,
            "Your progress is saved. Next time you start at the last checkpoint.",
            QuitAccept
        );

        public static ConfirmText CoopQuit => new ConfirmText(
            "LEAVE THE GAME?",
            "Your teammate keeps playing without you.",
            "YES, LEAVE"
        );
    }
}
