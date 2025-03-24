using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FontStashSharp.RichText;
using Microsoft.Xna.Framework;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class OptionsMenu
    {
        public Window Window { get; set; }
        public UI UI { get; set; }

        public OptionsMenu(UI ui)
        {
            UI = ui;
        }

        public void Initialize()
        {
            RichTextDefaults.FontResolver = fontName => UI.FontSystem.GetFont(20);

            VerticalStackPanel optionsMenuContent = new();
            HorizontalStackPanel optionsMenuContentSplit = new();
            VerticalStackPanel optionsMenuContentSplitLabels = new();
            VerticalStackPanel optionsMenuContentSplitValues = new();
            HorizontalStackPanel optionsMenuContentButtons = new();

            string jsonString = File.ReadAllText("Content/config.json");
            Dictionary<string, object> config = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString);
            foreach (var kvp in config)
            {
                var label = new Label
                {
                    Font = UI.FontSystem.GetFont(20),
                    Text = kvp.Key,
                    Margin = new Thickness(2)
                };
                optionsMenuContentSplitLabels.Widgets.Add(label);

                var textBox = new TextBox
                {
                    Font = UI.FontSystem.GetFont(20),
                    Text = kvp.Value.ToString(),
                    Margin = new Thickness(2)
                };
                textBox.TextChanged += (sender, args) =>
                {
                    config[kvp.Key] = textBox.Text; //JsonDocument.Parse(textBox.Text).RootElement;
                };
                optionsMenuContentSplitValues.Widgets.Add(textBox);
            }

            Label saveButtonLabel = new Label
            {
                Text = "/f[]Save & Apply"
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
                File.WriteAllText("Content/config.json", JsonSerializer.Serialize(jsonConfig));
                ConfigurationManager.LoadConfig();
            };

            optionsMenuContentSplit.Widgets.Add(optionsMenuContentSplitLabels);
            optionsMenuContentSplit.Widgets.Add(optionsMenuContentSplitValues);
            optionsMenuContent.Widgets.Add(optionsMenuContentSplit);
            optionsMenuContentButtons.Widgets.Add(saveButton);
            optionsMenuContent.Widgets.Add(optionsMenuContentButtons);

            Window = new()
            {
                Title = "/f[]Options",
            };

            Window.Content = optionsMenuContent;
        }
        public void Draw()
        {

        }

        public void Update()
        {
            
        }
    }
}