using Godot;
using System;

public partial class EndCard : VBoxContainer
{
	[Export] private Label AverageBPMLabel;
	[Export] private Label TotalNotesLabel;
	[Export] private Label TotalComboLabel;
	[Export] private Label HighestStreakLabel;
	[Export] private Label RedArrowsLabel;
	[Export] private Label GreenArrowsLabel;
	[Export] private Label BlueArrowsLabel;
	[Export] private Label OKArrowsLabel;
	[Export] private Label GoodArrowsLabel;
	[Export] private Label PerfectArrowsLabel;
	[Export] private Button _focusButton;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Scale = Vector2.Zero;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// this only runs after the song ends and endcard is enabled
	}

	public void SetEndCardValues(int avgBPM, int totalCombo, int totalNotes, int highestStreak, int[] colorArrowsHit, int[] accuracyArrowsHit)
	{
		AverageBPMLabel.Text = avgBPM.ToString();
		TotalComboLabel.Text = totalCombo.ToString();
		TotalNotesLabel.Text = totalNotes.ToString();
		HighestStreakLabel.Text = highestStreak.ToString();
		GreenArrowsLabel.Text = colorArrowsHit[0].ToString();
		BlueArrowsLabel.Text = colorArrowsHit[1].ToString();
		RedArrowsLabel.Text = colorArrowsHit[2].ToString();
		OKArrowsLabel.Text = accuracyArrowsHit[0].ToString();
		GoodArrowsLabel.Text = accuracyArrowsHit[1].ToString();
		PerfectArrowsLabel.Text = accuracyArrowsHit[2].ToString();
		_focusButton.GrabFocus();
	}

	public void Reset()
	{
		Visible = false;
		ProcessMode = ProcessModeEnum.Disabled;
	}
}
