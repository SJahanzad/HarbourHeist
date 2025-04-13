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
        public int _playerNumber;

        private string _character;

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
        private float _dashStartTime = 0;
        private bool _dashing = false;

        // Collected power-up
        public PowerUpManager PowerUpManager { get; } = new PowerUpManager();

        // Focussed building
        private InteractiveBuilding _focusedBuilding = null;

        // Animation
        private AnimationState AnimationState { get; set; }
        private AnimatedSprite AnimatedSprite {get; set; }


        /**
         * Create a new player
         */
        public Player(PlayerIndex playerIndex, Team team, GameLabGame game, GraphicsDevice graphics)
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

            for (int i = 0; i < Inventory.Length; i++)
            {
                Inventory[i] = Item.None;
            }

            if (GamePad.GetState(_playerIndex).IsConnected || _playerIndex == PlayerIndex.Two)
            {
                _playerInput = new GamePadWrapper(_playerIndex);
            } else if (_playerIndex == PlayerIndex.Three || _playerIndex == PlayerIndex.Four ) {
                _playerInput = new BotInputWrapper();
            } else
            {
                _playerInput = new KeyboardInputWrapper();
            }

            AnimatedSprite = GetPlayerSprite("front");
            AnimatedSprite.Controller.Speed = 0.2;
        }

        public void AcceptBotResponse(BotResponse botResponse) {
            _playerInput.UpdateState(botResponse);
        }

        private AnimatedSprite GetPlayerSprite(string startAnimation)
        {
            AnimatedSprite result;
            if(Team.TeamNumber == 0 && _character == "runner")
            {
                result = new AnimatedSprite(Art.DarkRunner, startAnimation);
            }
            else if(Team.TeamNumber == 0 && _character == "carrier")
            {
                result = new AnimatedSprite(Art.DarkPirate, startAnimation);
            }
            else if(Team.TeamNumber == 1 && _character == "runner")
            {
                result = new AnimatedSprite(Art.LightRunner, startAnimation);
            }
            else
            {
                result = new AnimatedSprite(Art.LightPirate, startAnimation);
            }
            return result;
        }

        /**
         * Update the player.
         * Needs to be called in the GameLabGame.Update method.
         */
        public void Update(GameTime gameTime)
        {
            _playerInput.Update(gameTime);

            base.Update(gameTime, _playerInput.MovementDirection);
            UpdateInventoryIndex(gameTime);
            UpdateDash(gameTime);
            UpdateBuildingInteraction(gameTime);
            UpdatePowerUpInteraction(gameTime);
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
                Vector2.One,
                Color.White
            );

            DrawNametag(spriteBatch);
            DrawInventory(spriteBatch);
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
                nameColor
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
                Position.X - itemIconSize,
                Position.Y - Constants.TileSize - itemIconSize/2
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
                totalSeconds - _dashStartTime > config.Player.Dash.Cooldown
            )
            {
                _dashing = true;
                _dashStartTime = (float)gameTime.TotalGameTime.TotalSeconds;
            }
            // Stop dashing
            if (totalSeconds - _dashStartTime > config.Player.Dash.Duration)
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
            var powerUps = _game.CurrentMapManager.PowerUpsToCollect;
            var currentTime = (float)gameTime.TotalGameTime.TotalSeconds;
            var config = GetConfig();

            // Check if player is close enough to a power-up to collect it
            foreach (var powerUp in powerUps)
            {
                if (!PowerUpManager.CanCollectPowerUp()) break;

                if (powerUp.CurrentState == PowerUpToCollect.State.OnFloor)
                {
                    double collectionRadiusSq = Math.Pow(HitboxRadius * Constants.TileSize, 2);
                    if (Vector2.DistanceSquared(Position, powerUp.Location) < collectionRadiusSq)
                    {
                        bool wasAbleToCollect = PowerUpManager.CollectPowerUp(powerUp.PowerUp, gameTime);
                        if (wasAbleToCollect)
                        {
                            powerUp.Collect(gameTime);
                            PlayerSound("PowerUpPickUp");
                        }
                    }
                }
            }

            if (_playerInput.UsePowerUpPressed())
            {
                // Note: wildcard powerup handled in UpdateBuildingInteraction() for efficiency -Toby?
                if (PowerUpManager.CollectedPowerUp == PowerUp.InventoryUnion)
                {
                    PowerUpUtils.UseInventoryUnionPowerUp(this, _game, Inventory[_inventoryIndex], _playerInput, gameTime);
                }
                else if (PowerUpManager.CollectedPowerUp == PowerUp.ItemDestroy)
                {
                    PowerUpUtils.UseDestroyPowerUp(this, _game, gameTime);
                }
                else if (PowerUpManager.CollectedPowerUp == PowerUp.Speed)
                {
                    SpeedAnimation anim = new(this, gameTime);
                    _game.CurrentMapManager.AnimationManager.Animations.Add(anim);
                    var powerUpUsed = PowerUpManager.UsePowerUp(gameTime);
                    PlayPowerUpSound(powerUpUsed);
                }
                else
                {
                    var powerUpUsed = PowerUpManager.UsePowerUp(gameTime);
                    PlayPowerUpSound(powerUpUsed);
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
                        AnimatedSprite = GetPlayerSprite("front");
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
                    AnimatedSprite = GetPlayerSprite("front");
                    Inventory = new Item[InventorySize];
                    _inventoryIndex = 0;
                }
            }

            if (closestInteractiveBuilding is TutorialBuilding tutorialBuilding) {
                if (_playerInput.ToggleJoinShipPressed()) {
                    _game.EnterTutorial();
                }
            }

            // Handle interactions with workshops
            if (closestInteractiveBuilding is Workshop workshop)
            {
                // handle wildcard powerup
                if (_playerInput.UsePowerUpPressed() && PowerUpManager.CollectedPowerUp == PowerUp.ItemWildcard)
                {
                    PowerUpManager.UsePowerUp(gameTime);

                    // workshop.DropOff(gameTime, this, Inventory[_inventoryIndex]);
                    bool droppedOff = workshop.AcceptItemWildcard(gameTime, this);
                    if (droppedOff)
                    {
                        RemoveSelectedItem();
                        PlayerSound("itemDrop");
                    }
                    else
                    {
                        _playerInput.Rumble(gameTime, GetConfig().UI.RumbleDuration);
                    }
                    PlayPowerUpSound(PowerUp.ItemWildcard); 
                }

                if (_playerInput.UsePowerUpPressed() && PowerUpManager.CollectedPowerUp == PowerUp.StealReadyItem)
                {
                    PowerUpManager.UsePowerUp(gameTime);
                    // can optionally check if it worked
                    workshop.SwitchReadyItem(gameTime, this);
                    PlayPowerUpSound(PowerUp.ItemDestroy); 
                }
                // Handle dropping off
                if (_playerInput.DropOffPressed())
                {
                    bool droppedOff = workshop.DropOff(gameTime, this, Inventory[_inventoryIndex]);

                    if (droppedOff)
                    {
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
                    Item toDrop = Inventory[_inventoryIndex];
                    bool droppedOff = ship.DropOff(gameTime, this, toDrop);

                    if (droppedOff)
                    {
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

            var droppedItemHitboxRadius = GetConfig().DroppedItem.HitboxRadius;
            var collectionRadiusSq = (HitboxRadius + droppedItemHitboxRadius) * (HitboxRadius + droppedItemHitboxRadius);

            if (!_playerInput.PickUpDown())
            {
                return;
            }

            foreach (DroppedItem item in droppedItems)
            {
                if (item.CurrentState == DroppedItem.State.Present)
                {
                    if (Vector2.DistanceSquared(Position, item.Position) < collectionRadiusSq)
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
                        AnimationState = AnimationState.Idle;
                        AnimatedSprite.Controller.Speed = 0.2;
                    }
                    break;
            }

            AnimatedSprite.Update(gameTime);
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
                default:
                    name = "itemPickUp";
                    break;
            }
            // pass relevant values for sound panning
            float squareX = (Position.X / Constants.TileSize);
            float mapWidth = _game.Map.GetLength(1);

            SoundManager.PlaySound(name, squareX, mapWidth);
        }

        public void PlayPowerUpSound(PowerUp? powerUp) {
            string name = "";
            switch (powerUp) {
                case PowerUp.Speed:
                    name = "SpeedupStart";
                    break;
                case PowerUp.InventoryUnion:
                    name = "InventoryUnion";
                    break;
                default:
                    name = "PowerUpPickUp";
                    break;
            }
            // pass relevant values for sound panning
            float squareX = (Position.X / Constants.TileSize);
            float mapWidth = _game.Map.GetLength(1);

            SoundManager.PlaySound(name, squareX, mapWidth);
        }

        public void PlayerSound(string name) {
            // pass relevant values for sound panning
            float squareX = (Position.X / Constants.TileSize);
            float mapWidth = _game.Map.GetLength(1);
            SoundManager.PlaySound(name, squareX, mapWidth);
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
         * Remove selected item from inventory.
         * Plays a sound and changes selected inventory index.
         */
        public void RemoveSelectedItem()
        {
            Inventory[_inventoryIndex] = Item.None;

            // PlayerSound("ItemDrop");
            _inventoryIndex = (_inventoryIndex - 1 + Inventory.Length) % Inventory.Length;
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

        public Player GetTeammate() {
            foreach (var player in Team.Players) {
                if(!(this.Equals(player))) {
                    return player;
                }
            }
            return this;
        }

        public Ship GetShip() {
            if(Team.TeamNumber == 0) {
                return _game.CurrentMapManager.Ship0;
            } else {
                return _game.CurrentMapManager.Ship1;
            }
        }

        public int[] GetShipStorage() {
            Dictionary<Item, int> storage = this.GetShip().storage;
            List<int> flatStorage = new List<int>();
            foreach(var item in storage) {
                for (int i = 0; i < item.value; i++) {
                    flatStorage.add( (int) item );
                }
            }
            return flatStorage;

        }

        public void CreateBotState() {
            config = ConfigurationManager.GetConfig();
            Player teammate = this.GetTeammate();
            BotState botState = new BotState
            {
                OrderList = this.GetShipStorage(),
                X = Position.X,
                Y = Position.X,
                VelocityX = _body.LinearVelocity.X,
                VelocityY = _body.LinearVelocity.Y,
                Items = Inventory.Select(item => (int)item).ToArray(),
                SelectedItem = _inventoryIndex,
                PowerupInventory = (int) PowerUpManager.CollectedPowerUp,
                ActivePowerup = 0, // TODO
                DashReload = config.Player.Dash.Cooldown - _dashStartTime,
                ShopDistances = new float[] { 0f},  // TODO
                ShipDistance = 0f, // TODO
                PowerUpDistances = new float[] { 0f },  // TODO
                DroppedItemDistances = new float[] { 0f }, // TODO
                TeammateX = teammate.Position.X,
                TeammateY = teammate.Position.Y,
                TeammateVelocityX = teammate._body.LinearVelocity.X,
                TeammateVelocityY = teammate._body.LinearVelocity.Y,
                TeammateItems = teammate.Inventory.Select(item => (int)item).ToArray()
            };
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
