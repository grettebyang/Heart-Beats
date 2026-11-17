using Godot;
using System;

public partial class DifficultyBar : TextureProgressBar
{
	[Export] private Color _easyColor;
	[Export] private Color _hardColor;

	private double _toValue;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//Modulate = _easyColor.Lerp(_hardColor, (float)Value/100f);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Value != _toValue)
		{
			Value = Math.Ceiling(Double.Lerp(Value, _toValue, 15 * delta));
			//Modulate = _easyColor.Lerp(_hardColor, (float)Value/100f);
		}
	}

	public void UpdateValue(double newValue)
	{
		_toValue = newValue * 100;
	}
}
