using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public delegate void UpdateLatencyLabel(float latency);

public partial class RhythmCalibrator : Node
{
	[Export] private MeltyMidiPlayer _clicktrack;
	[Export] private CalibrationHud _hud;
	private GameManager _gameManager;
	public bool Rolling = false;

	private List<int> _sequence = new List<int>{ 1, 1, 1, 1 };
	private float _audioCalibrationOffset = 0;
	private bool _onBeat = false;
	private int _prevBeat = 0;
	private int _beatIndex = 0;
	private int _inputIndex = 0;
	private float _beatActualTime = 0;
	private bool _curBeatHit = false;
	private int _beatsHit = 0;
	private float _curDifference = 0;
	private float _avgDifference = 0;
	private bool _audioCalibrationComplete = false;

	// Signals
	public event UpdateLatencyLabel OnLatencyDisplay;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameManager = GameManager.Instance;
		_clicktrack.OnBarStart += CycleSequence;

		StartCalibration();
	}

	public void StartCalibration()
	{
		_clicktrack.RestartTrack();
		Rolling = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// update soundtrack
		_clicktrack.PlaySoundtrack();
		if(!Rolling)
		{
			return;
		}
		_clicktrack.UpdateSoundtrack();

		// gather input
		if(_clicktrack.BeatChanged)
		{
			OnBeat();
		}

		if(!_curBeatHit && Input.IsActionJustPressed("Up"))
		{
			_curBeatHit = true;
			_curDifference += _clicktrack._calibratedPlaybackPosition;
		}
	}

	private void CycleSequence(float timePassed)
	{
        for(int i = 0; i < _sequence.Count; i++)
		{
			
		}
	}

	public void OnBeat()
	{
		_onBeat = true;
		var curBeat = _clicktrack._curBeat;
		var beatDiff = curBeat - _prevBeat;
		_prevBeat = curBeat;
		if(beatDiff < 0)
		{
			_beatIndex += _clicktrack.SubdivisionsPerMeasure;
		}
		_beatIndex += beatDiff;
		GD.Print("beat index = " + _beatIndex);
		int beatIndexModulate = _beatIndex % 2;
		if (beatIndexModulate == 1) // on the on beat
		{
			_beatActualTime = _clicktrack._calibratedPlaybackPosition;
		}
		else if(beatIndexModulate == 0) // beat window has ended
		{
			//ResetBeatsPlayed();
			if(_curBeatHit)
			{
				_beatsHit++;
				float diff = _beatActualTime - _curDifference;
				// Compensate for loop, change late to make better
				if(Math.Abs(diff) > 1.0f)
				{
					diff += (float)_clicktrack._trackLength;
				}
				_avgDifference += diff;
				//GD.Print("Beat actual time: " + _beatActualTime);
				//GD.Print("Hit time: " + _curDifference);
				//GD.Print(diff);

				OnLatencyDisplay?.Invoke(diff);
				_hud.UpdateLatencyLabel(diff);

				_curDifference = 0.0f;
			}
			_curBeatHit = false;
			if(_beatsHit == 8 && !_audioCalibrationComplete)
			{
				_avgDifference /= 8;
				_audioCalibrationOffset = _avgDifference;
				GD.Print("Audio calibration complete");
				// End audio calibration
				EndAudioCalibration();
				return;
			}
			// else if(_beatsHit == 16)
			// {
			// 	_avgDifference /= 8;
			// 	_calibrationOffset = _avgDifference;
			// 	GD.Print("Rhythm calibration complete");
			// 	// End audio calibration
			// 	EndRhythmCalibration();
			// 	ResetBeatInput();
			// 	return;
			// }
		}
	}

	public void EndAudioCalibration()
	{
		Rolling = false;
		_hud.CalibrationComplete(_audioCalibrationOffset);
		//_hud.UpdateLatencyLabel(_audioCalibrationOffset);
		GameManager.Instance.AudioCalibrationOffset = _audioCalibrationOffset;
	}

	public void ReturnToMenu()
	{
		_gameManager.GameEnd();
	}
	
}
