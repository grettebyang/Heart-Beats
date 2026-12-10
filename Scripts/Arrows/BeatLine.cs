using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public delegate void ArrowExited(int arrowIndex);
public partial class BeatLine : Area2D
{
	[Export] public Sprite2D[] Arrows;
	[Export] private Vector2 _upScale = new Vector2(.6f, .6f);
	[Export] private Vector2 _baseScale = new Vector2(.5f, .5f);
	[Export] private Color _flashColor;
	[Export] private Color _baseColor;
	private float _intensity = 0;

	// Arrow queues
	public Queue<int>[] QueuedArrows = new Queue<int>[4];

	// Signals
	public event ArrowExited OnArrowExited;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Reset();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		foreach(Sprite2D arrow in Arrows)
		{
			if(arrow.Modulate != _baseColor)
			{
				arrow.Modulate = arrow.Modulate.Lerp(_baseColor, 15 * (float)delta);
			}
		}
	}

	public void Reset()
	{
		for(int i = 0; i < 4; i++)
		{
			QueuedArrows[i] = new Queue<int>();
		}
	}

	public int GetArrowInBeatWindow(int direction)
	{
		//GD.Print("queued arrows: " + QueuedArrows[direction].Count);
		if(QueuedArrows[direction].Count > 0)
		{
			int index = QueuedArrows[direction].Dequeue();
			//GD.Print("dequeue arrow " + index);
			return index;
		}
		return -1;
	}

	public void OnAreaEntered(Area2D area)
	{
		if(area is Arrow)
		{
			Arrow arrow = (Arrow)area;
			((Arrow)area).InBeatWindow = true;

			QueuedArrows[(int)arrow.ArrowDirection].Enqueue(arrow.Index);
			//GD.Print("enqueue " + arrow.Index);
		}
	}

	public void OnAreaExited(Area2D area)
	{
		if(area is Arrow)
		{
			Arrow arrow = (Arrow)area;

			if(arrow.InBeatWindow)
			{
				((Arrow)area).InBeatWindow = false;
				QueuedArrows[(int)arrow.ArrowDirection].Dequeue();
				OnArrowExited.Invoke(arrow.Index);
				//GD.Print("dequeue arrow " + arrow.Index);
			}
		}
	}

	public void ScaleArrow(int index, bool scaleUp)
	{
		if(scaleUp)
		{
			Arrows[index].Scale = _upScale;
		}
		else
		{
			Arrows[index].Scale = _baseScale;
		}
	}

	public void FlashArrow(int index)
	{
		_intensity = 1.5f;
		Sprite2D arrow = Arrows[index];
		// arrow.Modulate = Modulate.SrgbToLinear();
		// arrow.Modulate *= (float)Math.Pow(2, _intensity);
		// arrow.Modulate = Modulate.LinearToSrgb();
		arrow.Modulate = _flashColor;
	}
}
