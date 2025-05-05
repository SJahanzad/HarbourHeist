using System;
using Myra.Graphics2D.UI;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class SettingsSlider
    {
        public Label Label { get; private set; }
        public HorizontalSlider Slider { get; private set; }
        public Widget Container { get; private set; }

        public Action<float> OnValueChanged { get; set; }

        private readonly string _labelText;
        private readonly float _stepSize = 5f;

        public SettingsSlider(string labelText, float min, float max, float initial)
        {
            _labelText = labelText;

            Label = new Label
            {
                Text = $"{_labelText}: {initial}"
            };

            Slider = new HorizontalSlider
            {
                Minimum = min,
                Maximum = max,
                Value = SnapToStep(initial)
            };

            Slider.ValueChanged += (s, e) =>
            {
                Slider.Value = SnapToStep(Slider.Value); // Snap
                Label.Text = $"{_labelText}: {Slider.Value:F0}";

                // Custom callback (e.g., update game state)
                OnValueChanged?.Invoke(Slider.Value);
            };

            var panel = new VerticalStackPanel
            {
                Spacing = 2
            };
            panel.Widgets.Add(Label);
            panel.Widgets.Add(Slider);

            Container = panel;
        }

        private float SnapToStep(float value)
        {
            return (float)Math.Round(value / _stepSize) * _stepSize;
        }

        public float Value => Slider.Value;
    }

}