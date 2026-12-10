using Godot;
using System;
using System.Numerics;
using Godot.Collections;

public partial class AccuracyFeedback : Label
{
    [Export] private Color _clearColor;
    [Export] private Color _baseColor;
    [Export] private Godot.Vector2 _pulseScale = new Godot.Vector2(1.2f, 1.2f);
    [Export] private Godot.Vector2 _baseScale = new Godot.Vector2(1.0f, 1.0f);
	private static String[] FeedbackText =
	{
		"OK",
		"Good!",
		"Perfect!"
	};

    public void ShowFeedback(int accuracy)
    {
        Text = FeedbackText[accuracy];
        Scale = _pulseScale;
        Modulate = _baseColor;
    }

    public override void _Ready()
    {
        
    }

    public override void _Process(double delta)
    {
        if(Modulate.A > 0)
        {
            Modulate = Modulate.Lerp(_clearColor, 10 * (float)delta);
        }
        if(Scale > _baseScale)
        {
            Scale = Scale.Lerp(_baseScale, 10 * (float)delta);
        }
    }

}
