using Myra.Graphics2D.UI;

namespace GameLab
{
    public class MenuLabel : Label
    {
        public MenuLabel(string text, UI ui)
        {
            // Set default properties for the button
            Text = text;
            Font = ui.FontSystem.GetFont(UI.FONT_SIZE);
            HorizontalAlignment = HorizontalAlignment.Center;
            VerticalAlignment = VerticalAlignment.Center;
        }
    }
}

