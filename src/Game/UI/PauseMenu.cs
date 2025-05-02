namespace GameLab
{
    public class PauseMenu : Menu
    {
        private GameLabGame _game;
        private OptionsMenu _optionsMenu { get; set; }
        private SettingsMenu _settingsMenu { get; set; }

        public PauseMenu(GameLabGame game, UI ui) : base(ui)
        { 
            _game = game;
        }

        public void Initialize() 
        {
            var buttons = new MenuButton[4];
            _optionsMenu = new OptionsMenu(_ui);
            _settingsMenu = new SettingsMenu(_ui);

            buttons[0] = new MenuButton(
                "Continue",
                _ui,
                (sender, args) => { _game.ResumeGame(); }
            );
            buttons[1] = new MenuButton(
                "Settings",
                _ui, 
                (sender, args) => { _panel.Widgets.Add(_settingsMenu.Window); }
            );
            
            // TODO: Ask for confirmation
            buttons[2] = new MenuButton(
                "Main Menu", 
                _ui, 
                (sender, args) => { _game.GoToMainMenu(); }
            );

            buttons[3] = new MenuButton(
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
            };

            _optionsMenu.Initialize();
            _settingsMenu.Initialize();
            base.Initialize(buttons, onEscapePressed);
        }
    }
}
