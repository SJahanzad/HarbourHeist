namespace GameLab
{
    public class MainMenu : Menu
    {
        private GameLabGame _game;
        private OptionsMenu _optionsMenu { get; set; }

        public MainMenu(GameLabGame game, UI ui) : base(ui)
        { 
            _game = game;
        }

        public void Initialize() 
        {
            var buttons = new MenuButton[4];
            _optionsMenu = new OptionsMenu(_ui);

            buttons[0] = new MenuButton(
                "Start Game",
                _ui,
                (sender, args) => { _game.EnterLobby(); }
            );
            buttons[1] = new MenuButton(
                "Options",
                _ui, 
                (sender, args) => { _panel.Widgets.Add(_optionsMenu.Window); }
            );
            buttons[2] = new MenuButton(
                "Tutorial",
                _ui,
                (sender, args) => { _game.EnterTutorial(); }
            );
            buttons[3] = new MenuButton(
                "Quit", 
                _ui, 
                (sender, args) => { _game.Exit(); }
            );

            var onEscapePressed = () =>
            {
                if (_panel.Widgets.Contains(_optionsMenu.Window))
                {
                    _panel.Widgets.Remove(_optionsMenu.Window);
                }
            };

            _optionsMenu.Initialize();
            base.Initialize(buttons, onEscapePressed);
        }
    }
}
