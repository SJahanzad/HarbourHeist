using Microsoft.Xna.Framework;
using Myra;
using Myra.Graphics2D.UI;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.TextureAtlases;
using Microsoft.Xna.Framework.Graphics;
using System.Xml;
using System;
using Microsoft.Xna.Framework.Input.Touch;
using FontStashSharp;

namespace GameLab
{
    public class UI
    {
        private GameLabGame _game;
        private UIState _uiState;
        private Desktop _desktop;
        private Panel _mainMenu;
        private Window _optionsMenu;
        private Panel _inventoryPanel;

        public UI(GameLabGame game)
        {
            _game = game;
            MyraEnvironment.Game = _game;
        }

        public void Load()
        {
            _desktop = new Desktop();

            _initMainMenu();
        }

        private void _initMainMenu()
        {
            //Main menu UI
            _mainMenu = new();

            VerticalMenu menu = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };

            MenuItem start = new()
            {
                Text = "Start Game",
            };

            start.Selected += (sender, args) =>
            {
                ShowInGame();
            };

            MenuItem options = new()
            {
                Text = "Options",
            };

            options.Selected += (sender, args) =>
            {
                ShowOptions();
            };

            MenuItem exit = new()
            {
                Text = "Quit",
            };

            exit.Selected += (sender, args) =>
            {
                _game.Exit();
            };

            menu.Items.Add(start);
            menu.Items.Add(options);
            menu.Items.Add(exit);
            _mainMenu.Widgets.Add(menu);

            _optionsMenu = new()
            {
                Title = "Options"
            };

            _optionsMenu.Closed += (sender, args) =>
            {
                _uiState = UIState.Options;
            };

            VerticalStackPanel optionsMenuContent = new();
            HorizontalStackPanel optionsMenuContentSplit = new();
            VerticalStackPanel optionsMenuContentSplitLabels = new();
            VerticalStackPanel optionsMenuContentSplitValues = new();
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
                optionsMenuContentSplitLabels.Widgets.Add(label);

                var textBox = new TextBox
                {
                    Text = kvp.Value.ToString(),
                    Margin = new Thickness(2)
                };
                textBox.TextChanged += (sender, args) =>
                {
                    config[kvp.Key] = textBox.Text;//JsonDocument.Parse(textBox.Text).RootElement;
                };
                optionsMenuContentSplitValues.Widgets.Add(textBox);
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

            optionsMenuContentSplit.Widgets.Add(optionsMenuContentSplitLabels);
            optionsMenuContentSplit.Widgets.Add(optionsMenuContentSplitValues);
            optionsMenuContent.Widgets.Add(optionsMenuContentSplit);
            optionsMenuContentButtons.Widgets.Add(saveButton);
            optionsMenuContent.Widgets.Add(optionsMenuContentButtons);
            _optionsMenu.Content = optionsMenuContent;
        }
        private void _initInventory()
        {
            _inventoryPanel = new Panel
            {
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Center,
                Top = 20
            };
            HorizontalStackPanel horizontal = new HorizontalStackPanel();
            int playerIndex = 1;
            foreach (Player player in _game.GetPlayers())
            {
                Grid grid = new Grid
                {
                    ColumnSpacing = 40,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());
                grid.ColumnsProportions.Add(new Proportion());

                byte[] ttfData = File.ReadAllBytes("Content/Arial.ttf");
                FontSystem ofs = new FontSystem();
                ofs.AddFont(ttfData);

                Label inventoryLabel = new()
                {
                    Text = "Player " + playerIndex + ":" 
                };
                inventoryLabel.Font = ofs.GetFont(32);

                Grid.SetColumn(inventoryLabel, 0);
                grid.Widgets.Add(inventoryLabel);

                for(int j = 1; j < 4; j++)
                {
                    TextureRegion tex;
                    if(player.GetInventoryIndex() == j-1)
                    {
                        tex = new TextureRegion(Art.InventoryBackgroundSelected);
                    }else{
                        tex = new TextureRegion(Art.InventoryBackgroundUnselected);
                    }
                    
                    var backgroundImage = new Image
                    {
                        Renderable = tex,
                        Scale = new Vector2(2,2)
                    };
                    Grid.SetColumn(backgroundImage, j);
                    grid.Widgets.Add(backgroundImage);
                }
                int columnIndex = 1;
                foreach (Item item in player.Inventory)
                {
                    var itemImage = new Image
                    {
                        Renderable = new TextureRegion(Utils.GetItemTexture(item)),
                        Scale = new Vector2(2,2)
                    };
                    Grid.SetColumn(itemImage, columnIndex);
                    grid.Widgets.Add(itemImage);
                    columnIndex++;
                }
                horizontal.Widgets.Add(grid);
                playerIndex++;
            }

            _inventoryPanel.Widgets.Add(horizontal);
        }

        public void Draw()
        {
            

            if(_uiState == UIState.InGame)
            {
                    _initInventory();
                    _desktop.Root = _inventoryPanel;
            }

            _desktop.Render();
        }

        public bool GetIsMainMenu()
        {
            return _uiState == UIState.MainMenu;
        }
        public bool GetIsOptions()
        {
            return _uiState == UIState.Options;
        }
        public bool GetIsInGame()
        {
            return _uiState == UIState.InGame;
        }
        public void ShowMainMenu()
        {
            _uiState = UIState.MainMenu;
            _desktop.Root = _mainMenu;
        }

        public void ShowOptions()
        {
            _mainMenu.Widgets.Add(_optionsMenu);
        }

        public void ShowInGame()
        {
            _uiState = UIState.InGame;
            _desktop.Root = _inventoryPanel;
        }

        /*
         * Helper function to parse the user-defined option values from strings to JsonElements
         * which are later saved to configuration file (config.json)
         */
        private Dictionary<string, JsonElement> _getParsedJsonDict(ref Dictionary<string, object> dict_in)
        {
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