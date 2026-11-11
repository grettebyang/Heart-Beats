using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;
using System.ComponentModel;

public delegate void UpdateUICounter(int value);
public delegate void UpdateUIProgressBar(float value);

public partial class BeatKeeper : Node
{
	// Singleton
	private static readonly BeatKeeper _instance = new BeatKeeper();
	private BeatKeeper(){}
	public static BeatKeeper Instance { get; private set; }


    // Rhythm sequence generation
	[Export] private MeltyMidiPlayer _soundtrack;
    private Array<int> _nextSequence = new Array<int>();
    private RandomNumberGenerator RandomGenerator = new RandomNumberGenerator();
	private int _sequenceNoteCount = 2; // this is the number of arrows that will spawn per sequence/bar
	private int _totalNotes = 0;
	private int _totalCombo = 0;
	private int _streakCombo = 0;
	private int _bpm; // this is the heart rate bpm that determines soundtrack playback speed, not the defined track bpm


	// Signals
	public event UpdateUICounter OnTotalNotesUpdated;
	public event UpdateUICounter OnTotalComboUpdated;
	public event UpdateUICounter OnStreakComboUpdated;
	public event UpdateUICounter OnBPMUpdated;
	public event UpdateUIProgressBar OnSequenceNoteCountUpdated;


	// Arrow manager
	private ArrowManager _arrowManager;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;

		//Soundtrack setup
		_soundtrack.OnBarStart += GenerateNextSequence;
		_bpm = _soundtrack.BPM;

        //Sequence setup
        _nextSequence.Resize(_soundtrack.SubdivisionsPerMeasure);
        for (int i = 0; i < _nextSequence.Count; i++)
        {
            _nextSequence[i] = -1;
        }

        //Setup singletons
        _arrowManager = ArrowManager.Instance;

		//Hook up signals
		_arrowManager.OnArrowHit += ArrowHit;
		_arrowManager.OnArrowMiss += ArrowMiss;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_soundtrack.UpdateSoundtrack();
		_arrowManager.UpdateActiveArrows(_soundtrack.MetronomeDelta);
	}

    private void GenerateNextSequence()
    {
        // Called at the start of bar to generate upcoming bar
        List<int> sequenceIndexes = new List<int>();
        for(int i = 0; i < _nextSequence.Count; i++)
        {
            sequenceIndexes.Add(i);
            _nextSequence[i] = -1;
        }

        // Randomizes positions of beats in sequence
        for(int i = 0; i < _sequenceNoteCount; i++)
        {
            int beatIndex = RandomGenerator.RandiRange(0, sequenceIndexes.Count - 1);
            int randomBeatIndex = sequenceIndexes[beatIndex];
            sequenceIndexes.Remove(beatIndex);

            _nextSequence[randomBeatIndex] = RandomGenerator.RandiRange(0, 3);
        }

		//Spawn the arrows
		SpawnArrows();
    }

	// TODO: Add doubles
	// Maybe make probability of on beats depending on difficulty

    private void SpawnArrows()
    {
		float[] colorWeights = { .5f, _sequenceNoteCount - 1, .5f };
        for(int i = 0; i < _soundtrack.SubdivisionsPerMeasure; i++)
        {
			int direction = _nextSequence[i];
            if(direction >= 0)
            {
				_totalNotes++;

				// Randomize color
				EArrowColor color = (EArrowColor)RandomGenerator.RandWeighted(colorWeights) - 1;
				
                // Spawn the arrow
				_arrowManager.SpawnArrow((i + _soundtrack.SubdivisionsPerMeasure) * _soundtrack.BeatDuration, direction, color);
            }
        }
		OnTotalNotesUpdated.Invoke(_totalNotes);
    }

	private void ArrowHit(int noteCountIncrement)
	{
		_sequenceNoteCount = Math.Clamp(_sequenceNoteCount + noteCountIncrement, 1, _soundtrack.MaxSubdivisionsPerMeasure);
		if (_sequenceNoteCount >= _soundtrack.SubdivisionsPerMeasure)
		{
			_soundtrack.ModifySubdivisions(2f);
		}
		else
		{
            _soundtrack.ModifySubdivisions(.5f);
        }
        _nextSequence.Resize(_soundtrack.SubdivisionsPerMeasure);
        _totalCombo++;
		_streakCombo++;
		OnTotalComboUpdated.Invoke(_totalCombo);
		OnStreakComboUpdated.Invoke(_streakCombo);
		OnSequenceNoteCountUpdated.Invoke((float)_sequenceNoteCount/(float)_soundtrack.MaxSubdivisionsPerMeasure);
		GD.Print("difficulty: " + (float)_sequenceNoteCount/(float)_soundtrack.MaxSubdivisionsPerMeasure);
		GD.Print("arrow hit");
	}

	private void ArrowMiss()
	{
		_streakCombo = 0;
		OnStreakComboUpdated.Invoke(_streakCombo);
		GD.Print("arrow miss");
	}

	private void OnNewBPMReceived(int newBPM)
	{
		_bpm = newBPM;
		_soundtrack.ChangePlaybackSpeedFromBPM(_bpm);
		OnBPMUpdated.Invoke(_bpm);
	}
}
