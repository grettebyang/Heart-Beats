using Godot;
using System;

public partial class Instructions : Node
{
    public override void _Process(double delta)
    {
        if(Input.IsActionJustPressed("NE_Action"))
        {
            GameManager.Instance.StartGame();
        }
    }

}
