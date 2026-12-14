using Godot;
using System;
using Godot.Collections;
using System.ComponentModel;

public delegate void ArrowHit(int noteCountIncrement, int accuracy);

public enum Accuracy
{
	OK,
	GOOD,
	PERFECT
}

public partial class ArrowManager : Node
{
	private static String[] DirectionalInputMappings =
	{
		"Left",
		"Down",
		"Up",
		"Right"
	};

	// Singleton
	private static readonly ArrowManager _instance = new ArrowManager();
	private ArrowManager(){}
	public static ArrowManager Instance { get; private set; }
	public ArrowPool _arrowPool;
	public int[] _indicesInUse;
	public int _activeArrows = 0;
	public int _arrowsSpawned = 0;
	public int _maxArrows = 64;
	private Vector2[] BeatLinePositions = new Vector2[4];
	private bool[] DirectionButtonsPressed = new bool[4];

	//Signals
	public event ArrowHit OnArrowHit;
	public event Notify OnArrowMiss;

	//Dependencies
	[Export] private BeatLine BeatLine;
	[Export] private float ArrowSpeed = 5.0f;
	private GameManager _gameManager;

	public void UpdateActiveArrows(float metronomeDelta)
	{
		GetInput();
		//Update arrows positions
		for(int i = 0; i < _activeArrows; i++)
		{
			Arrow arrow = _arrowPool.Arrows[_indicesInUse[i]];
			if(arrow.State != EArrowState.ROLLING)
			{
				continue;
			}
			arrow.UpdateArrow(metronomeDelta, ArrowSpeed);
		}

		for(int i = 0; i < 4; i++)
		{
			if(DirectionButtonsPressed[i])
			{
				int arrowIndex = BeatLine.GetArrowInBeatWindow(i);
				if(arrowIndex >= 0)
				{
					Arrow arrow = _arrowPool.Arrows[_indicesInUse[arrowIndex]];
					float distance = Math.Abs(BeatLine.Position.Y - arrow.Position.Y);
					int accuracy = 0;
					if(distance < 25)
					{
						accuracy = 2;
					}
					else if(distance < 45)
					{
						accuracy = 1;
					}
					OnArrowHit.Invoke((int)arrow.ArrowColor, accuracy);
					arrow.ArrowHit();
					_arrowPool.ReturnArrow(_indicesInUse[arrowIndex]);

					// flash arrow
					BeatLine.FlashArrow(i);
				}
			}
		}
	}

	private void OnArrowMissed(int arrowIndex)
	{
		Arrow arrow = _arrowPool.Arrows[_indicesInUse[arrowIndex]];
		OnArrowMiss.Invoke();
		arrow.DespawnArrow();
		_arrowPool.ReturnArrow(_indicesInUse[arrowIndex]);
	}

	private void GetInput()
	{
		for(int i = 0; i < 4; i++)
		{
			DirectionButtonsPressed[i] = Input.IsActionJustPressed(_gameManager.DebugInputPrefix + DirectionalInputMappings[i]);
			if(DirectionButtonsPressed[i])
			{
				BeatLine.ScaleArrow(i, true);
			}
			else if(Input.IsActionJustReleased(_gameManager.DebugInputPrefix + DirectionalInputMappings[i]))
			{
				BeatLine.ScaleArrow(i, false);
			}
		}
	}

	public void Pause(bool pause)
	{
		if(!pause)
		{
			ScaleAllArrowsDown();
		}
	}

	private void ScaleAllArrowsDown()
	{
		for(int i = 0; i < 4; i++)
		{
			BeatLine.ScaleArrow(i, false);
		}
	}

	public void SpawnArrow(float spacing, int direction, EArrowColor arrowColor)
	{
		// Calculate spawn position
		Vector2 spawnPosition = new Vector2(BeatLinePositions[direction].X, BeatLinePositions[direction].Y + spacing * ArrowSpeed);

		int index;
		Arrow arrow = _arrowPool.GetAvailableArrow(out index);
		arrow.SpawnArrow(spawnPosition, (EDirection)direction, arrowColor);
		if(arrow.Index == -1) // if this arrow is being spawned for the first time
		{
			arrow.Index = _activeArrows;
			_indicesInUse[_activeArrows] = index;
			_activeArrows++;
		}
	}

	public void ResetAllArrows()
	{
		// _arrowPool.ResetAllArrowsInPool();
		// for(int i = 0; i < _activeArrows; i++)
		// {
		// 	int index = _indicesInUse[i];
		// 	_arrowPool.Arrows[index].ResetArrow();
		// 	_arrowPool.ReturnArrow(index);
		// }
		_arrowPool.FreeArrows();
		_activeArrows = 0;
		BeatLine.Reset();
	}

	public void StartLevel()
	{
		if(_arrowPool == null)
		{
			_arrowPool = ArrowPool.Instance;
		}
		_arrowPool.GameStart(_maxArrows);
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		_arrowPool = ArrowPool.Instance;
		_gameManager = GameManager.Instance;
		//_arrowPool.GameStart(_maxArrows);
		
		_indicesInUse = new int[_maxArrows];

		for(int i = 0; i < 4; i++)
		{
			BeatLinePositions[i] = BeatLine.Arrows[i].GlobalPosition;
		}

		// Hook signals
		BeatLine.OnArrowExited += OnArrowMissed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
