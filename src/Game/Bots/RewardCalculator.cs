using System;
using System.Linq;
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
        private float[] _oldX;
        private float[] _oldY;
        private int _positionTrackingIndex;
        private int _positionTrackingWindowSize;
        private int _distanceThreshold;
        public RewardCalculator(Player player) {
            _player = player;
            _positionTrackingWindowSize = 20;
            _oldX = new float[_positionTrackingWindowSize];
            _oldY = new float[_positionTrackingWindowSize];
            _positionTrackingIndex = 0;
            _distanceThreshold = 8; //a bit more than 5 in x and y direction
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
            return !(_currentState.OrderList.SequenceEqual(_oldState.OrderList));
        }

        private bool MinDistanceNotCovered() {
            if(_currentState is null) {
                return false;
            }
            _oldX[_positionTrackingIndex] = _currentState.X;
            _oldY[_positionTrackingIndex] = _currentState.Y;
            _positionTrackingIndex = (_positionTrackingIndex + 1) % _positionTrackingWindowSize;
            if(_oldX[_positionTrackingIndex] != 0) { //therefore it's also non 0 for y
                float distanceTraveled = (float)Math.Sqrt(Math.Pow(_currentState.X - _oldX[_positionTrackingIndex], 2) + 
                Math.Pow(_currentState.Y - _oldY[_positionTrackingIndex], 2));
                if(distanceTraveled < _distanceThreshold) {
                    return true;
                }
            }
            return false;
        }


        public float CalculateReward()  {
            if(_currentInputs is null) { 
                return 0f;
            }
            float total_reward = 0f;
            if(!(_currentInputs.Up || _currentInputs.Down || _currentInputs.Left || _currentInputs.Right)) {
                total_reward -= 0.1f; // punish not moving
            }
            if(OrderlistProgress()) {
                total_reward += 10; //reward progress on main goal
            }
            if(MinDistanceNotCovered()) {
                total_reward -= 0.2f; // punish inefficient paths
            }
            return total_reward;
        }
    }
}