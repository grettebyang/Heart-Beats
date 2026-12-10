using Godot;
using System;

public partial class Hud : Control
{
	[Export] private Label BPMLabel;
	[Export] private UICounter TotalNotesLabel;
	[Export] private UICounter TotalComboLabel;
	[Export] private UICounter StreakComboLabel;
	[Export] private DifficultyBar DifficultyBar;
	[Export] private EndCard EndCard;
	[Export] private Control GameCard;
	[Export] private AnimationPlayer _animationPlayer;
	[Export] private AccuracyFeedback _accuracyFeedback;

	[Export] private PauseScreen PauseScreen;

	private BeatKeeper beatKeeper;
	private GameManager _gameManager;

	public override void _Ready()
	{
		_gameManager = GameManager.Instance;
		GameCard.Visible = true;
		EndCard.Visible = false;

		// Hook signals
		_gameManager.OnGamePaused += PauseGame;
	}

	private void HookBeatKeeperSignals()
	{
		beatKeeper = BeatKeeper.Instance;
		if(beatKeeper == null)
		{
			GD.PrintErr("BeatKeeper does not exist!");
			return;
		}
		beatKeeper.OnTotalNotesUpdated += UpdateTotalNotesLabel;
		beatKeeper.OnTotalComboUpdated += UpdateTotalComboLabel;
		beatKeeper.OnStreakComboUpdated += UpdateStreakComboLabel;
		beatKeeper.OnBPMUpdated += UpdateBPMLabel;
		beatKeeper.OnSequenceNoteCountUpdated += UpdateDifficultyBar;
		beatKeeper.OnSongEnded += LevelEnd;
		beatKeeper.OnShowFeedback += UpdateFeedbackLabel;
		UpdateDifficultyBar(beatKeeper.DifficultyLevel);
		UpdateBPMLabel(beatKeeper.BPM);
	}

    public override void _Process(double delta)
    {
        if(beatKeeper == null)
		{
			HookBeatKeeperSignals();
		}
    }

	public void LevelEnd(int avgBPM, int totalCombo, int totalNotes, int highestStreak, int[] colorArrowsHit, int[] accuracyArrowsHit)
	{
		_animationPlayer.Play("EndingCardAnimation");
		
		EndCard.ProcessMode = ProcessModeEnum.Always;
		EndCard.SetEndCardValues(avgBPM, totalCombo, totalNotes, highestStreak, colorArrowsHit, accuracyArrowsHit);
		GameCard.Visible = false;
		EndCard.Visible = true;
	}

	public override void _ExitTree()
	{
		if(beatKeeper == null)
		{
			GD.PrintErr("BeatKeeper does not exist!");
			return;
		}
		beatKeeper.OnTotalNotesUpdated -= UpdateTotalNotesLabel;
		beatKeeper.OnTotalComboUpdated -= UpdateTotalComboLabel;
		beatKeeper.OnStreakComboUpdated -= UpdateStreakComboLabel;
		beatKeeper.OnBPMUpdated -= UpdateBPMLabel;
		beatKeeper.OnSequenceNoteCountUpdated -= UpdateDifficultyBar;
		beatKeeper.OnShowFeedback -= UpdateFeedbackLabel;
		_gameManager.OnGamePaused -= PauseGame;
	}

	private void UpdateFeedbackLabel(int accuracy)
	{
		_accuracyFeedback.ShowFeedback(accuracy);
	}

	private void UpdateBPMLabel(int newBPM)
	{
		BPMLabel.Text = newBPM.ToString();
	}

	private void UpdateTotalNotesLabel(int newTotal)
	{
		TotalNotesLabel.UpdateValue(newTotal);
	}

	private void UpdateTotalComboLabel(int newTotal)
	{
		TotalComboLabel.UpdateValue(newTotal);
	}

	private void UpdateStreakComboLabel(int newStreak)
	{
		if(newStreak > 0)
		{
			StreakComboLabel.UpdateAndPulse(newStreak);
		}
		else
		{
			StreakComboLabel.UpdateValue(newStreak);
		}
	}

	private void UpdateDifficultyBar(float newLevel)
	{
		DifficultyBar.UpdateValue((double)newLevel);
	}

	public void RetryButtonPressed()
	{
		beatKeeper.RestartSong();
		EndCard.Reset();

		//Reset labels
		StreakComboLabel.Reset();
		TotalComboLabel.Reset();
		TotalNotesLabel.Reset();
		//BPMLabel.Reset();
		GameCard.Visible = true;
		
		_gameManager.TogglePause(false);
	}

	public void ReturnButtonPressed()
	{
		_gameManager.GameEnd();
	}

	public void ResumeButtonPressed()
	{
		_gameManager.TogglePause(false);
		//GD.Print("resume");
	}

	public void PauseGame(bool pause)
	{
		PauseScreen.Pause(pause);
	}
}
