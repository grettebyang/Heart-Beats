using Godot;
using System;

public partial class SwitchButtonTemplate : ButtonTemplate
{
    [Export] TextureRect OnImage;
    [Export] TextureRect OffImage;
    [Export] Label ButtonText;
    [Export] Color HoverTextColor;
    [Export] Color BaseTextColor;
    public bool On;

    public void SetSwitchState(bool toggle)
    {
        ButtonPressed = toggle;
        Toggle(toggle);
    }
    public void Toggle(bool toggle)
    {
        On = toggle;
        OnImage.Visible = On;
        OffImage.Visible = !On;
    }

    public override void Hover()
    {
        base.Hover();
        ButtonText.Modulate = HoverTextColor;
    }

	public override void Unhover()
	{
        base.Unhover();
        ButtonText.Modulate = BaseTextColor;
	}
}
