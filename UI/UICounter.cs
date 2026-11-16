using Godot;
using System;

public partial class UICounter : Control
{
    [Export] private Label _counterLabel;
    [Export] private Vector2 _upScale = new Vector2(1.3f, 1.3f);
    private Vector2 _baseScale;

    private string _startingValue;

    public override void _Ready()
    {
        _baseScale = Scale;
        _startingValue = _counterLabel.Text;
    }
    public override void _Process(double delta)
    {
        if(Scale > _baseScale)
        {
            Scale = Scale.Lerp(_baseScale, 20f * (float)delta);
        }
    }

    public void UpdateAndPulse(int newValue)
    {
        UpdateValue(newValue);
        Scale = _upScale;
    }

    public void UpdateValue(int newValue)
    {
        _counterLabel.Text = newValue.ToString();
    }

    public void Reset()
    {
        _counterLabel.Text = _startingValue;
    }
}
