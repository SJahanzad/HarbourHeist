using System.Collections.Generic;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Graphics;
using static GameLab.ConfigurationManager;

namespace GameLab
{
    public class Player : MovingCharacter
    {
        // Player's index (used for gamepad input)
        public PlayerIndex _playerIndex { get; private set; }
        private IPlayerInputWrapper _playerInput;
        private bool _isUsingGamepad;
        public int _playerNumber;

        private string _character;

        public bool GotItem;
        public Item GottenItem;
        public bool IsActive { get; set; } = false;

        protected string Character {
            get
            {
                if (_character != null) {
                    return _character;
                }
                var config = GetConfig();
                if (_playerIndex == PlayerIndex.One || _playerIndex == PlayerIndex.Three)
                {
                    _character = config.Player.PlayerCharacters[0];
                }
                else
                {
                    _character = config.Player.PlayerCharacters[1];
                }
                return _character;
            }
        }

        protected float DashCooldown 
        {
            get
            {
                return ConfigurationManager.GetConfig().Player.Dash.Cooldown;
            }
        }

        protected override float MaxSpeed
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var maxSpeed = config.Player.MaxSpeed;
                var character = config.Player.Characters[Character];

                if (character != null && character.ContainsKey("maxSpeed"))
                {
                    maxSpeed = (float)character["maxSpeed"];
                }
                if (_dashing)
                {
                    maxSpeed *= config.Player.Dash.MaxSpeedMultiplier;
                }
                if (PowerUpManager.ActivePowerUp == PowerUp.Speed)
                {
                    maxSpeed *= config.PowerUp.Speed.Factor;
                }

                return maxSpeed;
            }
        }

        protected override float MaxForce
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var maxForce = config.Player.MaxForce;
                var character = config.Player.Characters[Character];

                if (character != null && character.ContainsKey("maxForce"))
                {
                    maxForce = (float)character["maxForce"];
                }
                if (_dashing)
                {
                    maxForce *= config.Player.Dash.MaxForceMultiplier;
                }
                if (PowerUpManager.ActivePowerUp == PowerUp.Speed)
                {
                    maxForce *= config.PowerUp.Speed.Factor;
                }
                return maxForce;
            }
        }

        protected override float HitboxRadius
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var hitboxRadius = config.Player.HitboxRadius;
                var character = config.Player.Characters[Character];
                if (character != null && character.ContainsKey("playerHitboxRadius"))
                {
                    hitboxRadius = (float)character["playerHitboxRadius"];
                }
                return hitboxRadius;
            }
        }

        protected int InventorySize
        {
            get
            {
                var config = GetConfig();
                int inventorySize = config.Player.InventorySize;
                var character = config.Player.Characters[Character];
                if (character != null && character.ContainsKey("inventorySize"))
                {
                    inventorySize = (int)character["inventorySize"];
                }
                return inventorySize;
            }
        }

        protected override float CoefficientOfRestitution
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var coefficientOfRestitution = config.Player.CoefficientOfRestitution;
                return coefficientOfRestitution;
            }
        }

        protected override float StoppingTime
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var stoppingTime = config.Player.StoppingTime;
                var character = config.Player.Characters[Character];
                if (character != null && character.ContainsKey("stoppingTime"))
                {
                    stoppingTime = (float)character["stoppingTime"];
                }
                return stoppingTime;
            }
        }

        protected override float Mass
        {
            get
            {
                var config = ConfigurationManager.GetConfig();
                var mass = config.Player.Mass;
                var character = config.Player.Characters[Character];
                if (character != null && character.ContainsKey("mass"))
                {
                    mass = (float)character["mass"];
                }
                return mass;
            }
        }

        // Team the player is a member of
        public Team Team { get; set; }

        // Player inventory
        public Item[] Inventory { get; set; }

        // Index of the currently selected item in the inventory
        private int _inventoryIndex = 0;

        // Manage dashing
        private float _dashStartTime = -1000;
        private bool _dashing = false;
        private bool _dashingIsCoolingDown = false;

        // Manage stun
        private float _stunStartTime = 0;
        private int _stunDuration = 0;

        // Collected power-up
        public PowerUpManager PowerUpManager { get; } = new PowerUpManager();

        // Focussed building
        private InteractiveBuilding _focusedBuilding = null;

        // Animation
        private AnimationState AnimationState { get; set; }
        private AnimatedSprite AnimatedSprite {get; set; }
        public float layer;

        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team, GameLabGame game, GraphicsDevice graphics, bool rlMode)
            : base(game)
        {
            AnimationState = AnimationState.Idle;
            _playerIndex = playerIndex;
            Team = team;
            Inventory = new Item[InventorySize];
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

            layer = 0.5f;

            for (int i = 0; i < Inventory.Length; i++)
            {
                Inventory[i] = Item.None;
            }

            if (GamePad.GetState(_playerIndex).IsConnected)
            {
                _playerInput = new GamePadWrapper(_playerIndex);
                _isUsingGamepad = true;
            }
            else if (rlMode && (_playerIndex == PlayerIndex.Three || _playerIndex == PlayerIndex.Four)) {
                _playerInput = new BotInputWrapper();
                _isUsingGamepad = false;
            }
            else 
            {
                _playerInput = new KeyboardInputWrapper();
                _isUsingGamepad = false;
            }


            AnimatedSprite = GetPlayerSprite("idle");
            AnimatedSprite.Controller.Speed = 0.2;
        }

        public void AcceptBotResponse(BotResponse botResponse) {
            _playerInput.UpdateState(botResponse);
        }

        private AnimatedSprite GetPlayerSprite(string startAnimation, GameTime? gameTime = null)
        {
            AnimatedSprite result;
            if(Team.TeamNumber == 0 && _character == "runner")
            {
                if (gameTime != null && !CanDash(gameTime)) {
                    result = new AnimatedSprite(Art.DashedDarkRunner, startAnimation);
                } else {
                    result = new AnimatedSprite(Art.DarkRunner, startAnimation);
                }
            }
            else if(Team.TeamNumber == 0 && _character == "carrier")
            {
                if (gameTime != null && !CanDash(gameTime)) {
                    result = new AnimatedSprite(Art.DashedDarkPirate, startAnimation);
                } else {
                    result = new AnimatedSprite(Art.DarkPirate, startAnimation);
                }
            }
            else if(Team.TeamNumber == 1 && _character == "runner")
            {
                if (gameTime != null && !CanDash(gameTime)) {
                    result = new AnimatedSprite(Art.DashedLightRunner, startAnimation);
                } else {
                    result = new AnimatedSprite(Art.LightRunner, startAnimation);
                }
            }
            else
            {
                if (gameTime != null && !CanDash(gameTime)) {
                    result = new AnimatedSprite(Art.DashedLightPirate, startAnimation);
                } else {
                    result = new AnimatedSprite(Art.LightPirate, startAnimation);
                }
            }
            return result;
            //return new AnimatedSprite(Art.DarkPirate, startAnimation);
        }

        /**
         * Update the player.
         * Needs to be called in the GameLabGame.Update method.
         */
        public void Update(GameTime gameTime)
        {
            if (_game.CurrentMapManager.IntroHighlightManager.HighlightState != HighlightState.None)
            {
                return;
            }

            // Switch to gamepad if it's connected
            if (!_isUsingGamepad && GamePad.GetState(_playerIndex).IsConnected) {
                _isUsingGamepad = true;
                _playerInput = new GamePadWrapper(_playerIndex);
            } else if (_isUsingGamepad && !GamePad.GetState(_playerIndex).IsConnected) {
                _isUsingGamepad = false;
                _playerInput = new KeyboardInputWrapper();
            }

            GotItem = false; 
            _playerInput.Update(gameTime);

            Vector2 movementDirection = _playerInput.MovementDirection;

            if (_stunStartTime != 0) {
                if (gameTime.TotalGameTime.TotalSeconds - _stunStartTime > _stunDuration) {
                    AnimationState = AnimationState.Idle;
                    Utils.SetAnimationImmediate(AnimatedSprite, "idle", gameTime);
                    _stunStartTime = 0;
                    _stunDuration = 0;
                }
                else {
                    movementDirection = Vector2.Zero;
                }
            }
            
            base.Update(gameTime, movementDirection);
            UpdateInventoryIndex(gameTime);
            UpdateDash(gameTime);
            // DO NOT CHANGE ORDER of these two
            UpdateBuildingInteraction(gameTime);
            UpdatePowerUpInteraction(gameTime);
            //item wildcard rumble logic depends on it
            UpdateDroppedItemsInteraction(gameTime);
            UpdateAnimation(gameTime);
        }

        /**
         * Draw the player.
         * Needs to be called in the GameLabGame.Draw method.
         */
        public void Draw(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            spriteBatch.DrawAnimated(
                AnimatedSprite,
                new Vector2(
                    Position.X - Constants.TileSize / 2,
                    Position.Y - (_character == "runner" ? 2*Constants.TileSize : Constants.TileSize)
                ),
                layer: LayerManager.GetEntityLayer(Position)
            );

            DrawShadow(spriteBatch);
            DrawNametag(spriteBatch);
            DrawInventory(spriteBatch);
        }

        // Draw Shadow
        private void DrawShadow(SpriteBatchWrapper spriteBatch)
        {
            spriteBatch.Draw(
                Art.Shadow,
                Position - new Vector2(Constants.TileSize / 2, Constants.TileSize / 2),
                Color.White,
                layer: LayerManager.GetEntityLayer(Position)-0.01f
            );
        }

        // Draw Nametag
        private void DrawNametag(SpriteBatchWrapper spriteBatch)
        {
            // Nametag should only be visible if inventory is not open
            bool closeToBuilding = _focusedBuilding != null && !(_focusedBuilding is LobbyShip);
            if (_playerInput.ShowInventory() || closeToBuilding) return;

            int itemIconSize = GetConfig().UI.ItemIconSize;
            float fontScale = GetConfig().UI.PlayerFontScale;

            string playerName = "P" + _playerNumber;

            // Pick colour
            Color nameColor = Color.Gray;

            if (GamePad.GetState(_playerIndex).IsConnected)
            {
                switch (_playerNumber)
                {
                    case 1: nameColor = Color.Red; break;
                    case 2: nameColor = new Color(0, 120, 255); break;
                    case 3: nameColor = Color.LimeGreen; break;
                    case 4: nameColor = Color.Purple; break;
                }
            }

            spriteBatch.DrawText(
                textSize => Position - Vector2.UnitY * (Constants.TileSize + textSize.Y),
                playerName,
                fontScale,
                nameColor,
                LayerManager.GetPlayerNameTagLayer(Position)
            );
        }

        // Draw Inventory
        private void DrawInventory(SpriteBatchWrapper spriteBatch)
        {
            //Inventory should be drawn if button pressed or player is close to the right building
            bool closeToBuilding = _focusedBuilding != null && !(_focusedBuilding is LobbyShip);
            if (!_playerInput.ShowInventory() && !closeToBuilding) return;

            int itemIconSize = GetConfig().UI.ItemIconSize;
            float fontScale = GetConfig().UI.PlayerFontScale;

            Vector2 inventoryLocation = new(
                Position.X - itemIconSize * Inventory.Length * 0.5f,
                Position.Y - Constants.TileSize - itemIconSize
            );

            for (int i = 0; i < Inventory.Length; i++)
            {
                Vector2 iteratedLocation = new(
                    inventoryLocation.X + itemIconSize * i,
                    inventoryLocation.Y
                );
                ItemDrawer.DrawForInventory(
                    spriteBatch,
                    Inventory[i],
                    iteratedLocation,
                    i == _inventoryIndex
                );
            }
        }

        /**
         * Handle player's dashing.
         */
        private void UpdateDash(GameTime gameTime)
        {
            Config config = GetConfig();

            double totalSeconds = gameTime.TotalGameTime.TotalSeconds;

            // Start dashing
            if (
                _playerInput.DashPressed() &&
                CanDash(gameTime) &&
                _playerInput.GetMovementDirection() != Direction.None
            )
            {
                _dashing = true;
                _dashStartTime = (float) totalSeconds;
            }
            // Stop dashing
            if (_dashing && totalSeconds - _dashStartTime > config.Player.Dash.Duration)
            {
                _dashing = false;
                _dashingIsCoolingDown = true;
                AnimatedSprite = GetPlayerSprite(AnimatedSprite.CurrentAnimation, gameTime);
            }
            if (_dashingIsCoolingDown && CanDash(gameTime)) {
                _dashingIsCoolingDown = false;
                AnimatedSprite = GetPlayerSprite(AnimatedSprite.CurrentAnimation, gameTime);
                if (AnimationState == AnimationState.Idle) {
                    AnimatedSprite.Controller.Speed = 0.2;
                }
            }
        }

        private bool CanDash(GameTime gameTime) {
            Config config = GetConfig();
            double totalSeconds = gameTime.TotalGameTime.TotalSeconds;
            return totalSeconds - _dashStartTime > config.Player.Dash.Cooldown;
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
            var powerUps = _game.CurrentMapManager.PowerUpsToCollect;
            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;
            var config = GetConfig();

            // Check if player is close enough to a power-up to collect it
            foreach (var powerUp in powerUps)
            {
                if (!PowerUpManager.CanCollectPowerUp()) break;

                if (powerUp.CurrentState == PowerUpToCollect.State.OnFloor)
                {
                   
                    if(pickUp(Position,powerUp.Location)){
                    
                  
                        bool wasAbleToCollect = PowerUpManager.CollectPowerUp(powerUp.PowerUp, gameTime);
                        if (wasAbleToCollect)
                        {
                            powerUp.Collect(gameTime);
                            PlayerSound("ChestOpen");
                            //Initiate the power-up getting animation:
                            SparkleAnimation anim = new(this, gameTime);
                            Console.WriteLine("reached");
                            _game.CurrentMapManager.AnimationManager.Animations.Add(anim);
                        }
                    }
                }
            }

            // handle building independent powerups 
            PowerUpManager.PossiblyUsePowerUp(gameTime, _playerInput.UsePowerUpPressed(), this, _game, Inventory[_inventoryIndex], _playerInput);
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
            int squareX = (int)(Position.X / Constants.TileSize);
            int squareY = (int)(Position.Y / Constants.TileSize);

            float minDistance = float.MaxValue;
            InteractiveBuilding closestInteractiveBuilding = null;

            int playerRange = GetConfig().Player.PlayerRange;

            for (int deltaY = -playerRange; deltaY <= playerRange; deltaY++)
            {
                for (int deltaX = -playerRange; deltaX <= playerRange; deltaX++)
                {
                    int x = squareX + deltaX;
                    int y = squareY + deltaY;

                    // Bounds checks
                    if (x < 0 || x >= _game.Map.GetLength(1) || y < 0 || y >= _game.Map.GetLength(0))
                    {
                        continue;
                    }

                    // Compute distance from location to center of the square
                    float distance = Vector2.DistanceSquared(
                        Position,
                        new Vector2(
                            x * Constants.TileSize + Constants.TileSize / 2,
                            y * Constants.TileSize + Constants.TileSize / 2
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

            _focusedBuilding = closestInteractiveBuilding;

            // Stop if there is no building to interact with
            if (closestInteractiveBuilding == null)
            {
                // Check if player drops off item
                if (_playerInput.DropOffPressed() && Inventory[_inventoryIndex] != Item.None)
                {
                    _game.CurrentMapManager.DroppedItems.Add(
                        new DroppedItem(Position, Inventory[_inventoryIndex], gameTime)
                    );
                    RemoveSelectedItem();
                    PlayerSound("mapDrop");
                }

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
                    PickUpItemSound(itemSourceBuilding.Item);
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
                        AnimatedSprite = GetPlayerSprite("front", gameTime);
                    }
                    else
                    {
                        // TODO: Handle case where player is already in the team
                        _playerInput.Rumble(gameTime, GetConfig().UI.RumbleDuration);
                    }
                }
            }

            if (closestInteractiveBuilding is ChangingRoom changingRoom) {
                if (_playerInput.ToggleJoinShipPressed()) {
                    if (Character == "carrier") {
                        _character = "runner";
                    } else {
                        _character = "carrier";
                    }
                    AnimatedSprite = GetPlayerSprite("idle", gameTime);
                    Inventory = new Item[InventorySize];
                    _inventoryIndex = 0;
                }
            }

            if (closestInteractiveBuilding is TutorialBuilding tutorialBuilding) {
                if (_playerInput.ToggleJoinShipPressed()) {
                    _game.EnterTutorial(BottleType.None);
                }
            }

            if (closestInteractiveBuilding is TutorialBottleBuilding tutorialBottleBuilding) {
                if (_playerInput.ToggleJoinShipPressed()) {
                    _game.EnterTutorial(tutorialBottleBuilding.BottleType);
                }
            }

            // Handle interactions with workshops
            if (closestInteractiveBuilding is Workshop workshop)
            {
                //handle powerups
                PowerUpManager.PossiblyUseItemWildCard(gameTime, _playerInput.UsePowerUpPressed(), workshop, this, _game);
                PowerUpManager.PossiblyUseStealReadyItem(gameTime, _playerInput.UsePowerUpPressed(), workshop, this, _game);

                // Handle dropping off
                if (_playerInput.DropOffPressed())
                {
                    int droppedIndex = workshop.DropOff(gameTime, this, Inventory);

                    if (droppedIndex > -1)
                    {
                        _inventoryIndex = droppedIndex;
                        RemoveSelectedItem();
                        PlayerSound("itemDrop");
                    }
                    else
                    {
                        _playerInput.Rumble(gameTime, GetConfig().UI.RumbleDuration);
                    }
                }

                // Handle picking up
                if (_playerInput.PickUpPressed())
                {
                    if (InventoryFull())
                    {
                        // TODO: Handle full inventories (for now vibrate)
                        _playerInput.Rumble(gameTime, GetConfig().UI.RumbleDuration);
                    }
                    else
                    {
                        Item item = workshop.PickUp(this);
                        if (item != Item.None)
                        {
                            GiveItem(gameTime, item);
                            PickUpItemSound(item);
                        }
                        else
                        {
                            // TODO> Handle case where workshop has no items to pick up
                            _playerInput.Rumble(gameTime, GetConfig().UI.RumbleDuration);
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
                    int droppedOffOffset = ship.DropOff(gameTime, this, _inventoryIndex);

                    if (droppedOffOffset > -1)
                    {
                        _inventoryIndex = (droppedOffOffset + _inventoryIndex) % Inventory.Length;
                        RemoveSelectedItem();
                        SoundManager.PlayPirateSound();
                    }
                    else
                    {
                        _playerInput.Rumble(gameTime, GetConfig().UI.RumbleDuration);
                    }
                }
            }
        }

        /**
         * Handle player's interaction with dropped items.
         */
        private void UpdateDroppedItemsInteraction(GameTime gameTime)
        {
            // Check if player is close enough to a dropped item to pick it up
            var droppedItems = _game.CurrentMapManager.DroppedItems;



            if (!_playerInput.PickUpDown())
            {
                return;
            }

            foreach (DroppedItem item in droppedItems)
            {
                if (item.CurrentState == DroppedItem.State.Present)
                {
                    if (pickUp(Position,item.Position))
                    {
                        if (!InventoryFull() && item.Collect())
                        {
                            GiveItem(gameTime, item.Item);
                            PlayerSound("mapPickUp");

                        }
                    } 
                }
            }
        }

        private void UpdateAnimation(GameTime gameTime)
        {
            AnimatedSprite.Update(gameTime);
            if(AnimationState == AnimationState.Knockout) return;

            switch (_playerInput.GetMovementDirection())
            {
                case Direction.Up:
                    if (AnimationState != AnimationState.WalkUp)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "back", gameTime);
                        AnimationState = AnimationState.WalkUp;
                    }
                    break;
                case Direction.Left:
                    if (AnimationState != AnimationState.WalkLeft)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "left", gameTime);
                        AnimationState = AnimationState.WalkLeft;
                    }
                    break;
                case Direction.Right:
                    if (AnimationState != AnimationState.WalkRight)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "right", gameTime);
                        AnimationState = AnimationState.WalkRight;
                    }
                    break;
                case Direction.Down:
                    if (AnimationState != AnimationState.WalkDown)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "front", gameTime);
                        AnimationState = AnimationState.WalkDown;
                    }
                    break;
                case Direction.None:
                    if (AnimationState != AnimationState.Idle)
                    {
                        Utils.SetAnimationImmediate(AnimatedSprite, "idle", gameTime);
                        AnimationState = AnimationState.Idle;
                    }
                    AnimatedSprite.Controller.Speed = 0.2;
                    break;
            }
        }

        public void PickUpItemSound(Item item) {
            string name = "";
            switch (item) {
                case Item.Wood:
                    name = "woodPickUp";
                    break;
                case Item.Iron:
                    name = "ironPickUp";
                    break;
                case Item.Weapon:
                    name = "swordPickUp";
                    break;
                case Item.Rope:
                    name = "ropePickUp";
                    break;
                default:
                    name = "itemPickUp";
                    break;
            }
            SoundManager.PlaySound(name);
        }

        public void PlayerSound(string name) {
            SoundManager.PlaySound(name);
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
                    GotItem = true;
                    GottenItem = item;
                    return;
                }
            }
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

        /**
         * Removes selected item from inventory and changes selected inventory index.
         */
        public void RemoveSelectedItem()
        {
            Inventory[_inventoryIndex] = Item.None;
            _inventoryIndex = (_inventoryIndex - 1 + Inventory.Length) % Inventory.Length;
        }

        public void RemoveItemByIndex(int index) {
            Inventory[index] = Item.None;
        }

        public void ClearInventory() {
            for (int i = 0; i < Inventory.Length; i++)  {
                Inventory[i] = Item.None;
            }
        }

        public bool DestroyRandomItem()
        {
            Random random = new Random();
            int randomItemIndex = random.Next(0, 2) ;
            if(Inventory[randomItemIndex] != Item.None) {
                Inventory[randomItemIndex] = Item.None;
                return true;
            } else if (Inventory[((randomItemIndex+1)%3)] != Item.None) {
                Inventory[((randomItemIndex+1)%3)] = Item.None;
                return true;
            } else if (Inventory[((randomItemIndex+2)%3)] != Item.None) {
                Inventory[((randomItemIndex+2)%3)] = Item.None;
                return true;
            }
            return false;
        }

        public void ClearPowerUp() {
            PowerUpManager.RemovePowerUp();
        }

        public Ship GetShip() {
            if(Team.TeamNumber == 0) {
                return _game.CurrentMapManager.Ship0;
            } else {
                return _game.CurrentMapManager.Ship1;
            }
        }

        public void Stun(GameTime gameTime, int duration) {
            AnimationState = AnimationState.Knockout;
            Utils.SetAnimationImmediate(AnimatedSprite, "knockout", gameTime);
            _stunStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            _stunDuration = duration;
        }

        public int[] GetFlatDeltaOrderList() {
            Dictionary<Item, int> storage = this.GetShip().deltaOrderList;
            List<int> flatStorage = new List<int>();
            foreach(var item in storage) {
                for (int i = 0; i < item.Value; i++) {
                    flatStorage.Add( (int) item.Key );
                }
            }
            return flatStorage.ToArray();

        }

        public bool pickUpHands(Vector2 position, Vector2 position2)
        {
          double collectionRadiusSq = Math.Pow(HitboxRadius * Constants.TileSize, 2);
            position.Y -= 10;
            position.X -= 5;
            bool ret=Vector2.DistanceSquared(position, position2) < collectionRadiusSq;
            position.X += 10;
            ret = ret | (Vector2.DistanceSquared(position, position2) < collectionRadiusSq); 
           return ret;


        }
        public bool pickUp(Vector2 position, Vector2 position2)
        {
           double collectionRadiusSq = Math.Pow(HitboxRadius * Constants.TileSize, 2);
            position.Y -= 5;
            bool ret=Vector2.DistanceSquared(position, position2) < collectionRadiusSq;
            
            position.Y -=10; 
           
            ret = ret | (Vector2.DistanceSquared(position, position2) < collectionRadiusSq);
            position.Y -=10;
            ret = ret | (Vector2.DistanceSquared(position, position2) < collectionRadiusSq); 
            return ret;


        }
        public int[] InventoryToInt() {
            int len = this.Inventory.Length;
            int[] intInventory = new int[len];
            for (int i = 0; i < len; i++) {
                intInventory[i] = (int) this.Inventory[i];
            }
            return intInventory;
        }

        public int GetRandomItemIndex(Random random) {
            int availableItems = 0;
            for (int i = 0; i < Inventory.Length; i++) {
                if (Inventory[i] != Item.None) {
                    availableItems++;
                }
            }
            int randomItemIndex = random.Next(0, availableItems);
            for (int i = 0; i < Inventory.Length; i++) {
                if (Inventory[i] != Item.None) {
                    if (randomItemIndex == 0) {
                        return i;
                    }
                    randomItemIndex--;
                }
            }
            return -1;
        }

        public BotState CreateBotState() {
            Player teammate = this.Team.GetTeamMate(this);
            BotState botState = new BotState
            {
                OrderList = this.GetFlatDeltaOrderList(),
                X = Position.X,
                Y = Position.X,
                VelocityX = _body.LinearVelocity.X,
                VelocityY = _body.LinearVelocity.Y,
                Items = this.InventoryToInt(),
                SelectedItem = _inventoryIndex,
                PowerupInventory = (int) PowerUpManager.CollectedPowerUp,
                ActivePowerup = 0, // TODO
                DashReload = Math.Min(DashCooldown - _dashStartTime, 0),
                ShopDistances = new float[] { 0f},  // TODO
                ShipDistance = 0f, // TODO
                PowerUpDistances = new float[] { 0f },  // TODO
                DroppedItemDistances = new float[] { 0f }, // TODO
                TeammateX = teammate.Position.X,
                TeammateY = teammate.Position.Y,
                TeammateVelocityX = teammate._body.LinearVelocity.X,
                TeammateVelocityY = teammate._body.LinearVelocity.Y,
                TeammateItems = teammate.InventoryToInt()
            };
            return botState;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
