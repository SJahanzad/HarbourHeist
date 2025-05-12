using Microsoft.Xna.Framework;

namespace GameLab
{
    public class LayerManager
    {
        // Map layer: where the map is drawn
        private readonly static float MapLayer = 0f;

        // Item ready indicators are between map and entities
        private readonly static float ItemReadyIndicatorLayer = 0.1f;

        // Entity layers: all entities are mapped to a layer between
        // EntityMinLayer and EntityMaxLayer, depending on the lowest
        // Y coordinate of their hitbox.
        private readonly static float EntityMinLayer = 0.2f;
        private readonly static float EntityMaxLayer = 0.5f;

        // Embedded UI: all of the UI components that are tied to the
        // map or entities, e.g. item flags, player inventory, etc.
        private readonly static float EmbeddedUILayer1 = 0.5001f;
        private readonly static float EmbeddedUILayer2 = 0.51f;
        private readonly static float EmbeddedUILayer3 = 0.52f;
        private readonly static float EmbeddedUILayer4 = 0.54f;

        // Overlay UI: all of the UI components that are layered on top
        // of the map and entities, e.g. player info
        private readonly static float OverlayUILayer = 0.9f;

        // Important: layers should always be at least 0.001f apart.
        // This means that to draw things with a background such as 
        // labels with a background, the text can be drawn at 0.001f
        // higher than the background layer.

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

        public static float GetOrderlistItemLayer()
        {
            return EmbeddedUILayer4;
        }

        public static float GetItemHighlightLayer()
        {
            return GetOrderlistItemLayer() - 0.001f;
        }

        public static float GetItemReadyIndicatorLayer()
        {
            return ItemReadyIndicatorLayer;
        }

        public static float GetEmbeddedMapTextLayer()
        {
            return MapLayer + 0.001f;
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
