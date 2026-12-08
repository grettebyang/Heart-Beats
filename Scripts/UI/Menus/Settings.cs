using Godot;
using System;

public partial class Settings : Node
{
    // Buttons
    [Export] private Control _buttonsList;
    [Export] private DifficultySelect _difficultySettings;

    public GameManager _gameManager;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameManager = GameManager.Instance;
        Godot.Collections.Array<Node> buttons = _buttonsList.GetChildren();
        (buttons[0] as SwitchButtonTemplate).SetSwitchState(_gameManager.Options.Doubles);
        (buttons[1] as SwitchButtonTemplate).SetSwitchState(_gameManager.Options.RestrictedDirections);
        (buttons[2] as SwitchButtonTemplate).SetSwitchState(_gameManager.Options.StaticDifficulty);
        //_difficultySettings.Visible = _gameManager.Options.StaticDifficulty;
        ((Button)_buttonsList.GetChild(0)).GrabFocus();

        _difficultySettings.OnSelectedDifficulty += SelectDifficutly;
        _difficultySettings.SetSelectedDifficultyButton(_gameManager.Options.Difficulty);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ToggleDoubles(bool on)
	{
		_gameManager.Options.Doubles = on;
    }

    public void ToggleLRArrows(bool on)
    {
        _gameManager.Options.RestrictedDirections = on;
    }

    public void ToggleStaticDifficulty(bool on)
    {
        _gameManager.Options.StaticDifficulty = on;
        //_difficultySettings.Visible = on;
    }

    public void SelectDifficutly(int difficulty)
    {
        _gameManager.Options.Difficulty = difficulty;
    }

    public void QuitButtonPressed()
    {
        _gameManager.ReturnToMenu();
    }
}
