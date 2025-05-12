namespace GameLab
{
    public enum GameState
    {
        NotStarted,
        MainMenu,
        Lobby,
        Paused,
        InGame,
        GameOver,
        Tutorial,
        TutorialLobby,
        TutorialWorkshop,
        TutorialPowerup
    }

    public static class GameStateExtensions
    {
        public static bool IsTutorial(this GameState gameState)
        {
            return gameState == GameState.Tutorial || gameState == GameState.TutorialLobby || gameState == GameState.TutorialWorkshop || gameState == GameState.TutorialPowerup;
        }
    }
}
