using Godot;
using System;

public partial class MainMenu : Node2D
{
	private GameManager _gameManager;

	// Buttons
	[Export] private Control _buttonsList;

	// Labels
	[Export] private Label _highScore;

	// Signals
	public event Notify OnPlayButtonPressed;
	public event Notify OnCalibrationButtonPressed;
    public event Notify OnOptionsPressed;
    public event Notify OnQuitButtonPressed;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameManager = GameManager.Instance;

		_highScore.Text = _gameManager.HighScore.ToString();

		// hook signals
		OnPlayButtonPressed += _gameManager.StartGame;
		OnCalibrationButtonPressed += _gameManager.CalibrateRhythm;
        OnOptionsPressed += _gameManager.Settings;
        OnQuitButtonPressed += _gameManager.QuitGame;

		((Button)_buttonsList.GetChild(0)).GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public void PlayButtonPressed()
	{
		OnPlayButtonPressed?.Invoke();
	}

	public void CalibrationButtonPressed()
	{
		OnCalibrationButtonPressed?.Invoke();
    }

    public void OptionsPressed()
    {
        OnOptionsPressed?.Invoke();
    }

    public void QuitButtonPressed()
	{
		OnQuitButtonPressed?.Invoke();
	}
}
