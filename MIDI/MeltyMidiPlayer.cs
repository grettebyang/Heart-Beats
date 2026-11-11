using Godot;
using System;
using System.IO;
using MeltySynth;
using System.Numerics;
using System.Drawing;
using Godot.Collections;
using System.Collections.Generic;

public delegate void Notify();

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
    public event Notify OnBarStart;

    //Metronome
    [Export]
    public int Subdivisions;
    [Export]
    public int BPM;
    [Export]
    public int BeatsPerMeasure;
    public int SubdividedBPM;
    public int SubdivisionsPerMeasure;
    public float MetronomeDelta = 0;
    public float BeatDuration;
    private float _audioCalibrationOffset = 0;
    private float _curPlaybackPosition = 0;
    private float _calibratedPlaybackPosition = 0;
    private float _trackLength;
    private float _lastBarTimeStamp = 0;
    private int _curBar = 0;
    private int _curBeat = 1;
    [Export] private int _totalBars;
    private float _barDuration;

    public void Reset()
    {
        _curPlaybackPosition = 0;
        _calibratedPlaybackPosition = (_audioCalibrationOffset + _trackLength) % _trackLength;
        MetronomeDelta = 0;
        if(_audioCalibrationOffset < 0)
        {
            _curBeat = SubdivisionsPerMeasure - (int)Math.Floor(Math.Abs(_audioCalibrationOffset)/BeatDuration);
        }
        else if(_audioCalibrationOffset > 0)
        {
            _curBeat = (int)Math.Floor(_audioCalibrationOffset/BeatDuration);
        }
        else
        {
            _curBeat = 1;
        }
        _curBar = 0;
        _lastBarTimeStamp = _trackLength - SubdivisionsPerMeasure * BeatDuration;
    }

    public override void _Ready()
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
        _sequencer.Play(midiFile, loop: false);

        // 4. Get the Godot playback handle and start the audio
        _sequencer.Speed = Speed;
        Play(); // Starts the AudioStreamPlayer execution
        _playback = (AudioStreamGeneratorPlayback)GetStreamPlayback();

        SubdividedBPM = Subdivisions * BPM;
        SubdivisionsPerMeasure = Subdivisions * BeatsPerMeasure;
		BeatDuration = 60f / SubdividedBPM;
        _barDuration = BeatDuration * SubdivisionsPerMeasure;
    }

    public override void _Process(double delta)
    {
    }

    // MidiPlayer needs BeatKeeper to manually call this update function in order for it to play, to ensure metDelta is always up to date
    public void UpdateSoundtrack()
    {
        if (_playback == null || _sequencer == null) return;
        _sequencer.Speed = Speed;
        FillAudioBuffer();

        //Time tracking
        MetronomeDelta = _calibratedPlaybackPosition;
        _curPlaybackPosition = (float)_sequencer.Position.TotalSeconds;
        _calibratedPlaybackPosition = ((_curPlaybackPosition + _audioCalibrationOffset) + _trackLength) % _trackLength;
        MetronomeDelta = _calibratedPlaybackPosition - MetronomeDelta;

        float timeInThisBar = _calibratedPlaybackPosition - _lastBarTimeStamp;
        _curBeat = ((int)Math.Floor(timeInThisBar / BeatDuration) % SubdivisionsPerMeasure) + 1;

        //GD.Print("current playback position: " + _curPlaybackPosition);
        //GD.Print("track length: " + _trackLength);
        //GD.Print("current bar: " + _curBar);

        if(timeInThisBar >= _barDuration)
        {
            _lastBarTimeStamp += _barDuration;
            _curBar++;
            // if it's the end of the song, don't trigger event to generate new sequence
            if(_curBar < _totalBars - 1)
            {
                OnBarStart.Invoke();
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
        Speed = newBPM / BPM;
    }
}
