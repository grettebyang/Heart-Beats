using Godot;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

public partial class SaveManager : Node
{
	// Singleton
	private static readonly SaveManager instance = new SaveManager();
	private SaveManager(){}
	public static SaveManager Instance { get; private set; }

	string _saveDataPath = "/save_file.save";
	JSONSaveData _saveData;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		SetupSaveFile();
	}

	void SetupSaveFile()
	{
        GD.Print("User data: " + OS.GetUserDataDir());
		_saveDataPath = OS.GetUserDataDir() + _saveDataPath;
		if(Godot.FileAccess.FileExists(_saveDataPath))
		{
			// load
			string gpStr = FileHandler.ReadJsonFile(_saveDataPath);
			try
			{
				_saveData = JsonSerializer.Deserialize<JSONSaveData>(gpStr);
			}
			catch(JsonException e)
			{
				File.Delete(_saveDataPath);
				CreateNewSaveFile();
			}

			return;
		}

		CreateNewSaveFile();
	}

	void CreateNewSaveFile()
	{
		_saveData = new JSONSaveData();

		Godot.FileAccess file = Godot.FileAccess.Open(_saveDataPath, Godot.FileAccess.ModeFlags.Write);
		string jStr = JsonSerializer.Serialize<JSONSaveData>(_saveData);
		file.StoreString(jStr);
		file.Close();
	}

	public void OverwriteSaveFile()
	{
		Godot.FileAccess file = Godot.FileAccess.Open(_saveDataPath, Godot.FileAccess.ModeFlags.Write);
		string jStr = JsonSerializer.Serialize<JSONSaveData>(_saveData);
		file.StoreString(jStr);
		file.Close();
	}

	public void SaveHighScore(int highScore)
	{
		_saveData.HighScore = highScore;
	}

	public void SaveAudioCalibration(float calibration)
	{
		_saveData.AudioCalibrationOffset = calibration;
	}

	public void SaveOptions(OptionsSettings options)
	{
		_saveData.OptionsData.SetOptionsSave(options);
	}

	public JSONSaveData GetSaveData()
	{
		return _saveData;
	}
}
