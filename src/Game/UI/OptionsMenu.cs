using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Myra.Graphics2D;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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
            ScrollViewer scroll = new();
            VerticalStackPanel vert = new();

            string jsonString = File.ReadAllText("Content/Config/config.json");
            Dictionary<string, object> config = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString);
            foreach (var kvp in config)
            {
                HorizontalSplitPane row = new();
                ScrollViewer scrollValue = new();

                var label = new Label
                {
                    Font = UI.FontSystem.GetFont(30),
                    Text = kvp.Key,
                    Margin = new Thickness(2)
                };
            
                var textBox = new TextBox
                {
                    Font = UI.FontSystem.GetFont(30),
                    Text = kvp.Value.ToString(),
                    Margin = new Thickness(2)
                };
                textBox.TextChanged += (sender, args) =>
                {
                    config[kvp.Key] = textBox.Text;
                };

                row.Widgets.Add(label);
                scrollValue.Content = textBox;
                row.Widgets.Add(textBox);
                vert.Widgets.Add(row);
            }

            Label saveButtonLabel = new Label
            {
                Text = "Save & Apply",
                Font = UI.FontSystem.GetFont(30)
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
                Dictionary<string, JToken> jsonConfig = Utils.GetParsedJsonDict(ref config);
                File.WriteAllText("Content/Config/config.json", JsonConvert.SerializeObject(jsonConfig, formatting: Formatting.Indented));
                ConfigurationManager.LoadConfig();
            };

            vert.Widgets.Add(saveButton);
            scroll.Content = vert;

            Window = new()
            {
                Title = "Options",
                Height = 618,
                Width = 1000
            };

            Window.Content = scroll;
        }
        public void Draw()
        {

        }

        public void Update()
        {
            
        }
    }
}
