using Microsoft.Xna.Framework;
using Myra.Graphics2D.TextureAtlases;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class Inventory
    {
        private GameLabGame Game { get; set;}
        private UI UI { get; set; }
        private Panel Panel { get; set; }

        public Inventory(GameLabGame game, UI ui){
            Game = game;
            UI = ui;
        }

        public void Initialize()
        {
            
            HorizontalStackPanel horizontal = new HorizontalStackPanel();
            int playerIndex = 1;
            foreach (Player player in Game.Players)
            {
                Grid grid = new Grid
                {
                    ColumnSpacing = 20,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());

                Label inventoryLabel = new()
                {
                    Text = "Player " + playerIndex + ":",
                    Font = UI.FontSystem.GetFont(32)
                };

                Grid.SetColumn(inventoryLabel, 0);
                grid.Widgets.Add(inventoryLabel);

                for (int j = 1; j < 5; j++)
                {
                    TextureRegion tex;
                    if (
                        player.GetInventoryIndex() == j - 1 ||
                        (j == 4 && player.PowerUpManager.HaveActivePowerUp)
                    )
                    {
                        tex = new TextureRegion(Art.InventoryBackgroundSelected);
                    }
                    else
                    {
                        tex = new TextureRegion(Art.InventoryBackgroundUnselected);
                    }
                    

                    var backgroundImage = new Image
                    {
                        Renderable = tex,
                        Scale = new Vector2(1.25f, 1.25f)
                    };
                    Grid.SetColumn(backgroundImage, j);
                    grid.Widgets.Add(backgroundImage);
                }

                int columnIndex = 1;
                foreach (Item item in player.Inventory)
                {
                    var itemImage = new Image
                    {
                        Renderable = new TextureRegion(Utils.GetItemTexture(item)),
                        Scale = new Vector2(1.25f, 1.25f)
                    };
                    Grid.SetColumn(itemImage, columnIndex);
                    grid.Widgets.Add(itemImage);
                    columnIndex++;
                }

                // Display power-up
                // TODO: Distinguish more clearly from inventory
                // TODO: Show progress of power-up
                if (player.PowerUpManager.CollectedPowerUp != null)
                {
                    var powerUpImage = new Image
                    {
                        Renderable = new TextureRegion(
                            Utils.GetPowerUpTexture(player.PowerUpManager.CollectedPowerUp.Value)
                        ),
                        Scale = new Vector2(1.25f, 1.25f)
                    };
                    Grid.SetColumn(powerUpImage, columnIndex);
                    grid.Widgets.Add(powerUpImage);
                }
                

                horizontal.Widgets.Add(grid);
                playerIndex++;
            }

            Panel = new Panel
            {
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Center,
                Top = 20
            };
            Panel.Widgets.Add(horizontal);
        }

        public void Draw()
        {

        }

        public void Update()
        {
            Initialize();
            if(UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
            }
        }
    }
}
