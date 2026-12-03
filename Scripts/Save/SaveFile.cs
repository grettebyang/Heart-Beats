using Godot;
using System;
using System.Text.Json.Serialization;

public class JSONSaveData
{
    public float AudioCalibrationOffset { get; set; }
    public int HighScore { get; set; }
    public JSONOptionsData OptionsData { get; set; }

    public JSONSaveData()
    {
        OptionsData = new JSONOptionsData();
    }
}

public class JSONOptionsData
{
    public bool Doubles { get; set; }
    public bool RestrictedDirections { get; set; }
    public bool StaticDifficulty { get; set; }
    public int Difficulty { get; set; }

    public void SetOptionsSave(OptionsSettings options)
    {
        Doubles = options.Doubles;
        RestrictedDirections = options.RestrictedDirections;
        StaticDifficulty = options.StaticDifficulty;
        Difficulty = options.Difficulty;
    }

    public void GetOptionsSave(ref OptionsSettings options)
    {
        options.Doubles = Doubles;
        options.RestrictedDirections = RestrictedDirections;
        options.StaticDifficulty = StaticDifficulty;
        options.Difficulty = Difficulty;
    }
}
