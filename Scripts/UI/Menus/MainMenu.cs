using Godot;
using System;

public partial class MainMenu : Node2D
{
	private GameManager _gameManager;

	// Buttons
	[Export] private Control _buttonsList;

	// Labels
	[Export] private Label _highScore;
	[Export] private Label _heartRate;
	[Export] private Label _hypeRateSessionID;
	[Export] private HeartRatePulser _heartPulser;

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
		OnPlayButtonPressed += _gameManager.PlayGame;
		OnCalibrationButtonPressed += _gameManager.CalibrateRhythm;
        OnOptionsPressed += _gameManager.Settings;
        OnQuitButtonPressed += _gameManager.QuitGame;

		// HypeRate signals
		_gameManager.HypeRate.Connect("heartbeat_received", Callable.From<String, int>(HeartRateUpdated));
		_gameManager.HypeRate.Connect("disconnected", Callable.From(HeartRateDisconnected));

		((Button)_buttonsList.GetChild(0)).GrabFocus();
	}

    public override void _ExitTree()
    {
		_gameManager = GameManager.Instance;

		// Disconnect HypeRate signals
		_gameManager.HypeRate.Disconnect("heartbeat_received", Callable.From<String, int>(HeartRateUpdated));
		_gameManager.HypeRate.Disconnect("disconnected", Callable.From(HeartRateDisconnected));
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public void HeartRateDisconnected()
	{
		_heartRate.Text = "Less than three";
		_hypeRateSessionID.Text = "Not Connected!";
		_heartPulser.ProcessMode = ProcessModeEnum.Disabled;
	}

	public void HeartRateUpdated(String channelName, int heartBeat)
	{
		_heartRate.Text = heartBeat.ToString();
		_hypeRateSessionID.Text = channelName;

		_heartPulser.ProcessMode = ProcessModeEnum.Inherit;
		_heartPulser.UpdateHeartRate(heartBeat);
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
