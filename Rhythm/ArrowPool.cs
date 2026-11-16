using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public partial class ArrowPool : Node
{
	// Singleton
	private static readonly ArrowPool _instance = new ArrowPool();
	private ArrowPool(){}

	public Queue<int> AvailableIndices;
	public Arrow[] Arrows;
	public static ArrowPool Instance { get; private set; }
	public int ArrowCount;

	public Arrow GetAvailableArrow(out int index)
	{
		index = AvailableIndices.Dequeue();
		return Arrows[index];
	}

	public void ReturnArrow(int index)
	{
		AvailableIndices.Enqueue(index);
	}

	public Arrow PackedSceneInstantiate()
	{
		var scene = ResourceLoader.Load<PackedScene>("res://Rhythm/Arrow.tscn").Instantiate();
		Arrow d = (Arrow)scene;
		AddChild(scene);
		return d;
	}

	public void GameStart(int count)
	{
		ArrowCount = count;
		Arrows = new Arrow[ArrowCount];
		AvailableIndices = new Queue<int>();

		for(int i = 0; i < ArrowCount; i++)
		{
			Arrows[i] = PackedSceneInstantiate();
			AvailableIndices.Enqueue(i);
		}
	}

	public void FreeArrows()
	{
		for(int i = 0; i < ArrowCount; i++)
		{
			Arrows[i].Free();
		}
	}

	public void ResetAllArrowsInPool()
	{
		foreach(Arrow arrow in Arrows)
		{
			arrow.ResetArrow();
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;

		//GameStart(64);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
