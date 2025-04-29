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
        private int _gotItemThreshold;
        public RewardCalculator(Player player) {
            _player = player;
            _positionTrackingWindowSize = 20;
            _oldX = new float[_positionTrackingWindowSize];
            _oldY = new float[_positionTrackingWindowSize];
            _positionTrackingIndex = 0;
            _distanceThreshold = 12; //a bit more than 5 in x and y direction
            _gotItemThreshold = 0;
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

        private bool WonGame(GameState gameState) {
            return gameState == GameState.GameOver && _player.GetShip().IsReady;
        }

        /*
        Work in progress: 
        
        private bool GotRelevantItem() {
            return _player.GotItem && this.IsRelevantItem( (int) _player.GottenItem);
        }

        // returns true if the item was relevant for the current delta-orderlist
        private bool IsRelevantItem(int item) {
            foreach (var orderItem in _currentState.OrderList) { //remember this OrderList is an int array
                if(item == orderItem) {
                    return true;
                } 
                else if (this.IsRequiredItem(item, orderItem)) {
                    return true;
                }
            }
        }

        private bool IsRequiredItem(int subItem, int item) {
            switch(item)
            {
                case 4:
                    if (subItem == 3 || subItem == 2 || subItem == 1) {
                    return true;
                }
                    break;
                case 5:
                    break;
            }
            return false;
        }
        */

        private bool GotItem() {
            _gotItemThreshold += 1;
            if(_gotItemThreshold > 200 && _player.GotItem) {
                _gotItemThreshold = 0;
                return true;
            }
            return false;
        }


        public float CalculateReward(GameState gameState)  {
            
            if(_currentInputs is null) { 
                return 0f;
            }

            float total_reward = 0f;
            // punish not moving 
            // if(!(_currentInputs.Up || _currentInputs.Down || _currentInputs.Left || _currentInputs.Right)) { total_reward -= 0.1f; }
            
            //reward progress on main goal
            if(OrderlistProgress()) { total_reward += 12; }

            // punish inefficient paths
            if(MinDistanceNotCovered()) { total_reward -= 0.1f; }

            // reward picking up items (only every 200 timesteps)
            // if(GotItem()) { total_reward += 2;}

            if(WonGame(gameState)) { total_reward += 200f; }
            
            return total_reward;
        }
    }
}