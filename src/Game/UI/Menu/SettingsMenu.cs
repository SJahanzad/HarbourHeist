using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System;
using Myra.Graphics2D.UI;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class SettingsMenu
    {
        public Window Window { get; set; }
        public UI UI { get; set; }
        private SettingsSlider _musicVolumeSlider;
        private SettingsSlider _fxVolumeSlider;
        private SettingsSlider _selectedSlider;

        public SettingsMenu(UI ui)
        {
            UI = ui;
        }

        public void Initialize()
        {
            Window = new Window
            {
                Title = "Settings",
                Width = 300,
                Height = 200,
                Padding = new Thickness(10),
                Background = new SolidBrush(Color.Black)
            };

            var mainPanel = new VerticalStackPanel
            {
                Spacing = 10
            };

            _musicVolumeSlider = new SettingsSlider("Music Volume", 0, 100, (100*SoundManager.GetMusicVolume()) );
            _musicVolumeSlider.OnValueChanged = (val) =>
            {
                val = val/100;
                SoundManager.SetMusicVolume(val);
                Console.WriteLine($"Volume externally updated to: {val}");
            };
            
            _fxVolumeSlider = new SettingsSlider("Sound FX Volume", 0, 100, (100*SoundManager.GetSoundFXVolume()) );
            _fxVolumeSlider.OnValueChanged = (val) =>
            {
                val = val/100;
                SoundManager.SetSoundFXVolume(val);
                Console.WriteLine($"Volume externally updated to: {val}");
            };

            mainPanel.Widgets.Add(_musicVolumeSlider.Container);
            mainPanel.Widgets.Add(_fxVolumeSlider.Container);

            // init selected slider
            _selectedSlider = _musicVolumeSlider;
            _selectedSlider.HighlightText(true);

            Window.Content = mainPanel;
        }

        public void Up() {
            if(_selectedSlider == _fxVolumeSlider)
                changeSelectedSlider(_musicVolumeSlider);
        }

        public void Down() {
            if(_selectedSlider == _musicVolumeSlider)
                changeSelectedSlider(_fxVolumeSlider);
        }

        public void changeSelectedSlider(SettingsSlider NewSelectedSlider) {
            _selectedSlider.HighlightText(false);
            _selectedSlider = NewSelectedSlider;
            _selectedSlider.HighlightText(true);
        }
        public void Draw() { }
        public void Update()
        {
            if ( AllPlayerInput.MenuLeftPressed() )
                _selectedSlider.Left();  
            else if ( AllPlayerInput.MenuRightPressed() )
                _selectedSlider.Right();  
            else if ( AllPlayerInput.MenuDownPressed() ) 
                Down();
            else if ( AllPlayerInput.MenuUpPressed() )
                Up();
        }
    }
}
