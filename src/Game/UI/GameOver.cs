using FontStashSharp.RichText;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class GameOver
    {
        private GameLabGame Game { get; set; }
        private UI UI { get; set; }
        public Panel Panel { get; set; }
        public int TeamIndex { get; set; }

        public GameOver(GameLabGame game, UI ui, int teamIndex){
            Game = game;
            UI = ui;
            TeamIndex = teamIndex;
        }

        public void Initialize()
        {
            Label gameOverLabel = new()
            {
                Text = "Game Over",
                Font = UI.FontSystem.GetFont(150),
                Padding = new Thickness(0, 0, 0, 150),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            string teamWonText = "Team " + (TeamIndex == 0 ? "Dark" : "Light") + " has looted and left!";
            Label teamWonLabel = new()
            {
                Text = teamWonText,
                Font = UI.FontSystem.GetFont(50),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            VerticalStackPanel centered = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Panel = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };

            centered.Widgets.Add(gameOverLabel);
            centered.Widgets.Add(teamWonLabel);
            Panel.Widgets.Add(centered);
        }

        public void Draw()
        {

        }

        public void Update()
        {
            if(UI.Desktop.Root != Panel)
            {
                UI.Desktop.Root = Panel;
                UI.Desktop.Render();
            }
        }
    }
}
