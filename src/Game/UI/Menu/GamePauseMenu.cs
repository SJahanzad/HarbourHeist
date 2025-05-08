using System;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class GamePauseMenu : Menu
    {
        private GameLabGame _game;
        private OptionsMenu _optionsMenu { get; set; }
        private SettingsMenu _settingsMenu { get; set; }

        public GamePauseMenu(GameLabGame game, UI ui) : base(ui)
        { 
            _game = game;
        }

        public void Initialize() 
        {
            var buttons = new MenuButton[5];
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
                "Return to Lobby", 
                _ui, 
                (sender, args) => { _game.EnterLobby(); }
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
        
        public void Update(GameTime gameTime)
        {
            base.Update(gameTime); 
            if (_panel.Widgets.Contains(_settingsMenu.Window))
                _settingsMenu.Update();
        }
    }
}
