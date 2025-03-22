using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using static GameLab.ConfigurationManager;

namespace GameLab
{
    public class Player : MovingCharacter
    {
        // Player's index (used for gamepad input)
        public PlayerIndex _playerIndex { get; private set; }
        private IPlayerInputWrapper _playerInput;

        protected override float MaxVelocity
        {
            get
            {
                if (_dashing)
                {
                    return ConfigurationManager.GetConfig().DashMaxVelocity;
                }
                else
                {
                    return ConfigurationManager.GetConfig().MaxPlayerVelocity;
                }
            }
        }

        protected override float Acceleration
        {
            get
            {
                if (_dashing)
                {
                    return ConfigurationManager.GetConfig().DashAcceleration;
                }
                else
                {
                    return ConfigurationManager.GetConfig().PlayerAcceleration;
                }
            }
        }

        protected override float Deceleration
        {
            get
            {
                if (_dashing)
                {
                    return ConfigurationManager.GetConfig().DashDeceleration;
                }
                else
                {
                    return ConfigurationManager.GetConfig().PlayerDeceleration;
                }
            }
        }

        protected override float HitboxRadius
        {
            get
            {
                return ConfigurationManager.GetConfig().PlayerHitboxRadius;
            }
        }


        float _spriteScale;

        // Team the player is a member of
        public Team Team { get; set; }

        // Player inventory
        public Item[] Inventory { get; } = new Item[3];
        // Index of the currently selected item in the inventory
        private int _inventoryIndex = 0;
        
        private WinCondition winCondition;
        // Manage dashing
        private float _dashStartTime = 0;
        private bool _dashing = false;

        // Focussed building
        private InteractiveBuilding _focussedBuilding = null;

        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team, GameLabGame game, GraphicsDevice graphics)
            : base(game, new Vector2(0, 0))
        {
            Location = new Vector2(HitboxRadius, HitboxRadius);
            _playerIndex = playerIndex;
            winCondition = game.winCondition;
            Team = team;
            team.AddPlayer(this);
            
            for (int i = 0; i < Inventory.Length; i++)
            {
                Inventory[i] = Item.None;
            }

            if (GamePad.GetState(_playerIndex).IsConnected)
            {
                _playerInput = new GamePadWrapper(_playerIndex);
            }
            else
            {
                _playerInput = new KeyboardInputWrapper();
            }
        }

        /**
         * Update the player.
         * Needs to be called in the GameLabGame.Update method.
         */
        public void Update(GameTime gameTime)
        {
            _playerInput.Update(gameTime);


            this.UpdateInventoryIndex(gameTime);
            this.UpdateDash(gameTime);
            base.UpdateLocation(gameTime, _playerInput.MovementDirection);
            this.UpdateBuildingInteraction(gameTime);
        }

        /**
         * Draw the player.
         * Needs to be called in the GameLabGame.Draw method.
         */
        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            if (Team == _game.TeamBlue)
            {
                Art.TeamBlueShader.CurrentTechnique.Passes[0].Apply();
            }

            spriteBatch.Draw(
                Art.Pirate,
                new Vector2(
                    Location.X - Art.Pirate.Width / 2,
                    Location.Y - Art.Pirate.Height
                ),
                Color.White
            );
        }

        /** 
         * Draw the player's inventory.
         */
        public void DrawInventory(SpriteBatchWrapper spriteBatch, Vector2 location)
        {
            for (int i = 0; i < Inventory.Length; i++)
            {
                ItemDrawer.Draw(
                    spriteBatch,
                    Inventory[i],
                    location + new Vector2((int)(HitboxRadius * (i + 1f)), 0),
                    i == _inventoryIndex
                );
            }
        }

        /**
         * Handle player's dashing.
         */
        private void UpdateDash(GameTime gameTime)
        {
            Config config = ConfigurationManager.GetConfig();

            double totalSeconds = gameTime.TotalGameTime.TotalSeconds;

            // Start dashing
            if (
                _playerInput.DashPressed() &&
                totalSeconds - _dashStartTime > config.DashCooldown
            )
            {
                _dashing = true;
                _dashStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            }
            // Stop dashing
            if (totalSeconds - _dashStartTime > config.DashDuration)
            {
                _dashing = false;
            }
        }

        /**
         * Update the player's inventory index.
         */
        private void UpdateInventoryIndex(GameTime gameTime)
        {
            if (_playerInput.InventoryLeftPressed())
            {
                _inventoryIndex = (_inventoryIndex - 1 + Inventory.Length) % Inventory.Length;
            }
            if (_playerInput.InventoryRightPressed())
            {
                _inventoryIndex = (_inventoryIndex + 1) % Inventory.Length;
            }
        }

        public int GetInventoryIndex(){
            return _inventoryIndex;
        }

        /**
         * Handle player's interaction with buildings.
         */
        private void UpdateBuildingInteraction(GameTime gameTime)
        {
            // Find buildings
            int squareX = (int)(Location.X / _game.SquareSize);
            int squareY = (int)(Location.Y / _game.SquareSize);

            float minDistance = float.MaxValue;
            InteractiveBuilding closestInteractiveBuilding = null;

            int playerRange = ConfigurationManager.GetConfig().PlayerRange;

            for (int deltaY = -playerRange; deltaY <= playerRange; deltaY++)
            {
                for (int deltaX = -playerRange; deltaX <= playerRange; deltaX++)
                {
                    int x = squareX + deltaX;
                    int y = squareY + deltaY;

                    // Ignore square that the player is on 
                    if (deltaX == 0 && deltaY == 0)
                    {
                        continue;
                    }

                    // Bounds checks
                    if (x < 0 || x >= _game.Map.GetLength(1) || y < 0 || y >= _game.Map.GetLength(0))
                    {
                        continue;
                    }

                    // Compute distance from location to center of the square
                    float distance = Vector2.DistanceSquared(
                        Location,
                        new Vector2(
                            x * _game.SquareSize + _game.SquareSize / 2,
                            y * _game.SquareSize + _game.SquareSize / 2
                        )
                    );

                    // Check if the building is closer than the current closest building
                    if (distance < minDistance)
                    {
                        Building building = _game.Map[y, x];

                        if (building is InteractiveBuilding interactiveBuilding)
                        {
                            minDistance = distance;
                            closestInteractiveBuilding = interactiveBuilding;
                        }
                    }
                }
            }

            _focussedBuilding = closestInteractiveBuilding;

            // Stop if there is no building to interact with
            if (closestInteractiveBuilding == null)
            {
                return;
            }

            // Focus building 
            closestInteractiveBuilding.Focused = true;

            // Handle interactions with item source buildings
            if (closestInteractiveBuilding is ItemSourceBuilding itemSourceBuilding)
            {
                if (_playerInput.PickUpDown())
                {
                    itemSourceBuilding.Interact(gameTime, this);
                }
            }

            // Handle interactions with lobby ship
            if (closestInteractiveBuilding is LobbyShip lobbyShip)
            {
                if (_playerInput.ToggleJoinShipPressed())
                {
                    if (Team != lobbyShip.Team)
                    {
                        Team.RemovePlayer(this);
                        lobbyShip.Team.AddPlayer(this);
                        Team = lobbyShip.Team;
                    }
                    else
                    {
                        // TODO: Handle case where player is already in the team
                        _playerInput.Rumble(gameTime, 0.2f);
                    }
                }
            }

            // Handle interactions with workshops
            if (closestInteractiveBuilding is Workshop workshop)
            {
                // Handle dropping off
                if (_playerInput.DropOffPressed())
                {
                    bool droppedOff = workshop.DropOff(gameTime, this, Inventory[_inventoryIndex]);
                    
                    if (droppedOff)
                    {
                        Inventory[_inventoryIndex] = Item.None;
                        SoundManager.PlaySound("itemDrop");
                        _inventoryIndex = (_inventoryIndex - 1 + Inventory.Length) % Inventory.Length;
                    }
                    else
                    {
                        _playerInput.Rumble(gameTime, 0.2f);
                    }
                }

                // Handle picking up
                if (_playerInput.PickUpPressed())
                {
                    if (InventoryFull())
                    {
                        // TODO: Handle full inventories (for now vibrate)
                        _playerInput.Rumble(gameTime, 0.2f);
                    }
                    else
                    {
                        Item item = workshop.PickUp(this);
                        if (item != Item.None)
                        {
                            GiveItem(gameTime, item);

                        }
                        else
                        {
                            // TODO> Handle case where workshop has no items to pick up
                            _playerInput.Rumble(gameTime, 0.2f);
                        }
                    }
                }
            }

            // Handle interactions with the ship
            if (closestInteractiveBuilding is Ship ship)
            {
                // Handle dropping off
                if (_playerInput.DropOffPressed())
                {
                    if(_game.GameState == GameState.Lobby){
                        Team = ship.TeamIndex == 0? _game.TeamRed : _game.TeamBlue;
                        _game.UI.UpdateLobby();
                    }
                    else if (_game.GameState == GameState.InGame)
                    {
                        Item toDrop = Inventory[_inventoryIndex];
                        bool droppedOff = ship.DropOff(gameTime, this, toDrop);

                        if (droppedOff)
                        {
                            winCondition.CheckWin(Team);
                            Inventory[_inventoryIndex] = Item.None;
                            SoundManager.PlaySound("itemDrop");
                            _inventoryIndex = (_inventoryIndex - 1 + Inventory.Length) % Inventory.Length;
                        }
                        else
                        {
                            _playerInput.Rumble(gameTime, 0.2f);
                        }
                    // we chack here Item Per Item
                   }
                }

                
            }
        }

        /**
         * Give player an item.
         */
        public void GiveItem(GameTime gameTime, Item item)
        {
            for (int i = 0; i < Inventory.Length; i++)
            {
                int index = (i + _inventoryIndex) % Inventory.Length;
                if (Inventory[index] == Item.None)
                {
                    Inventory[index] = item;
                    _inventoryIndex = index;
                    SoundManager.PlaySound("itemPickUp");
                    return;
                }
            }

            // TODO: Handle case where inventory is full (for now vibrate)
            _playerInput.Rumble(gameTime, 0.2f);
        }

        /**
         * Check if the player's inventory is full.
         */
        public bool InventoryFull()
        {
            for (int i = 0; i < Inventory.Length; i++)
            {
                if (Inventory[i] == Item.None)
                {
                    return false;
                }
            }

            return true;
        }

    }
}
