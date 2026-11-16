using Godot;
using System;

public partial class MainMenu : Node2D
{
	private GameManager _gameManager;

	// Buttons
	[Export] private Control _buttonsList;

	// Signals
	public event Notify OnPlayButtonPressed;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameManager = GameManager.Instance;
		OnPlayButtonPressed += _gameManager.StartGame;

		((Button)_buttonsList.GetChild(0)).GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public void PlayButtonPressed()
	{
		OnPlayButtonPressed.Invoke();
	}
}
