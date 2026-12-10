using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.FileIO;

public delegate void UpdateUICounter(int value);
public delegate void UpdateUIProgressBar(float value);
public delegate void LevelEnd(int avgBPM, int totalCombo, int totalNotes, int highestStreak, int[] colorArrowsHit, int[] accuracyArrowsHit);
public delegate void ShowFeedbackText(int accuracy);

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
	private float[] _baseDirectionWeights = new float[4] { 1, 1, 1, 1 };
    private float[] _colorWeights = new float[3] { 1, 1, 1 };
    private int _sequenceNoteCount = 2; // this is the number of arrows that will spawn per sequence/bar
	private int _totalNotes = 0;
	private int _totalCombo = 0;
	private int _streakCombo = 0;
	private int _hightestStreak = 0;
	private int _arrowsMissed = 0;
	private int[] _colorArrowsHit = new int[3] { 0, 0, 0 };
	private int[] _accuracyCounts = new int[3] { 0, 0, 0 };
	private int _averageBPM;
	public int BPM = 90; // this is the heart rate bpm that determines soundtrack playback speed, not the defined track bpm
	private int _noteIncrementMultiplier = 1;
	public float DifficultyLevel;
	private float _colorBaseWeight = .5f;
	private float _colorWeightMultiplier = 1f;
	private float _doublesWeight = .5f;
	public bool Rolling = false;
	public bool Paused = false;


	// Signals
	public event UpdateUICounter OnTotalNotesUpdated;
	public event UpdateUICounter OnTotalComboUpdated;
	public event UpdateUICounter OnStreakComboUpdated;
	public event UpdateUICounter OnBPMUpdated;
	public event UpdateUIProgressBar OnSequenceNoteCountUpdated;
	public event ShowFeedbackText OnShowFeedback;
	public event Notify OnBeat;
	public event LevelEnd OnSongEnded;


	// Arrow manager
	[Export] private ArrowManager _arrowManager;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;

        //Setup singletons
        //_arrowManager = ArrowManager.Instance;
		_soundtrack.OnBarStart += GenerateNextSequence;

		//Hook up signals
		_arrowManager.OnArrowHit += ArrowHit;
		_arrowManager.OnArrowMiss += ArrowMiss;

		GameManager gm = GameManager.Instance;
		gm.OnGamePaused += Pause;
		OnSongEnded += gm.SaveHighScore;
		gm.HypeRate.Connect("heartbeat_received", Callable.From<String, int>(OnNewBPMReceived));
		BPM = gm.CurrentBPM;
		_soundtrack.ChangePlaybackSpeedFromBPM(BPM);
        OnBPMUpdated?.Invoke(BPM);

        StartSong();
	}

	private void SetupSettings(OptionsSettings options)
    {
        if (options.Doubles)
		{
			_doublesWeight = .5f;
		}
        else
        {
            _doublesWeight = 0f;
        }

        if (options.RestrictedDirections)
        {
			_baseDirectionWeights[1] = 0;
			_baseDirectionWeights[2] = 0;
        }
		else
        {
            _baseDirectionWeights[1] = 1;
            _baseDirectionWeights[2] = 1;
        }
		foreach (int w in _baseDirectionWeights)
		{
			//GD.Print(w);
		}

		switch(options.Difficulty)
		{
			case 0 : _soundtrack.NoteFrequency = .25f; break;
			case 1 : _soundtrack.NoteFrequency = .5f; break;
			case 2 : _soundtrack.NoteFrequency = 1f; break;
			default : break;
		}
		_soundtrack.MaxSubdivisions = (int)(_soundtrack.NoteFrequency * _soundtrack.ActualSubdivisions);
		_soundtrack.Subdivisions = _soundtrack.NoteFrequency;
		_soundtrack.SubdivisionsPerMeasure = (int)(_soundtrack.Subdivisions * _soundtrack.BeatsPerMeasure);
        _soundtrack.MaxSubdivisionsPerMeasure = _soundtrack.MaxSubdivisions * _soundtrack.BeatsPerMeasure;
        _soundtrack.BeatDuration = 60f / (_soundtrack.Subdivisions * _soundtrack.BPM);
		_sequenceNoteCount = (int)(_soundtrack.SubdivisionsPerMeasure);
		if(options.StaticDifficulty) // no colored arrows will spawn
		{
			_colorBaseWeight = 0;
			_colorWeightMultiplier = 0;

			// switch(options.Difficulty)
			// {
			// 	case 0 : _soundtrack.Subdivisions = 1f; _sequenceNoteCount = (int)(_soundtrack.BeatsPerMeasure * _soundtrack.Subdivisions); break;
			// 	case 1 : _soundtrack.Subdivisions = _soundtrack.MaxSubdivisions/2; _sequenceNoteCount = (int)((_soundtrack.MaxSubdivisionsPerMeasure)/2); break;
			// 	case 2 : _soundtrack.Subdivisions = _soundtrack.MaxSubdivisions; _sequenceNoteCount = (int)((_soundtrack.MaxSubdivisionsPerMeasure)); break;
			// 	default : break;
			// }
			// _soundtrack.SubdividedBPM = (int)(_soundtrack.ActualSubdivisions * _soundtrack.BPM);
			// _soundtrack.SubdivisionsPerMeasure = (int)(_soundtrack.Subdivisions * _soundtrack.BeatsPerMeasure);
			// _soundtrack.BeatDuration = 60f / (_soundtrack.Subdivisions * _soundtrack.BPM);
		}
		else
        {
			// switch(options.Difficulty)
			// {
			// 	case 0 : _soundtrack.NoteFrequency = .25f; break;
			// 	case 1 : _soundtrack.NoteFrequency = .5f; break;
			// 	case 2 : _soundtrack.NoteFrequency = 1f; break;
			// 	default : break;
			// }
            _colorBaseWeight = .5f;
            _colorWeightMultiplier = 1f;
        }
	}

    public override void _ExitTree()
    {
		GameManager gm = GameManager.Instance;
        gm.OnGamePaused -= Pause;
		gm.HypeRate.Disconnect("heartbeat_received", Callable.From<String, int>(OnNewBPMReceived));
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Paused)
		{
			return;
		}
		_soundtrack.PlaySoundtrack();
		if(!Rolling)
		{
			return;
		}
		_soundtrack.UpdateSoundtrack();
		if(_soundtrack.BeatChanged)
		{
			OnBeat?.Invoke();
			
		}
		if(_soundtrack.HasSongEnded())
		{
			OnSongEnded?.Invoke(_averageBPM, _totalCombo, _totalNotes, _hightestStreak, _colorArrowsHit, _accuracyCounts);
			Rolling = false;
		}
		_arrowManager.UpdateActiveArrows(_soundtrack.MetronomeDelta);
	}

	public void ResetValues()
	{
		_totalNotes = 0;
		_totalCombo = 0;
		_streakCombo = 0;
		_hightestStreak = 0;
		_arrowsMissed = 0;
		_noteIncrementMultiplier = 1;

		for(int i = 0; i < 3; i++)
		{
			_colorArrowsHit[i] = 0;
			_accuracyCounts[i] = 0;
		}
	}

	public void RestartSong()
	{
		_arrowManager.ResetAllArrows();
		StartSong();
		OnSequenceNoteCountUpdated?.Invoke(DifficultyLevel);
	}

	public void StartSong()
	{
		_arrowManager.StartLevel();
		ResetValues();

		//Soundtrack setup
		_soundtrack.RestartTrack();
		SetupSettings(GameManager.Instance.Options);
		//BPM = _soundtrack.BPM;
		_averageBPM = BPM;
		DifficultyLevel = (float)_sequenceNoteCount/(float)_soundtrack.MaxSubdivisionsPerMeasure;

        //Sequence setup
        _nextSequence.Resize(_soundtrack.SubdivisionsPerMeasure * 2);
        for (int i = 0; i < _nextSequence.Count; i++)
        {
            _nextSequence[i] = -1;
        }

		Rolling = true;
	}

    private void GenerateNextSequence(float timePassed)
    {
		//GD.Print("generate sequence");
        // Called at the start of bar to generate upcoming bar
		int subdivisionsPerMeasure = (int)(_soundtrack.SubdivisionsPerMeasure);
        float[] sequenceIndexes = new float[_nextSequence.Count];
		float[][] directionWeights = new float[subdivisionsPerMeasure][];
		float maxWeight = 0;
        for(int i = 0; i < _nextSequence.Count; i++)
        {
			float weight = 1.0f;
			int subdivisions = 2;
			while(subdivisions <= _soundtrack.Subdivisions)
			{
				if(i % subdivisions == 0)
				{
					weight *= 2;
					if(weight > maxWeight)
					{
						maxWeight = weight;
					}
					subdivisions *= 2;
				}
				else
				{
					break;
				}
			}
			if(i < subdivisionsPerMeasure)
			{
				directionWeights[i] = new float[4] { 1, 1, 1, 1 };
				for(int j = 0; j < 4; j++)
				{
					directionWeights[i][j] = _baseDirectionWeights[j];
				}
			}
			else // Make doubles only half as common as singles
			{
				weight *= _doublesWeight;
			}
            sequenceIndexes[i] = weight;
            _nextSequence[i] = -1;
        }

        // Randomizes positions of beats in sequence
        for(int i = 0; i < _sequenceNoteCount; i++)
        {
			int randomBeatIndex = (int)RandomGenerator.RandWeighted(sequenceIndexes);
            sequenceIndexes[randomBeatIndex] = 0;

			int randomDirectionIndex = randomBeatIndex % _soundtrack.SubdivisionsPerMeasure;
			int directionIndex = (int)RandomGenerator.RandWeighted(directionWeights[randomDirectionIndex]);
			directionWeights[randomDirectionIndex][directionIndex] = 0;
            _nextSequence[randomBeatIndex] = directionIndex;
        }

		//Spawn the arrows
		SpawnArrows(timePassed);
    }

    private void SpawnArrows(float timePassed)
    {
		//float[] colorWeights = { DifficultyLevel*1f + .5f, _sequenceNoteCount - 1, (1 - DifficultyLevel)*1f + .5f };
		_colorWeights[0] = DifficultyLevel * _colorWeightMultiplier + _colorBaseWeight;
        _colorWeights[2] = (1 - DifficultyLevel) * _colorWeightMultiplier + _colorBaseWeight;

        for (int i = 0; i < _nextSequence.Count; i++)
        {
			int direction = _nextSequence[i];
            if(direction >= 0)
            {
				_totalNotes++;

				// Randomize color
				EArrowColor color = (EArrowColor)RandomGenerator.RandWeighted(_colorWeights) - 1;
				
                // Spawn the arrow
				_arrowManager.SpawnArrow((float)((i % _soundtrack.SubdivisionsPerMeasure) + _soundtrack.SubdivisionsPerMeasure) * _soundtrack.BeatDuration - timePassed, direction, color);
            }
        }
		OnTotalNotesUpdated?.Invoke(_totalNotes);
    }

	private void ArrowHit(int noteCountIncrement, int accuracy)
	{
		if(noteCountIncrement != 0)
		{
			_sequenceNoteCount = Math.Clamp(_sequenceNoteCount + noteCountIncrement * _noteIncrementMultiplier, 1, _soundtrack.MaxSubdivisionsPerMeasure);
			if (_sequenceNoteCount >= _soundtrack.SubdivisionsPerMeasure && _soundtrack.Subdivisions < _soundtrack.MaxSubdivisions)
			{
				//_noteIncrementMultiplier++;
				_soundtrack.ModifySubdivisions(2f);
				_nextSequence.Resize(_soundtrack.SubdivisionsPerMeasure * 2);
			}
			else if(_sequenceNoteCount < _soundtrack.SubdivisionsPerMeasure/2 && _soundtrack.Subdivisions > _soundtrack.NoteFrequency)
			{
				//_noteIncrementMultiplier--;
				_soundtrack.ModifySubdivisions(.5f);
				_nextSequence.Resize(_soundtrack.SubdivisionsPerMeasure * 2);
			}
			GD.Print("sequence note count: " + _sequenceNoteCount + ", next sequence size: " + _nextSequence.Count/2);
		}
        _totalCombo++;
		_streakCombo++;
		if(_streakCombo > _hightestStreak)
		{
			_hightestStreak = _streakCombo;
		}
		OnTotalComboUpdated?.Invoke(_totalCombo);
		OnStreakComboUpdated?.Invoke(_streakCombo);
		DifficultyLevel = (float)_sequenceNoteCount/(float)_soundtrack.MaxSubdivisionsPerMeasure;
		OnSequenceNoteCountUpdated?.Invoke(DifficultyLevel);
		
		_colorArrowsHit[noteCountIncrement + 1]++;
		_accuracyCounts[accuracy]++;
		OnShowFeedback?.Invoke(accuracy);
	}

	private void ArrowMiss()
	{
		_streakCombo = 0;
		_arrowsMissed++;
		OnStreakComboUpdated?.Invoke(_streakCombo);
		//GD.Print("arrow miss");
	}

	private void OnNewBPMReceived(String channel, int newBPM)
	{
		BPM = newBPM;
		_averageBPM = (_averageBPM + BPM) / 2;
		_soundtrack.ChangePlaybackSpeedFromBPM(BPM);
		OnBPMUpdated?.Invoke(BPM);
	}

	public void Pause(bool pause)
	{
		Paused = pause;
		_arrowManager.Pause(pause);
	}
}
