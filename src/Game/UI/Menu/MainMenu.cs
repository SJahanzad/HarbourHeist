namespace GameLab
{
    public class MainMenu : Menu
    {
        private GameLabGame _game;


        public MainMenu(GameLabGame game, UI ui) : base(ui)
        { 
            _game = game;
        }

        public void Initialize() 
        {
            var buttons = new MenuButton[3];

            buttons[0] = new MenuButton(
                "Enter Lobby",
                _ui,
                (sender, args) => { _game.EnterLobby(); }
            );
            buttons[1] = new MenuButton(
                "Tutorial",
                _ui,
                (sender, args) => { _game.EnterTutorial(BottleType.None); }
            );
            buttons[2] = new MenuButton(
                "Quit", 
                _ui, 
                (sender, args) => { _game.Exit(); }
            );

            var onEscapePressed = () => { };
            base.Initialize(buttons, onEscapePressed);
        }
    }
}
