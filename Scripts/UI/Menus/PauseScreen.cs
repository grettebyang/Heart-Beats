using Godot;
using System;

public partial class PauseScreen : Control
{
	[Export] private Button _focusButton;

	public void Pause(bool pause)
	{
		if(pause)
		{
			ProcessMode = ProcessModeEnum.Always;
			_focusButton.GrabFocus();
		}
		else
		{
			ProcessMode = ProcessModeEnum.Disabled;
		}
		Visible = pause;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
