using Godot;
using System;

public partial class Instructions : Node
{
    private GameManager _gameManager;
    public override void _Ready()
    {
        _gameManager = GameManager.Instance;
    }

    public override void _Process(double delta)
    {
        if(Input.IsActionJustPressed(_gameManager.DebugInputPrefix + "NE_Action"))
        {
            _gameManager.StartGame();
        }
    }

}
