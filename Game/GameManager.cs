using Godot;
using System;

public partial class GameManager : Node
{
	// Singleton
	private static readonly GameManager instance = new GameManager();
	private GameManager(){}
	public static GameManager Instance { get; private set; }

	// References
	private BeatKeeper _beatKeeper;

	// Scene loading
	private Node _mainScene { get; set; }
	private Node _levelScene;
	private string _mainMenuScene = "res://UI/MainMenu.tscn";
	private string _mainLevelScene = "res://Scenes/Game.tscn";

	// Game
	public bool _gameInSession { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		_beatKeeper = BeatKeeper.Instance;
		_mainScene = GetNode<Node2D>("/root/Main");
		GotoScene(_mainMenuScene);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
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

	public void StartGame()
	{
		_gameInSession = true;
		GotoScene(_mainLevelScene);
	}

	public void GameEnd()
	{
		_gameInSession = false;
		GotoScene(_mainMenuScene);
	}
}
