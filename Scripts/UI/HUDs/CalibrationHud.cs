using Godot;
using System;

public partial class CalibrationHud : Control
{
    [Export] private CalibrationEndCard _endCard;
    [Export] private Control _calibrationLabels;
	[Export] private Label _latencyLabel;

    public void CalibrationComplete(float latency)
    {
        _calibrationLabels.Visible = false;
        _endCard.ProcessMode = ProcessModeEnum.Always;
        _endCard.ShowCard(latency);
    }

    public void UpdateLatencyLabel(float latency)
    {
        _latencyLabel.Text = latency.ToString();
    }
}
