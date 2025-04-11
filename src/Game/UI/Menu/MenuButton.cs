using System;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.Brushes;
using Myra.Graphics2D.UI;

namespace GameLab
{
    public class MenuButton : Button
    {
        public MenuButton()
        {
            // Set default properties for the button
            Height = UI.BUTTON_HEIGHT;
            Border = new SolidBrush(Color.White);
            BorderThickness = UI.BORDER_THICKNESS;
            VerticalAlignment = VerticalAlignment.Stretch;
            HorizontalAlignment = HorizontalAlignment.Stretch;
        }

        public MenuButton(Widget content, EventHandler onClick) : this()
        {
            Content = content;
            Click += onClick;
        }
        
        public MenuButton(string text, UI ui, EventHandler onClick) : this(
            new MenuLabel(text, ui), 
            onClick
        )
        { }
    }
}

