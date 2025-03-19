using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace GameLab
{
    /**
     * Class to load all the textures used throughout the game.
     * Helps avoid loading the same texture multiple times.
     * Do not load textures elsewhere unless absolutely necessary.
     */
    public class Art
    {
        // Player textures
        public static Texture2D Pirate { get; private set; }

        // NPC textures
        public static Texture2D NPC { get; private set; }

        // Item textures
        public static Texture2D ItemWood { get; private set; }
        public static Texture2D ItemIron { get; private set; }
        public static Texture2D ItemBarrel { get; private set; }

        // Inventory textures
        public static Texture2D ItemSelected { get; private set; }
        public static Texture2D InventoryBackgroundSelected { get; private set; }
        public static Texture2D InventoryBackgroundUnselected { get; private set; }

        // Tile textures
        public static Texture2D Pier { get; private set; }
        public static Texture2D Water { get; private set; }

        // Building textures
        public static Texture2D Lumberjack { get; private set; }
        public static Texture2D Mine { get; private set; }
        public static Texture2D Path { get; private set; }
        public static Texture2D Cooper { get; private set; }

        //ship texture
        public static Texture2D Ship { get; private set; }

        // Fonts
        public static SpriteFont Arial { get; private set; }

        public static void LoadContent(GameLabGame game, ContentManager content)
        {
            // Player textures
            Pirate = content.Load<Texture2D>("pirate");

            // NPC textures
            NPC = Utils.CreateCircleTexture(
                game.GraphicsDevice,
                ConfigurationManager.GetConfig().NPC.HitboxRadius,
                Color.LightCoral
            );

            // Item textures
            ItemWood = content.Load<Texture2D>("item_wood");
            ItemIron = content.Load<Texture2D>("item_iron");
            ItemBarrel = content.Load<Texture2D>("item_barrel");

            // Inventory textures
            ItemSelected = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                ItemWood.Width,
                ItemWood.Height,
                new Color(0, 0, 0, 50)
            );

            InventoryBackgroundSelected = content.Load<Texture2D>("inventory_slot");
            InventoryBackgroundUnselected = content.Load<Texture2D>("inventory_slot_unselected");

            //Tile textures
            Pier = content.Load<Texture2D>("pier");
            Water = content.Load<Texture2D>("water_option1");

            // Building textures
            Lumberjack = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                game.SquareSize,
                game.SquareSize,
                Color.SaddleBrown
            );
            Mine = content.Load<Texture2D>("building_mine");
            
            Path = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                game.SquareSize,
                game.SquareSize,
                Color.White
            );

            Cooper = content.Load<Texture2D>("building_cooper");

            Ship = content.Load<Texture2D>("ship");

            // Fonts
            Arial = content.Load<SpriteFont>("Arial");
        }
    }
}
