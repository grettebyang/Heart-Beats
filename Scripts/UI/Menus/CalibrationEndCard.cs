using Godot;
using System;

public partial class CalibrationEndCard : VBoxContainer
{
	[Export] private Button _focusButton;
	[Export] private Label _latencyLabel;

	public void ShowCard(float latency)
	{
		_latencyLabel.Text = latency.ToString();
		Visible = true;
		_focusButton.GrabFocus();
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
