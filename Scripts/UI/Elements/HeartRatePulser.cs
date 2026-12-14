using Godot;
using System;

public partial class HeartRatePulser : Control
{
	[Export] private Vector2 _pulseScale = new Vector2(1.2f, 1.2f);
	private Vector2 _baseScale;
    private float _beatTime;
    private float _timePassed;
    public int BPM;
    public override void _Ready()
    {
		_baseScale = Scale;
		PivotOffsetRatio = new Vector2(.5f, .5f);
        _beatTime = 60f / BPM;
    }

    public override void _Process(double delta)
    {
        _timePassed += (float)delta;
        if(_timePassed >= _beatTime)
        {
            _timePassed -= _beatTime;

            //Pulse
		    Scale = _pulseScale;
        }

        if(Scale > _baseScale)
        {
            Scale = Scale.Lerp(_baseScale, 20f * (float)delta);
        }
    }

    public void UpdateHeartRate(int heartRate)
    {
        BPM = heartRate;
        _beatTime = 60f / BPM;
    }

}
