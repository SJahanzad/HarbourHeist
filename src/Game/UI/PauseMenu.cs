namespace GameLab
{
    public class PauseMenu : Menu
    {
        private GameLabGame _game;
        private OptionsMenu _optionsMenu { get; set; }

        public PauseMenu(GameLabGame game, UI ui) : base(ui)
        { 
            _game = game;
        }

        public void Initialize() 
        {
            var buttons = new MenuButton[3];
            _optionsMenu = new OptionsMenu(_ui);

            buttons[0] = new MenuButton(
                "Continue",
                _ui,
                (sender, args) => { _game.ResumeGame(); }
            );
            buttons[1] = new MenuButton(
                "Options",
                _ui, 
                (sender, args) => { _panel.Widgets.Add(_optionsMenu.Window); }
            );
            
            // TODO: Ask for confirmation
            buttons[2] = new MenuButton(
                "Back to main menu", 
                _ui, 
                (sender, args) => { _game.GoToMainMenu(); }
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
