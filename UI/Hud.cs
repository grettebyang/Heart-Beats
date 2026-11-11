using Godot;
using System;

public partial class Hud : Control
{
    [Export] private Label BPMLabel;
    [Export] private Label TotalNotesLabel;
    [Export] private Label TotalComboLabel;
    [Export] private Label StreakComboLabel;
    [Export] private ProgressBar DifficultyBar;

    public override void _Ready()
    {
        BeatKeeper beatKeeper = BeatKeeper.Instance;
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
    }

    public override void _ExitTree()
    {
        BeatKeeper beatKeeper = BeatKeeper.Instance;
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
    }

    private void UpdateBPMLabel(int newBPM)
    {
        BPMLabel.Text = newBPM.ToString();
    }

    private void UpdateTotalNotesLabel(int newTotal)
    {
        TotalNotesLabel.Text = newTotal.ToString();
    }

    private void UpdateTotalComboLabel(int newTotal)
    {
        TotalComboLabel.Text = newTotal.ToString();
    }

    private void UpdateStreakComboLabel(int newStreak)
    {
        StreakComboLabel.Text = newStreak.ToString();
    }

    private void UpdateDifficultyBar(float newLevel)
    {
        DifficultyBar.Value = newLevel;
    }
}
