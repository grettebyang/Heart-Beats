using Godot;
using System;
using System.Linq.Expressions;

public enum EDirection
{
	LEFT,
	DOWN,
	UP,
	RIGHT
}

public enum EArrowColor
{
	GREEN = -1,
	BLUE = 0,
	RED = 1
}

public enum EArrowState
{
	IDLE,
	ROLLING,
	FADE
}

public partial class Arrow : Area2D
{
	[Export] public Texture2D[] Image;
	[Export] public Color[] ImageColor;
	[Export] private Sprite2D Sprite;
	public EDirection ArrowDirection;
	public EArrowColor ArrowColor;
	public bool InBeatWindow = false;
	public EArrowState State = EArrowState.IDLE;
	public int Index = -1;
	private Vector2 _startPosition;
	
	private Color _fadeToModulate;
	private Color _baseModulate;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Visible = false;
		_fadeToModulate = Modulate;
		_fadeToModulate.A = 0;
		_baseModulate = Modulate;
		_startPosition = GlobalPosition;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(State == EArrowState.FADE)
		{
			Modulate = Modulate.Lerp(_fadeToModulate, 15f * (float)delta);
			if(Modulate.A <= 0)
			{
				State = EArrowState.IDLE;
			}
		}
	}

	public void UpdateArrow(float metDelta, float arrowSpeed)
	{
		GlobalPosition = GlobalPosition + Vector2.Up * metDelta * arrowSpeed;
	}

	public void SpawnArrow(Vector2 position, EDirection direction, EArrowColor color)
	{
		GlobalPosition = position;
		ArrowDirection = direction;
		ArrowColor = color;
		State = EArrowState.ROLLING;
		Visible = true;
		Modulate = _baseModulate;

		// Set image
		Sprite.Texture = Image[(int)direction];
		Sprite.Modulate = ImageColor[(int)color + 1];
	}

	public void DespawnArrow()
	{
		State = EArrowState.IDLE;
		Visible = false;
		InBeatWindow = false;
	}

	public void ResetArrow()
	{
		DespawnArrow();
		Index = -1;
		GlobalPosition = _startPosition;
	}

	public void ArrowHit()
	{
		State = EArrowState.FADE;
		InBeatWindow = false;
	}
}
