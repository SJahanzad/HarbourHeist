namespace GameLab
{
    public class MainMenu : Menu
    {
        private GameLabGame _game;
        private OptionsMenu _optionsMenu { get; set; }
        private SettingsMenu _settingsMenu { get; set; }


        public MainMenu(GameLabGame game, UI ui) : base(ui)
        { 
            _game = game;
        }

        public void Initialize() 
        {
            var buttons = new MenuButton[5];
            _optionsMenu = new OptionsMenu(_ui);
            _settingsMenu = new SettingsMenu(_ui);

            buttons[0] = new MenuButton(
                "Enter Lobby",
                _ui,
                (sender, args) => { _game.EnterLobby(); }
            );
            buttons[1] = new MenuButton(
                "Settings",
                _ui, 
                (sender, args) => { _panel.Widgets.Add(_settingsMenu.Window); }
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
            buttons[4] = new MenuButton(
                "Config",
                _ui, 
                (sender, args) => { _panel.Widgets.Add(_optionsMenu.Window); }
            );

            var onEscapePressed = () =>
            {
                if (_panel.Widgets.Contains(_optionsMenu.Window))
                {
                    _panel.Widgets.Remove(_optionsMenu.Window);
                }
                if (_panel.Widgets.Contains(_settingsMenu.Window))
                {
                    _panel.Widgets.Remove(_settingsMenu.Window);
                }
            };

            _optionsMenu.Initialize();
            _settingsMenu.Initialize();
            base.Initialize(buttons, onEscapePressed);
        }
    }
}
