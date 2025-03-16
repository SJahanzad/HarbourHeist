using Microsoft.Xna.Framework;
using Myra;
using Myra.Graphics2D.UI;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;

namespace GameLab
{
    public class UI
    {
        private Game _game;
        private UIState UIState;
        private Desktop _desktop;
        private Panel MainMenu;
        private Window OptionsMenu;

        public UI(Game game)
        {
            _game = game;
            MyraEnvironment.Game = _game;
        }

        public void Load()
        {
            _desktop = new Desktop();

            //Main menu UI
            MainMenu = new();

            VerticalMenu Menu = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            MenuItem start = new()
            {
                Text = "Start Game",
            };

            start.Selected += (sender, args) =>
            {
                showInGame();
            };

            MenuItem options = new()
            {
                Text = "Options",
            };

            options.Selected += (sender, args) =>
            {
                showOptions();
            };

            MenuItem exit = new()
            {
                Text = "Quit",
            };

            exit.Selected += (sender, args) =>
            {
                _game.Exit();
            };

            Menu.Items.Add(start);
            Menu.Items.Add(options);
            Menu.Items.Add(exit);
            MainMenu.Widgets.Add(Menu);

            //Options UI
            OptionsMenu = new()
            {
                Title = "Options"
            };

            OptionsMenu.Closed += (sender, args) =>
            {
                UIState = UIState.Options;
            };

            VerticalStackPanel OptionsMenuContent = new();
            HorizontalStackPanel OptionsMenuContentSplit = new();
            VerticalStackPanel OptionsMenuContentSplitLabels = new();
            VerticalStackPanel OptionsMenuContentSplitValues = new();
            HorizontalStackPanel optionsMenuContentButtons = new();

            string jsonString = File.ReadAllText("config.json");
            Dictionary<string, object> config = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString);
            foreach (var kvp in config)
            {
                var label = new Label
                {
                    Text = kvp.Key,
                    Margin = new Thickness(2)
                };
                OptionsMenuContentSplitLabels.Widgets.Add(label);

                    var textBox = new TextBox
                    {
                        Text = kvp.Value.ToString(),
                        Margin = new Thickness(2)
                    };
                    textBox.TextChanged += (sender, args) =>
                    {
                        config[kvp.Key] = textBox.Text;//JsonDocument.Parse(textBox.Text).RootElement;
                    };
                    OptionsMenuContentSplitValues.Widgets.Add(textBox);    
            }

            Label saveButtonLabel = new Label
            {
                Text = "Save & Apply"
            };

            Button saveButton = new Button
            {
                Content = saveButtonLabel,
                Background = new SolidBrush(Color.Blue),
                Padding = new Thickness(5),
                Margin = new Thickness(2),
                Border = new SolidBrush(Color.White),
                BorderThickness = new Thickness(2)
            };

            saveButton.Click += (sender, args) =>
            {
                Dictionary<string, JsonElement> jsonConfig = _getParsedJsonDict(ref config);
                File.WriteAllText("config.json", JsonSerializer.Serialize(jsonConfig));
                ConfigurationManager.LoadConfig();
            };

            /*Label applyConfigLabel = new Label
            {
                Text = "Apply To Game"
            };
            Button applyConfigButton = new Button
            {
                Content = applyConfigLabel,
                Background = new SolidBrush(Color.Blue),
                Padding = new Thickness(5),
                Margin = new Thickness(2),
                Border = new SolidBrush(Color.White),
                BorderThickness = new Thickness(2)
            };
            
            applyConfigButton.Click += (sender, args) =>
            {
                ConfigurationManager.LoadConfig();
            };*/

            OptionsMenuContentSplit.Widgets.Add(OptionsMenuContentSplitLabels);
            OptionsMenuContentSplit.Widgets.Add(OptionsMenuContentSplitValues);
            OptionsMenuContent.Widgets.Add(OptionsMenuContentSplit);
            optionsMenuContentButtons.Widgets.Add(saveButton);
            //optionsMenuContentButtons.Widgets.Add(applyConfigButton);
            OptionsMenuContent.Widgets.Add(optionsMenuContentButtons);
            OptionsMenu.Content = OptionsMenuContent;
        }
        public bool getIsMainMenu()
        {
            return UIState == UIState.MainMenu;
        }
        public bool getIsOptions()
        {
            return UIState == UIState.Options;
        }
        public bool getIsInGame()
        {
            return UIState == UIState.InGame;
        }
        public void showMainMenu()
        {
            UIState = UIState.MainMenu;
            _desktop.Root = MainMenu;
        }

        public void showOptions()
        {
            MainMenu.Widgets.Add(OptionsMenu);
        }

        public void showInGame(){
            UIState = UIState.InGame;
            _desktop.Root = null;
        }
        public void Draw()
        {
            if (UIState != UIState.InGame)
            {
                _desktop.Render();
            }
        }

        /*
         * Helper function to parse the user-defined option values from strings to JsonElements
         * which are later saved to configuration file (config.json)
         */
        private Dictionary<string, JsonElement> _getParsedJsonDict(ref Dictionary<string, object> dict_in){
            Dictionary<string, JsonElement> dict_out = new();

            foreach (var kvp in dict_in)
            {
                string thing = kvp.Value.ToString();
                dict_out[kvp.Key] = JsonDocument.Parse(kvp.Value.ToString()).RootElement;
            }

            return dict_out;
        }
    }
}