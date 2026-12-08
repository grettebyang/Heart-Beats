using Godot;
using System;
using System.IO;
using MeltySynth;
using System.Numerics;
using System.Drawing;
using Godot.Collections;
using System.Collections.Generic;
using System.Dynamic;

public delegate void Notify();
public delegate void NotifySpawnArrows(float timePassed);

public struct SoundtrackStartingValues
{
	public SoundtrackStartingValues(float subdivisions, int bpm, int beatsPerMeasure)
	{
		Subdivisions = subdivisions;
		BPM = bpm;
		BeatsPerMeasure = beatsPerMeasure;
	}
	public float Subdivisions;
	public int BPM;
	public int BeatsPerMeasure;
}

public partial class MeltyMidiPlayer : AudioStreamPlayer
{
	// File paths - Ensure these are added to your export filters if building your game!
	[Export] public string MidiPath;
	[Export] public string SoundFontPath;
	[Export] public float Speed = 1.0f;

	private Synthesizer _synthesizer;
	private MidiFileSequencer _sequencer;
	private AudioStreamGeneratorPlayback _playback;
	
	private float[] _leftBuffer;
	private float[] _rightBuffer;
	private const int SampleRate = 44100;

	//Signals
	public event NotifySpawnArrows OnBarStart;

	//Metronome
	[Export]
	public float ActualSubdivisions = 4; // for internal use only
	[Export]
	public float NoteFrequency = 1;
	[Export]
	public int BPM;
	[Export]
	public int BeatsPerMeasure;
	public int MaxSubdivisions; // Max subdivisions
	
	public float Subdivisions; // determined by ActualSubdivisions and NoteFrequency, is the perceived subdivisions by BeatKeeper
	public int MaxSubdivisionsPerMeasure;
	public float SubdividedBPM;
	public int SubdivisionsPerMeasure;
	public float MetronomeDelta = 0;
	public float BeatDuration;
	public float ActualBeatDuration;
	private float _audioCalibrationOffset = 0;
	private float _curPlaybackPosition = 0;
	public float _calibratedPlaybackPosition { get; private set; } = 0;
	public float _trackLength { get; private set; }
	private float _lastBarTimeStamp = 0;
	private int _curBar = 0;
	public int _curBeat { get; private set; } = 1;
	[Export] private int _totalBars;
	private float _barDuration;
	public bool BeatChanged;
	[Export] private bool _looping = false;

	private SoundtrackStartingValues _startingValues;

	private void Reset()
	{
		ActualSubdivisions = _startingValues.Subdivisions;
		BPM = _startingValues.BPM;
		BeatsPerMeasure = _startingValues.BeatsPerMeasure;

		MaxSubdivisions = (int)(NoteFrequency * ActualSubdivisions);
		SubdividedBPM = ActualSubdivisions * BPM;
		Subdivisions = NoteFrequency;
		SubdivisionsPerMeasure = (int)(Subdivisions * BeatsPerMeasure);
		//GD.Print("SubdividedBPM: " + SubdividedBPM);
		//GD.Print("SubdivisionsPerMeasure: " + SubdivisionsPerMeasure);
		ActualBeatDuration = 60f / SubdividedBPM;
		BeatDuration = 60f / (Subdivisions * BPM);
		_barDuration = ActualBeatDuration * ActualSubdivisions * BeatsPerMeasure;
		MaxSubdivisionsPerMeasure = MaxSubdivisions * BeatsPerMeasure;
		
		_curPlaybackPosition = 0;
		_calibratedPlaybackPosition = (_audioCalibrationOffset + _trackLength) % _trackLength;
		MetronomeDelta = 0;
		if(_audioCalibrationOffset < 0)
		{
			_curBeat = (int)(ActualSubdivisions * BeatsPerMeasure) - (int)Math.Floor(Math.Abs(_audioCalibrationOffset)/ActualBeatDuration);
		}
		else if(_audioCalibrationOffset > 0)
		{
			_curBeat = (int)Math.Floor(_audioCalibrationOffset/ActualBeatDuration);
		}
		else
		{
			_curBeat = 1;
		}
		_curBar = 0;
		_lastBarTimeStamp = -_barDuration;
	}

	public override void _Ready()
	{
		_startingValues = new SoundtrackStartingValues(ActualSubdivisions, BPM, BeatsPerMeasure);
		_audioCalibrationOffset = GameManager.Instance.AudioCalibrationOffset;
	}
	
	public void RestartTrack()
	{
		// 1. Convert Godot global paths to standard OS paths so standard C# File systems can read them
		string absoluteSf2Path = ProjectSettings.GlobalizePath(SoundFontPath);
		string absoluteMidiPath = ProjectSettings.GlobalizePath(MidiPath);

		if (!File.Exists(absoluteSf2Path) || !File.Exists(absoluteMidiPath))
		{
			GD.PrintErr("MIDI or SoundFont file not found!");
			return;
		}

		// 2. Initialize MeltySynth
		var soundFont = new SoundFont(absoluteSf2Path);
		_synthesizer = new Synthesizer(soundFont, SampleRate);
		_sequencer = new MidiFileSequencer(_synthesizer);

		// 3. Load and play the MIDI file
		var midiFile = new MidiFile(absoluteMidiPath);
		_trackLength = (float)midiFile.Length.TotalSeconds;
		//_trackLength = _totalBars * _barDuration;
		_sequencer.Play(midiFile, loop: _looping);

		Reset();

		// 4. Get the Godot playback handle and start the audio
		_sequencer.Speed = Speed;
		Play(); // Starts the AudioStreamPlayer execution
		_playback = (AudioStreamGeneratorPlayback)GetStreamPlayback();
	}

	public override void _Process(double delta)
	{
	}

	private float GetOutputLatency()
	{
		int capacityFrames = (int)(((AudioStreamGenerator)Stream).BufferLength * SampleRate);
		int avaiableSpaceFrames = _playback.GetFramesAvailable();
		int bufferedFrames = Math.Max(0, capacityFrames - avaiableSpaceFrames);

		double bufferedSeconds = ((double)bufferedFrames / SampleRate) * _sequencer.Speed;

		double mixAndHardwareOffset = AudioServer.GetOutputLatency() - AudioServer.GetTimeSinceLastMix();

		return (float)(bufferedSeconds + mixAndHardwareOffset);
	}

	public void PlaySoundtrack()
	{
		if (_playback == null || _sequencer == null) return;
		_sequencer.Speed = Speed;
		FillAudioBuffer();
	}

	// MidiPlayer needs BeatKeeper to manually call this update function in order for it to play, to ensure metDelta is always up to date
	public void UpdateSoundtrack()
	{
		//Time tracking
		MetronomeDelta = _calibratedPlaybackPosition;
		_curPlaybackPosition = Math.Max(0.0f, (float)_sequencer.Position.TotalSeconds - GetOutputLatency());
		_calibratedPlaybackPosition = _curPlaybackPosition + _audioCalibrationOffset;
		if(_looping)
		{
			_calibratedPlaybackPosition = (_calibratedPlaybackPosition + _trackLength) % _trackLength; 
		}
		MetronomeDelta = _calibratedPlaybackPosition - MetronomeDelta;

		float timeInThisBar = _calibratedPlaybackPosition - _lastBarTimeStamp;
		//GD.Print("bar time: " + timeInThisBar);
		if(_looping && timeInThisBar < 0)
		{
			_lastBarTimeStamp = 0;
			timeInThisBar = _calibratedPlaybackPosition;
			_curBar = 1;
		}
		int prevBeat = _curBeat;
		_curBeat = ((int)Math.Floor(timeInThisBar / ActualBeatDuration) % MaxSubdivisionsPerMeasure) + 1;
		BeatChanged = _curBeat != prevBeat && (ActualSubdivisions == 1 || _curBeat % ActualSubdivisions == 1);

		//GD.Print("current playback position: " + _calibratedPlaybackPosition);
		//GD.Print("track length: " + _trackLength);
		// if(BeatChanged)
		// 	GD.Print("current beat: " + _curBeat);

		if(timeInThisBar >= _barDuration)
		{
			_lastBarTimeStamp += _barDuration;
			_curBar++;
			// if it's the end of the song, don't trigger event to generate new sequence
			if(_looping || _curBar < _totalBars - 1)
			{
				OnBarStart?.Invoke(timeInThisBar - _barDuration);
			}
		}
	}

	private void FillAudioBuffer()
	{
		// Find out how many blank audio frames Godot wants right now
		int framesRequired = _playback.GetFramesAvailable();
		if (framesRequired <= 0) return;

		// Allocate internal buffers if needed
		if (_leftBuffer == null || _leftBuffer.Length != framesRequired)
		{
			_leftBuffer = new float[framesRequired];
			_rightBuffer = new float[framesRequired];
		}

		// Ask MeltySynth to render the exact amount of stereo samples needed
		_sequencer.Render(_leftBuffer, _rightBuffer);

		// Pack the individual Left/Right samples into Vector2 frames and push to Godot
		for (int i = 0; i < framesRequired; i++)
		{
			var frame = new Godot.Vector2(_leftBuffer[i], _rightBuffer[i]);
			_playback.PushFrame(frame);
		}
	}

	public void ChangePlaybackSpeedFromBPM(int newBPM)
	{
		Speed = ((float)newBPM / (float)BPM);
		GD.Print("new speed" + Speed);
	}

	public void ModifySubdivisions(float multiplier)
	{
		Subdivisions = Math.Clamp(Subdivisions * multiplier, NoteFrequency, MaxSubdivisions);
		//SubdividedBPM = Subdivisions * BPM;
		SubdivisionsPerMeasure = (int)(Subdivisions * BeatsPerMeasure);
		BeatDuration = 60f / (Subdivisions * BPM);
		//BeatDuration = 60f / SubdividedBPM;
	}

	public bool HasSongEnded()
	{
		return _sequencer.EndOfSequence;
	}
}
