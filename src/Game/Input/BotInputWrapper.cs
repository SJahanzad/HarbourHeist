using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace GameLab
{
    public class BotInputWrapper : IPlayerInputWrapper
    {
        private BotResponse _currentState;
        private BotResponse _oldState;

        public BotInputWrapper(PlayerIndex playerIndex) { } 
        public BotInputWrapper() { } 

        public bool Connected => true;

        public Vector2 MovementDirection
        {
            get
            {
                Vector2 direction = Vector2.Zero;

                if (_currentState.Down)
                {
                    direction.Y -= 1;
                }
                if (_currentState.Up)
                {
                    direction.Y += 1;
                }
                if (_currentState.Left)
                {
                    direction.X -= 1;
                }
                if (_currentState.Right)
                {
                    direction.X += 1;
                }

                if (direction != Vector2.Zero)
                    direction.Normalize();

                return direction;
            }
        }
        
        public Direction GetMovementDirection()
        {
            if(_currentState.Up) { return Direction.Up; }
            else if(_currentState.Down) { return Direction.Down; }
            else if(_currentState.Right) { return Direction.Right; }
            else if(_currentState.Left) { return Direction.Left; }
            else { return Direction.None; }
        }

        public void UpdateState(BotResponse botResponse) {
            _oldState = _currentState;
            _currentState = botResponse;
        }
        public void Update(GameTime gameTime)
        {
            float curTime = (float) gameTime.TotalGameTime.TotalSeconds;

            // Manage Inventory
            if(InventoryLeftPressed() || InventoryRightPressed())
            {
                _showInventory = true;
                _inventoryStart = curTime;
            }

            // Hide inventory
            if(_showInventory == true)
            {
                if(curTime - _inventoryStart > ConfigurationManager.GetConfig().UI.InventoryOpenDuration)
                {
                    _showInventory = false;
                }
            }
        }
        
        public bool DropOffPressed()
        {
            return _currentState.DropItem && !_currentState.DropItem;
        }
        public bool DropOffDown()
        {
            return _currentState.DropItem;
        }
        public bool PickUpPressed()
        {
            return _currentState.PickupItem && !_currentState.PickupItem;
        }
        public bool PickUpDown()
        {
            return _currentState.PickupItem;
        }

        public bool DashPressed()
        {
            return _currentState.Dash;
        }


        private float _inventoryStart = 0;
        private bool _showInventory;
        public bool ShowInventory(){
            return _showInventory;
        }
        public bool InventoryLeftPressed()
        {
            return _currentState.InventoryLeft;
        }
        public bool InventoryRightPressed()
        {
            return _currentState.InventoryRight;
        }

        public bool UsePowerUpPressed()
        {
            return _currentState.UsePowerup;
        }

        public void Rumble(GameTime gameTime, float duration) {}

        // bots can currently not manage the lobby
        public bool ToggleJoinShipPressed()
        {
            return false;
        }

        // bots currently not allowed to use menu
        public bool MenuUpPressed()
        {
            return false;
        }

        public bool MenuDownPressed()
        {
            return false;
        }

        public bool MenuSelectPressed()
        {
            return false;
        }

        public bool MenuBackPressed()
        {
            return false;
        }
    }

    public class BotResponse {
        public bool Up;
        public bool Down;
        public bool Left;
        public bool Right;
        public bool Dash;
        public bool PickupItem;
        public bool DropItem;
        public bool UsePowerup;
        public bool InventoryLeft;
        public bool InventoryRight;

        public override string ToString()
        {
            return $"Movement: [{Up}, {Down}, {Left}, {Right}, {Dash}, {PickupItem}, {DropItem}, {UsePowerup}, {InventoryLeft}, {InventoryRight}";
        }
    }
}