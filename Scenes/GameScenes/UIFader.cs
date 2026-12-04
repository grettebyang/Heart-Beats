using Godot;
using System;
using System.Drawing;

public partial class UIFader : Control
{
    private Godot.Color _clearModulate;
    private float _timer = 3;
    public override void _Ready()
    {
        _clearModulate = Modulate;
        _clearModulate.A = 0;
    }
    public override void _Process(double delta)
    {
        _timer = Math.Max(_timer - (float)delta, 0);
        if(_timer <= 0)
        {
            Modulate = Modulate.Lerp(_clearModulate, 3 * (float)delta);
        }
    }
}
