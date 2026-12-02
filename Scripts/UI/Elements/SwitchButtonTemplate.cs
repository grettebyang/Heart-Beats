using Godot;
using System;

public partial class SwitchButtonTemplate : ButtonTemplate
{
    [Export] TextureRect OnImage;
    [Export] TextureRect OffImage;
    public bool On;
    public void Toggle()
    {
        On = !On;
        OnImage.Visible = On;
        OffImage.Visible = !On;
    }
}
