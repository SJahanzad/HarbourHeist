using Microsoft.Xna.Framework;
using Myra;
using Myra.Graphics2D.UI;
using GameLab;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System;

namespace GameLab
{
    public class UI
    {

        public bool isMainMenu = true;
        public bool isOptions = false;
        private Game _game;
        private Desktop _desktop;
        private Panel _mainMenuPanel;
        private Window _optionsWindow;
        private MenuItem _startGameMenuItem, _exitGameMenuItem, _optionsMenuItem;

        public UI(Game game)
        {
            _game = game;
            MyraEnvironment.Game = _game;
        }

        public void Load()
        {
            _desktop = new Desktop();

            //Main menu UI
            _mainMenuPanel = new Panel();

            VerticalMenu menu = new VerticalMenu
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            _startGameMenuItem = new MenuItem
            {
                Text = "Start Game",
            };
            _startGameMenuItem.Selected += (sender, args) =>
            {
                isMainMenu = false;
            };
            _optionsMenuItem = new MenuItem
            {
                Text = "Options",
            };
            _optionsMenuItem.Selected += (sender, args) =>
            {
                isOptions = true;
                isMainMenu = false;
                showOptions();
            };
            _exitGameMenuItem = new MenuItem
            {
                Text = "Exit Game",
            };
            _exitGameMenuItem.Selected += (sender, args) =>
            {
                _game.Exit();
            };
            menu.Items.Add(_startGameMenuItem);
            menu.Items.Add(_optionsMenuItem);
            menu.Items.Add(_exitGameMenuItem);
            _mainMenuPanel.Widgets.Add(menu);

            //Options UI
            _optionsWindow = new Window
            {
                Title = "Options"
            };
            _optionsWindow.Closed += (sender, args) =>
            {
                isOptions = false;
                isMainMenu = true;
                showMainMenu();
            };

            HorizontalStackPanel main = new HorizontalStackPanel();
            VerticalStackPanel labels = new VerticalStackPanel();
            VerticalStackPanel values = new VerticalStackPanel();

            string jsonString = File.ReadAllText("config.json");
            Dictionary<string, JsonElement> config = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonString);
            foreach (var kvp in config)
            {
                var label = new Label
                {
                    Text = kvp.Key
                };
                labels.Widgets.Add(label);

                if(((JsonElement)kvp.Value).ValueKind == JsonValueKind.Number)
                {
                    var textBox = new TextBox
                    {
                        Text = kvp.Value.ToString(),
                    };
                    values.Widgets.Add(textBox);
                }     
            }

            main.Widgets.Add(labels);
            main.Widgets.Add(values);
            _optionsWindow.Content = main;
        }

        public void showMainMenu()
        {
            _desktop.Root = _mainMenuPanel;
        }

        public void showOptions()
        {
            _desktop.Root = _optionsWindow;
        }
        public void Draw()
        {
            if (isMainMenu || isOptions)
            {
                _desktop.Render();
            }
        }
    }
}