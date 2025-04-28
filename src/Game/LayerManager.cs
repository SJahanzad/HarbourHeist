using Microsoft.Xna.Framework;

namespace GameLab
{
    // Map
    // Entities: 
    // 	Layer 1
    // 	Players
    // 	Buildings
    // 	Powerups
    // 	Items
    // Embedded UI
    // 	Background
    // 	Main
    // Overlay UI
    // 	Background
    // 	Main
    
    public class LayerManager
    {
        private readonly static float MapLayer = 0f;

        private readonly static float ItemReadyIndicatorLayer = 0.1f;

        private readonly static float EntityMinLayer = 0.2f;
        private readonly static float EntityMaxLayer = 0.5f;

        private readonly static float EmbeddedUILayer1 = 0.5f;
        private readonly static float EmbeddedUILayer2 = 0.51f;
        private readonly static float EmbeddedUILayer3 = 0.52f;
        private readonly static float EmbeddedUILayer4 = 0.54f;

        private readonly static float OverlayUILayer = 0.9f;

        private static GameLabGame _game;

        public static void Initialize(GameLabGame game)
        {
            _game = game;
        }

        /**
         * Get layer for entity at a given position.
         * @param position Position of the entity in pixels. The Y coordinate
         *  should be that of the bottom edge of the texture when drawn.
         */
        public static float GetEntityLayer(Vector2 position)
        {
            return MapPositionToLayer(position, EntityMinLayer, EntityMaxLayer);
        }

        public static float GetItemFlagBackgroundLayer()
        {
            return EmbeddedUILayer1;
        }
        public static float GetItemFlagLayer()
        {
            return EmbeddedUILayer2;
        }

        public static float GetItemReadyIndicatorLayer()
        {
            return ItemReadyIndicatorLayer;
        }

        public static float GetWorkshopProgressBarLayer()
        {
            return EmbeddedUILayer2;
        }

        public static float GetPlayerInventoryLayer(Vector2 position)
        {
            return MapPositionToLayer(position, EmbeddedUILayer3, EmbeddedUILayer4);
        }

        public static float GetPlayerNameTagLayer(Vector2 position)
        {
            return MapPositionToLayer(position, EmbeddedUILayer2, EmbeddedUILayer3);
        }

        public static float GetBuildingLabelLayer()
        {
            return EmbeddedUILayer4;
        }

        public static float GetOverlayUILayer()
        {
            return OverlayUILayer;

        }


        private static float MapPositionToLayer(Vector2 position, float minLayer, float maxLayer)
        {
            var mapHeight = _game.CurrentMapManager.PixelHeight;
            return minLayer + (position.Y / mapHeight) * (maxLayer - minLayer);
        }
    }
}
