using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class ButtonTemplate : Button
{
	[Export] TextureRect HoverImage;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	virtual public void Hover()
	{
		HoverImage.Visible = true;
	}

	virtual public void Unhover()
	{
		HoverImage.Visible = false;
	}
}
