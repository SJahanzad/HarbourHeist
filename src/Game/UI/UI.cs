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
using FontStashSharp.RichText;

namespace GameLab
{
    public class UI
    {
        private GameLabGame _game;
        private Desktop _desktop;
        private FontSystem _fontSystem;
        private Panel _mainMenu;
        private Window _optionsMenu;
        private Panel _inventoryPanel;
        private Panel _lobbyPanel;

        public UI(GameLabGame game)
        {
            _game = game;
            MyraEnvironment.Game = _game;
        }

        public void Initialize()
        {
            _desktop = new Desktop();

            byte[] ttfData = File.ReadAllBytes("Content/Arial.ttf");
            _fontSystem = new FontSystem();
            _fontSystem.AddFont(ttfData);

            _initMainMenu();
            _initLobby();

            ShowMainMenu();
        }

        public void LoadContent()
        {
            _initInventory();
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

            RichTextDefaults.FontResolver = fontName => _fontSystem.GetFont(25);

            MenuItem start = new()
            {
                Text = "/f[]Start Game",
            };

            start.Selected += (sender, args) =>
            {
                if (!_game.lobbyDone) ShowLobby();
                else ShowInGame();
            };

            MenuItem options = new()
            {
                Text = "/f[]Options",
            };

            options.Selected += (sender, args) =>
            {
                ShowOptions();
            };

            MenuItem exit = new()
            {
                Text = "/f[]Quit",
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
                Dictionary<string, JsonElement> jsonConfig = Utils.getParsedJsonDict(ref config);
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
            foreach (Player player in _game.Players)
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

                Label inventoryLabel = new()
                {
                    Text = "Player " + playerIndex + ":",
                    Font = _fontSystem.GetFont(32)
                };

                Grid.SetColumn(inventoryLabel, 0);
                grid.Widgets.Add(inventoryLabel);

                for (int j = 1; j < 4; j++)
                {
                    TextureRegion tex;
                    if (player.GetInventoryIndex() == j - 1)
                    {
                        tex = new TextureRegion(Art.InventoryBackgroundSelected);
                    }
                    else
                    {
                        tex = new TextureRegion(Art.InventoryBackgroundUnselected);
                    }

                    var backgroundImage = new Image
                    {
                        Renderable = tex,
                        Scale = new Vector2(2, 2)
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
                        Scale = new Vector2(2, 2)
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

        private void _initLobby()
        {
            _lobbyPanel = new()
            {
                Background = new SolidBrush(Color.Black),
                HorizontalAlignment = HorizontalAlignment.Center,
                Border = new SolidBrush(Color.Gray),
                Height = 200,
                Width = 100,
                BorderThickness = new Thickness(1)
            };

            VerticalStackPanel teamInfo = new();

            //This is also redundant, don't repeat. TODO
            Label teamRedLabel = new()
            {
                Text = "Team Red:"
            };
            Label teamBlueLabel = new()
            {
                Text = "Team Blue:"
            };

            //Display team members. TODO: this is redundant code, simplify
            teamInfo.Widgets.Add(teamRedLabel);
            foreach (Player player in _game.Players)
            {
                if (player.Team.TeamNumber == 0)
                {
                    Label playerLabel = new()
                    {
                        Text = "Player " + player._playerIndex
                    };
                    teamInfo.Widgets.Add(playerLabel);
                }
            }
            teamInfo.Widgets.Add(teamBlueLabel);
            foreach (Player player in _game.Players)
            {
                if (player.Team.TeamNumber == 1)
                {
                    Label playerLabel = new()
                    {
                        Text = "Player " + player._playerIndex
                    };
                    teamInfo.Widgets.Add(playerLabel);
                }
            }
            _lobbyPanel.Widgets.Add(teamInfo);

            Label buttonText = new()
            {
                Text = "Start Game"
            };
            Button startButton = new()
            {
                Content = buttonText
            };
            startButton.Click += (sender, args) =>
            {
                _game.lobbyDone = true;
                _game.PrepareGame();
            };
            teamInfo.Widgets.Add(startButton);
        }

        public void Draw()
        {
            if (_game.GameState == GameState.InGame)
            {
                _initInventory();
                _desktop.Root = _inventoryPanel;
            }

            _desktop.Render();
        }

        public void ShowMainMenu()
        {
            _game.GameState = GameState.MainMenu;
            _desktop.Root = _mainMenu;
        }

        public void ShowOptions()
        {
            _mainMenu.Widgets.Add(_optionsMenu);
        }

        public void ShowInGame()
        {
            _game.GameState = GameState.InGame;
            _desktop.Root = _inventoryPanel;
        }

        public void ShowLobby()
        {
            _game.GameState = GameState.Lobby;
            _desktop.Root = _lobbyPanel;
        }

        public void UpdateLobby()
        {
            _initLobby();
        }
    }
}
