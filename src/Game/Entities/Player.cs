using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Particles.Modifiers.Interpolators;
using static GameLab.ConfigurationManager;

namespace GameLab
{
    public class Player
    {
        private GameLabGame _game;

        // Player's current velocity
        private Vector2 _velocity;
        // Player max velocity (in pixels per second)
        private float _maxVelocity;
        // Player acceleration
        private float _acceleration;
        // Player deceleration
        private float _deceleration;

        // Hitbox radius
        private float _radius;
        private float _spriteScale;

        // Player's index (used for gamepad input)
        private PlayerIndex _playerIndex;
        private IPlayerInputWrapper _playerInput;

        // Current location of the player
        public Vector2 Location { get; set; }

        // Team the player is a member of
        public Team Team { get; }

        // Player inventory
        public Item[] Inventory { get; } = new Item[3];
        // Index of the currently selected item in the inventory
        private int _inventoryIndex = 0; 

        // Manage dashing
        private float _dashStartTime = 0;

        // Focussed building
        private InteractiveBuilding _focussedBuilding = null;

        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team, GameLabGame game)
        {
            Location = new Vector2(_radius, _radius);
            _playerIndex = playerIndex;
            _velocity = Vector2.Zero;
            _game = game;

            Team = team;
            team.AddPlayer(this);

            for (int i = 0; i < Inventory.Length; i++)
            {
                Inventory[i] = Item.None;
            }

            _radius = _game.SquareSize * 0.25f;
            _spriteScale = _radius / 32 * 2;
        }

        /**
         * Initialize the player.
         * Needs to be called in the GameLabGame.Initialize method.
         */
        public void Initialize(GraphicsDevice graphics)
        {
            if (GamePad.GetState(_playerIndex).IsConnected)
            {
                _playerInput = new GamePadWrapper(_playerIndex);
            }
            else
            {
                _playerInput = new KeyboardInputWrapper();
            }

            Config config = ConfigurationManager.GetConfig();

            _maxVelocity = config.MaxPlayerVelocity;
            _acceleration = config.PlayerAcceleration;
            _deceleration = config.PlayerDeceleration;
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
            this.UpdateLocation(gameTime);
            this.UpdateBuildingInteraction(gameTime);
        }

        /**
         * Draw the player.
         * Needs to be called in the GameLabGame.Draw method.
         */
        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.Draw(
                Art.Pirate,
                new Vector2(
                    Location.X - _radius, 
                    Location.Y - _radius
                ),
                Color.White,
                _spriteScale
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
                    location + new Vector2((int) (_radius * (i + 1f)), 0),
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
                _dashStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
                _acceleration = config.DashAcceleration;
                _maxVelocity = config.DashMaxVelocity;
                _deceleration = config.DashDeceleration;
            }
            // Stop dashing
            if (totalSeconds - _dashStartTime > config.DashDuration)
            {
                _acceleration = config.PlayerAcceleration;
                _maxVelocity = config.MaxPlayerVelocity;
                _deceleration = config.PlayerDeceleration;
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

            for (int  deltaY = -playerRange; deltaY <= playerRange; deltaY++)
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
                    bool droppedOff = ship.DropOff(gameTime, this, Inventory[_inventoryIndex]);
                
                    if (droppedOff)
                    {
                        Inventory[_inventoryIndex] = Item.None;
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
         * Move the player based on the gamepad input.
         */
        private void UpdateLocation(GameTime gameTime)
        {
            Vector2 direction = _playerInput.MovementDirection;

            // Only noramlise if the direction is greater than 1
            // Allows players to move slowly by only slightly tilting the stick
            if (direction.LengthSquared() > 1)
            {
                direction.Normalize();
            }
            
            if (direction.LengthSquared() > 0)
            {
                // Apply acceleration
                _velocity += _acceleration * direction * (float) gameTime.ElapsedGameTime.TotalSeconds;

                if (_velocity.LengthSquared() > _maxVelocity * _maxVelocity)
                {
                    _velocity.Normalize();
                    _velocity *= _maxVelocity;
                }
            } 

            // Compute deceleration
            float deltaVelocity = _deceleration * (float) gameTime.ElapsedGameTime.TotalSeconds;

            if (direction.X == 0)
            {
                
                // Decelerate X
                if (_velocity.X > deltaVelocity)
                {
                    _velocity.X -= deltaVelocity;
                }
                else if (_velocity.X < -deltaVelocity)
                {
                    // Negative velocity
                    _velocity.X += deltaVelocity;
                }
                else
                {
                    // Applying deceleration would overshoot 0
                    _velocity.X = 0;
                }
            }

            if (direction.Y == 0)
            {
                // Decelerate Y
                if (_velocity.Y > deltaVelocity)
                {
                    // Positive velocity
                    _velocity.Y -= deltaVelocity;
                }
                else if (_velocity.Y < -deltaVelocity)
                {
                    // Negative velocity
                    _velocity.Y += deltaVelocity;
                }
                else
                {
                    // Applying deceleration would overshoot 0
                    _velocity.Y = 0;
                }
            }

            
            // Scale delta by velocity
            Vector2 delta = _velocity * (float) gameTime.ElapsedGameTime.TotalSeconds;

            // Calculate where to move to
            delta = ClipDelta(Location, delta);

            if (gameTime.ElapsedGameTime.TotalSeconds > 0)
                _velocity = delta / (float) gameTime.ElapsedGameTime.TotalSeconds;

            // Update location
            Location += delta;
        }

        /**
         * Clip player movement to prevent the player from moving through walls.
         */
        private Vector2 ClipDelta(Vector2 location, Vector2 delta)
        {
            int squareX = (int)(location.X / _game.SquareSize);
            int squareY = (int)(location.Y / _game.SquareSize);

            // Check collisions with edges
            if (squareX + 1 >= _game.Map.GetLength(1) || _game.Map[squareY, squareX + 1].Solid)
            {
                delta.X = Math.Min(delta.X, _game.SquareSize - (location.X % _game.SquareSize) - _radius);
            }
            if (squareX - 1 < 0 || _game.Map[squareY, squareX - 1].Solid)
            {
                delta.X = Math.Max(delta.X, -(location.X % _game.SquareSize) + _radius);
            }

            if (squareY + 1 >= _game.Map.GetLength(0) || _game.Map[squareY + 1, squareX].Solid)
            {
                delta.Y = Math.Min(delta.Y, _game.SquareSize - (location.Y % _game.SquareSize) - _radius);
            }
            if (squareY - 1 < 0 || _game.Map[squareY - 1, squareX].Solid)
            {
                delta.Y = Math.Max(delta.Y, -(location.Y % _game.SquareSize) + _radius);
            }

            // Check collisions with corners
            for (int deltaX = -1; deltaX <= 1; deltaX += 2)
            {
                for (int deltaY = -1; deltaY <= 1; deltaY += 2)
                {
                    // Check whether neighbour in direction deltaX, deltaY is solid
                    if (
                            squareX + deltaX >= _game.Map.GetLength(1) ||
                            squareX + deltaX < 0 ||
                            squareY + deltaY >= _game.Map.GetLength(0) ||
                            squareY + deltaY < 0 ||
                            _game.Map[squareY + deltaY, squareX + deltaX].Solid
                       )
                    {
                        Vector2 corner = new Vector2(
                            (squareX + Math.Max(0, deltaX)) * _game.SquareSize,
                            (squareY + Math.Max(0, deltaY)) * _game.SquareSize
                        );


                        // Check whether there is a collision with the corner
                        if (Vector2.Distance(location + delta, corner) < _radius)
                        {
                            Vector2 locationToCorner = corner - location;
                            locationToCorner.Normalize();

                            // Tangent to circle around corner with which we are colliding
                            Vector2 tangent = new Vector2(-locationToCorner.Y, locationToCorner.X);
                            tangent.Normalize();

                            float distanceToCollision = Vector2.Distance(location, corner) - _radius;

                            delta = locationToCorner * distanceToCollision + tangent * Vector2.Dot(delta, tangent);
                        }
                    }
                }


            }

            return delta;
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
