using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Animations;
using MonoGame.Extended.Graphics;
using static GameLab.ConfigurationManager;

namespace GameLab
{
    public class Player : MovingCharacter
    {
        // Player's index (used for gamepad input)
        public PlayerIndex _playerIndex { get; private set; }
        private IPlayerInputWrapper _playerInput;
        private int _playerNumber;

        protected override float MaxVelocity
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var maxVelocity = config.MaxPlayerVelocity;

                if (_dashing)
                {
                    maxVelocity *= config.DashMaxVelocityFactor;
                }
                if (PowerUpManager.ActivePowerUp == PowerUp.Speed)
                {
                    maxVelocity *= config.PowerUp.Speed.Factor;
                }

                return maxVelocity;
            }
        }

        protected override float Acceleration
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var acceleration = config.PlayerAcceleration;

                if (_dashing)
                {
                    acceleration *= config.DashAccelerationFactor;
                }
                if (PowerUpManager.ActivePowerUp == PowerUp.Speed)
                {
                    acceleration *= config.PowerUp.Speed.Factor;
                }
                return acceleration;
            }
        }

        protected override float Deceleration
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var deceleration = config.PlayerDeceleration;
                
                if (_dashing)
                {
                    deceleration *= config.DashDecelerationFactor;
                }
                if (PowerUpManager.ActivePowerUp == PowerUp.Speed)
                {
                    deceleration *= config.PowerUp.Speed.Factor;
                }
                return deceleration;
            }
        }

        protected override float HitboxRadius
        {
            get
            {
                return ConfigurationManager.GetConfig().PlayerHitboxRadius;
            }
        }

        // Team the player is a member of
        public Team Team { get; set; }

        // Player inventory
        public Item[] Inventory { get; } = new Item[3];

        // Index of the currently selected item in the inventory
        private int _inventoryIndex = 0;

        // Manage dashing
        private float _dashStartTime = 0;
        private bool _dashing = false;

        // Collected power-up
        public PowerUpManager PowerUpManager { get; } = new PowerUpManager();

        // Focussed building
        private InteractiveBuilding _focussedBuilding = null;

        // Animation
        private AnimationState AnimationState { get; set; }
        private AnimatedSprite AnimatedSprite {get; set; }

        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team, GameLabGame game, GraphicsDevice graphics)
            : base(game, new Vector2(0, 0))
        {
            AnimationState = AnimationState.Idle;
            Location = new Vector2(HitboxRadius, HitboxRadius);
            _playerIndex = playerIndex;
            Team = team;
            team.AddPlayer(this);

            switch (_playerIndex)
            {
                case PlayerIndex.One:
                    _playerNumber = 1;
                    break;
                case PlayerIndex.Two:
                    _playerNumber = 2;
                    break;
                case PlayerIndex.Three:
                    _playerNumber = 3;
                    break;
                case PlayerIndex.Four:
                    _playerNumber = 4;
                    break;
            }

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
            AnimatedSprite = new AnimatedSprite(Team.TeamNumber == 0 ? Art.darkPirate : Art.lightPirate, "idle");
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
            this.UpdatePowerUpInteraction(gameTime);

            if (!_playerInput.IsMoving() && AnimationState == AnimationState.Walk)
            {
                AnimationState = AnimationState.Idle;
                AnimatedSprite.SetAnimation("idle");
            }
            else if (_playerInput.IsMoving() && AnimationState == AnimationState.Idle)
            {
                AnimationState = AnimationState.Walk;
                AnimatedSprite.SetAnimation("walk");
            }

            AnimatedSprite.Update(gameTime);
        }

        /**
         * Draw the player.
         * Needs to be called in the GameLabGame.Draw method.
         */
        public void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            spriteBatch._spriteBatch.Draw(
                AnimatedSprite,
                new Vector2(
                    Location.X - 32 / 2,
                    Location.Y - 32
                ),
                0,
                Vector2.One
            );

            DrawNametag(spriteBatch);
            DrawInventory(spriteBatch);
        }

        // Draw Nametag
        private void DrawNametag(SpriteBatchWrapper spriteBatch)
        {
            if (_playerInput.ShowInventoryPressed()) return;

            string playerName = "P" + _playerNumber;
            float scale = 1f;
            Vector2 textSize = Art.Font.MeasureString(playerName) * scale;
            Vector2 backgroundSize = textSize*1.2f;

            Vector2 textLoc = new(
                Location.X - textSize.X / 2,
                Location.Y - Constants.TileSize*1.5f//32 - 20 * scale
            );
            spriteBatch.Draw(
                Art.Pixel,
                new Rectangle(
                    (int) (textLoc.X - (backgroundSize.X - textSize.X) / 2),
                    (int) (textLoc.Y - (backgroundSize.Y - textSize.Y) / 2),
                    (int) backgroundSize.X,
                    (int) backgroundSize.Y
                ),
                new Color(0, 0, 0, 150)
            );
            spriteBatch.DrawString(
                Art.Font,
                playerName,
                textLoc,
                Color.White,
                0,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0
            );
        }

        /** 
         * Draw the player's inventory.
         */
        private void DrawInventory(SpriteBatchWrapper spriteBatch)
        {
            if (!_playerInput.ShowInventoryPressed()) return;

            
            Vector2 inventorySize = new Vector2(3*ItemDrawer.ITEM_ICON_HEIGHT, ItemDrawer.ITEM_ICON_HEIGHT);
            Vector2 inventoryLocation = Location - new Vector2(inventorySize.X/2, inventorySize.Y*2);

            for (int i = 0; i < Inventory.Length; i++)
            {
                //Location for the currently drawn inventory slot
                inventoryLocation.X += HitboxRadius/2;

                ItemDrawer.Draw(
                    spriteBatch,
                    Inventory[i],
                    inventoryLocation + new Vector2((int)(ItemDrawer.ITEM_ICON_HEIGHT * i), 0),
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

        /**
         * Interact with power-ups on the floor.
         */
        private void UpdatePowerUpInteraction(GameTime gameTime)
        {
            PowerUpManager.Update(gameTime);

            // Check if player is close enough to a power-up to collect it
            var powerUps = _game.PowerUpsToCollect;
            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;
            var config = ConfigurationManager.GetConfig();

            // Check if player is close enough to a power-up to collect it
            foreach (var powerUp in powerUps)
            {
                if (!PowerUpManager.CanCollectPowerUp())
                {
                    break;
                }

                if (powerUp.CurrentState == PowerUpToCollect.State.OnFloor)
                {
                    if (Vector2.DistanceSquared(Location, powerUp.Location) < HitboxRadius * HitboxRadius)
                    {
                        var collected = PowerUpManager.CollectPowerUp(powerUp.PowerUp);

                        if (collected)
                        {
                            powerUp.Collect();
                        }
                    }
                }
            }


            // Check if player wants to use power-up 
            if (_playerInput.UsePowerUpPressed())
            {
                var powerUpUsed = PowerUpManager.UsePowerUp(gameTime);

                if (powerUpUsed == PowerUp.InventoryUnion)
                {
                    // Inventory union was used
                    var itemSelected = Inventory[_inventoryIndex];

                    if (itemSelected != Item.None)
                    {
                        Team.GetTeamMate(this).GiveItem(gameTime, itemSelected);
                        Inventory[_inventoryIndex] = Item.None;
                        _inventoryIndex = (_inventoryIndex - 1 + Inventory.Length) % Inventory.Length;
                    }
                    else
                    {
                        PowerUpManager.PowerUpUsesLeft++;

                        // Vibrate
                        _playerInput.Rumble(gameTime, 0.2f);
                    }
                }
            }
        }

        // TODO: Use property  
        public int GetInventoryIndex()
        {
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
                if (_playerInput.PickUpPressed())
                {
                    GiveItem(gameTime, itemSourceBuilding.Item);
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
                    Item toDrop = Inventory[_inventoryIndex];
                    bool droppedOff = ship.DropOff(gameTime, this, toDrop);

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

        /**
         * Equals method for the Player class.
         */
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (obj == this)
            {
                return true;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            Player other = (Player)obj;
            return other._playerIndex == _playerIndex;
        }

        /**
         * Get the hash code of the player.
         */
        public override int GetHashCode()
        {
            return _playerIndex.GetHashCode();
        }
    }
}
