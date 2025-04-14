using System.Collections.Generic;
using Microsoft.Xna.Framework;
namespace GameLab
{
    public class RewardCalculator
    {
        private Player _player;
        private BotState _oldState;
        private BotState _currentState;
        private BotResponse _oldInputs;
        private BotResponse _currentInputs;

        public RewardCalculator(Player player) {
            _player = player;
        }

        public void UpdateState(BotState botState) {
            _oldState = _currentState;
            _currentState = botState;
        }

        public void UpdateInputs(BotResponse inputs) {
            _oldInputs = _currentInputs;
            _currentInputs = inputs;
        }

        private bool OrderlistProgress() {
            if(_oldState is null) {
                return false;
            }
            return _currentState.OrderList != _oldState.OrderList;
        }

        public float CalculateReward()  {
            if(_currentInputs is null) { 
                return 0f;
            }
            float total_reward = 0f;
            if(!(_currentInputs.Up || _currentInputs.Down || _currentInputs.Left || _currentInputs.Right)) {
                total_reward = total_reward - 0.1f; // punish not moving
            }
            if(OrderlistProgress()) {
                total_reward += 10;
            }
            return total_reward;
        }
    }
}