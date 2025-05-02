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

            Window.Content = mainPanel;
        }



        public void Draw() { }
        public void Update() {


        }
    }
}
