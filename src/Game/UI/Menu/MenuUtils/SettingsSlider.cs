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
                Slider.Value = SnapToStep(Slider.Value); 
                Label.Text = $"{_labelText}: {Slider.Value:F0}";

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

        public void Left()
        {
            if (Slider.Value > Slider.Minimum)
            {
                Slider.Value = SnapToStep(Slider.Value - _stepSize);
            }
        }

        public void Right()
        {
            if (Slider.Value < Slider.Maximum)
            {
                Slider.Value = SnapToStep(Slider.Value + _stepSize);
            }
        }

        private float SnapToStep(float value)
        {
            return (float)Math.Round(value / _stepSize) * _stepSize;
        }

        public void HighlightText(bool isHighlighted)
        {
            Label.TextColor = isHighlighted ? Color.Yellow : Color.White;
        }


        public float Value => Slider.Value;
    }

}