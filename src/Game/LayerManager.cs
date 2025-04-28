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

        private readonly static float EntityMinLayer = 0f;
        private readonly static float EntityMaxLayer = 0.5f;

        private readonly static float EmbeddedUIBackgroundMinLayer = 0.5f;
        private readonly static float EmbeddedUIBackgroundMaxLayer = 0.75f;

        private readonly static float EmbeddedUILayer = 0.76f;

        private readonly static float OverlayUILayer = 1f;

        private static GameLabGame _game;

        public static void Initialize(GameLabGame game)
        {
            _game = game;
        }

        public static float GetEntityLayer(Vector2 position)
        {
            return MapPositionToLayer(position, EntityMinLayer, EntityMaxLayer);
        }

        public static float GetEmbeddedUIBackgroundLayer(Vector2 position)
        {
            return MapPositionToLayer(position, EmbeddedUIBackgroundMinLayer, EmbeddedUIBackgroundMaxLayer);
        }

        public static float GetEmbeddedUILayer(Vector2 position)
        {
            return EmbeddedUILayer;
        }

        private static float MapPositionToLayer(Vector2 position, float minLayer, float maxLayer)
        {
            var mapHeight = _game.CurrentMapManager.PixelHeight;
            return minLayer + (position.Y / mapHeight) * (maxLayer - minLayer);
        }
    }
}
