using Godot;
using System;

public delegate void SelectedButton(int buttonIndex);

public partial class SelectButtonTemplate : ButtonTemplate
{
    [Export] TextureRect SelectImage;
    [Export] int ButtonIndex;

    public SelectedButton OnSelectedButton;

    virtual public void ButtonSelected()
    {
        SelectImage.Visible = true;
        OnSelectedButton?.Invoke(ButtonIndex);
    }
    virtual public void ButtonDeselected()
    {
        SelectImage.Visible = false;
        ButtonPressed = false;
    }
}
