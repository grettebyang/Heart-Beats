using Godot;
using System;
using System.Collections.Generic;

public delegate void PauseGame(bool pause);

public class OptionsSettings()
{
	public bool Doubles = true;
	public bool RestrictedDirections = false;
	public bool StaticDifficulty = false;
	public int Difficulty = 1;
}

public partial class GameManager : Node
{
	// Singleton
	private static readonly GameManager instance = new GameManager();
	private GameManager(){}
	public static GameManager Instance { get; private set; }

	// References
	private BeatKeeper _beatKeeper;
	private SaveManager _saveManager;
	public Node HypeRate;
	public int CurrentBPM = 90;

	// HypeRate
	private bool _hypeRateConnected = false;
	private float _connectionAttemptTimer = 0;

	// Scene loading
	private Node _mainScene { get; set; }
	private Node _levelScene;
	private string _mainMenuScene = "res://Scenes/GameScenes/MainMenu.tscn";
	private string _mainLevelScene = "res://Scenes/GameScenes/Game.tscn";
	private string _instructionsScene = "res://Scenes/GameScenes/Instructions.tscn";
	private string _calibrationScene = "res://Scenes/GameScenes/RhythmCalibration.tscn";
    private string _settingsScene = "res://Scenes/GameScenes/Settings.tscn";

    // Game
    public bool GameInSession { get; private set; }
	public float AudioCalibrationOffset = 0;
	public bool Paused { get; private set; } = false;
	public int HighScore = 0;
	public OptionsSettings Options = new OptionsSettings();

	// Signals
	public event PauseGame OnGamePaused;
	public event Notify OnGameEnded;


	// Debug mode
	public bool DebugMode = false;
	public String DebugInputPrefix = "";

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;

		_saveManager = SaveManager.Instance;
		LoadSaveData();

		_mainScene = GetNode<Node2D>("/root/Main");
		GotoScene(_mainMenuScene);

		// Initialize HypeRate
		InitializeHypeRate();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(GameInSession && Input.IsActionJustPressed(DebugInputPrefix + "Start"))
		{
			TogglePause(!Paused);
		}

		if(Input.IsActionJustPressed("Toggle_Debug_Mode"))
		{
			DebugMode = !DebugMode;
			if(DebugMode)
			{
				DebugInputPrefix = "Debug_";
			}
			else
			{
				DebugInputPrefix = "";
			}
		}

		if(!_hypeRateConnected)
		{
			_connectionAttemptTimer += (float)delta;
            if(_connectionAttemptTimer >= 5)
            {
                InitializeHypeRate();
                _connectionAttemptTimer = 0;
            }
		}
	}

	public async void GotoScene(string path)
	{
		CallDeferred(MethodName.DeferredGotoScene, path);
	}

	public void DeferredGotoScene(string path)
	{
		if(_mainScene.GetChildren(false).Count > 0)
		{
			_mainScene.GetChild(-1).Free();
		}
		Node scene = (Node)GD.Load<PackedScene>(path).Instantiate();
		_mainScene.AddChild(scene);
		_levelScene = scene;
	}

	private void InitializeHypeRate()
	{
		HypeRate = GetNode<Node>("/root/HypeRate");

		if((bool)HypeRate.Call("connect_to_server"))
		{
			// Hook signals
			HypeRate.Connect("heartbeat_received", Callable.From<String, int>(HeartbeatReceived));
			HypeRate.Connect("connected", Callable.From(HypeRateConnected));
			_hypeRateConnected = true;
		}
	}

	public void HypeRateConnected()
	{
		GD.Print("hype rate connected");
		if((bool)HypeRate.Call("join_heartbeat_channel", HypeRateSessionData.SessionID))
		{
			GD.Print("joined channel");
		}
	}

	public void HeartbeatReceived(String channelName, int heartBeat)
	{
		GD.Print("Heart rate: " + heartBeat);	
		CurrentBPM = heartBeat;
	}

	public void TogglePause(bool pause)
	{
		Paused = pause;
		OnGamePaused?.Invoke(Paused);
	}

	public void StartGame()
	{
		GameInSession = true;
		TogglePause(false);
		GotoScene(_mainLevelScene);
	}

	public void GameEnd()
	{
		GameInSession = false;
		TogglePause(false);
		OnGameEnded?.Invoke();
		ReturnToMenu();
	}

	public void PlayGame()
	{
		GotoScene(_instructionsScene);
	}

	public void ReturnToMenu()
	{
		GotoScene(_mainMenuScene);
	}

	public void CalibrateRhythm()
	{
		AudioCalibrationOffset = 0;
		GotoScene(_calibrationScene);
    }

	public void Settings()
    {
        GotoScene(_settingsScene);
    }


    // Save & Load
    public void LoadSaveData()
	{
		JSONSaveData save = _saveManager.GetSaveData();
		AudioCalibrationOffset = save.AudioCalibrationOffset;
		HighScore = save.HighScore;
		save.OptionsData.GetOptionsSave(ref Options);
	}

	public void SaveHighScore(int avgBPM, int totalCombo, int totalNotes, int highestStreak, int[] colorArrowsHit, int[] accuracyArrowsHit)
	{
		// song has ended
		GameInSession = false;
		if(highestStreak > HighScore)
		{
			HighScore = highestStreak;
			_saveManager.SaveHighScore(HighScore);
		}
	}

	// Quit game
	public void QuitGame()
	{
		_saveManager.SaveAudioCalibration(AudioCalibrationOffset);
		_saveManager.SaveOptions(Options);
		_saveManager.OverwriteSaveFile();

		GetTree().Quit();
	}
}
