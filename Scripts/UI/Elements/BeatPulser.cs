using Godot;
using System;

public partial class BeatPulser : Control
{
	[Export] private Vector2 _pulseScale = new Vector2(1.2f, 1.2f);
	private Vector2 _baseScale;

	public void Pulse()
	{
		Scale = _pulseScale;
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_baseScale = Scale;
		PivotOffsetRatio = new Vector2(.5f, .5f);
		BeatKeeper.Instance.OnBeat += Pulse;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if(Scale > _baseScale)
        {
            Scale = Scale.Lerp(_baseScale, 20f * (float)delta);
        }
	}
}
