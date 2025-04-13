using Microsoft.Xna.Framework;
namespace GameLab
{
    public class RewardCalculator
    {
        private Player _player;
        private BotState _oldState;
        private BotState _currentState;

        public RewardCalculator(Player player) {
            _player = player;
        }

        public float CalculateReward(Player player) {return 0f; }
    }
}