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
        public static Texture2D Team0_Pirate1 { get; private set; }
        public static Texture2D Team0_Pirate2 { get; private set; }
        public static Texture2D Team1_Pirate1 { get; private set; }
        public static Texture2D Team1_Pirate2 { get; private set; }
        public static Effect TeamBlueShader { get; private set; }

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

        //Workshop Progress 
        public static Texture2D Pixel; //Progress Bar
        public static Texture2D[] PieTextures; // Progress Pie Chart

        //Ship texture
        public static Texture2D Ship0 { get; private set; } // Ship for team 0
        public static Texture2D Ship1 { get; private set; } // Ship for team 1
        public static Texture2D LobbyShip0 { get; private set; } // Ship for team 1 in lobby
        public static Texture2D LobbyShip1 { get; private set; } // Ship for team 2 in lobby

        // Power-up textures
        public static Texture2D PowerUpToCollect { get; private set; }
        public static Texture2D PowerUpSpeed { get; private set; }
        public static Texture2D PowerUpInventoryUnion { get; private set; }

        // Fonts
        public static SpriteFont Font { get; private set; }

        public static void ApplyShader(Effect shader)
        {
            shader.CurrentTechnique.Passes[0].Apply();
        }


        public static void LoadContent(GameLabGame game, ContentManager content)
        {
            // Player textures
            Team0_Pirate1 = content.Load<Texture2D>("Art/Pirate/Team1/pirate1");
            Team0_Pirate2 = content.Load<Texture2D>("Art/Pirate/Team1/pirate2");
            Team1_Pirate1 = content.Load<Texture2D>("Art/Pirate/Team2/pirate1");
            Team1_Pirate2 = content.Load<Texture2D>("Art/Pirate/Team2/pirate2");

            // NPC textures
            NPC = Utils.CreateCircleTexture(
                game.GraphicsDevice,
                ConfigurationManager.GetConfig().NPC.HitboxRadius,
                Color.LightCoral
            );

            // Item textures
            ItemWood = content.Load<Texture2D>("Art/Items/item_wood");
            ItemIron = content.Load<Texture2D>("Art/Items/item_iron");
            ItemBarrel = content.Load<Texture2D>("Art/Items/item_barrel");

            // Inventory textures
            ItemSelected = Utils.CreateRectangleTexture(
                game.GraphicsDevice,
                new Color(0, 0, 0, 50)
            );

            InventoryBackgroundSelected = content.Load<Texture2D>("Art/Items/inventory_slot");
            InventoryBackgroundUnselected = content.Load<Texture2D>("Art/Items/inventory_slot_unselected");

            // Building textures
            Lumberjack = content.Load<Texture2D>("Art/Buildings/building_lumberjack");
            Mine = content.Load<Texture2D>("Art/Buildings/building_mine");

            // Used for Progress Bar
            Pixel = new Texture2D(game.GraphicsDevice, 1, 1);
            Pixel.SetData(new[] { Color.White });

            // Used for Progress Pie Charts
            PieTextures = new Texture2D[11];
            for (int i = 0; i <= 10; i++) {
                PieTextures[i] = content.Load<Texture2D>($"Art/pieCharts/pie_{i * 10}");
            } 

            Cooper = content.Load<Texture2D>("Art/Buildings/building_cooper");

            // Ships
            Ship0 = content.Load<Texture2D>("Art/Ship/ship0");
            Ship1 = content.Load<Texture2D>("Art/Ship/ship1");
            LobbyShip0 = content.Load<Texture2D>("Art/Ship/lobby_ship_red");
            LobbyShip1 = content.Load<Texture2D>("Art/Ship/lobby_ship_blue");

            // Power-up textures
            PowerUpToCollect = content.Load<Texture2D>("Art/PowerUps/powerup");
            PowerUpSpeed = content.Load<Texture2D>("Art/PowerUps/speed");
            PowerUpInventoryUnion = content.Load<Texture2D>("Art/PowerUps/inventory_union");

            // Fonts
            Font = content.Load<SpriteFont>("Font/Font");
        }
    }
}
