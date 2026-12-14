using Godot;
using System;
using System.Collections.Generic;

public partial class DifficultySelect : Control
{
    private List<SelectButtonTemplate> _buttons = new List<SelectButtonTemplate>();
    private int _selectedIndex;

    public SelectedButton OnSelectedDifficulty;
    public override void _Ready()
    {
        Godot.Collections.Array<Node> children = GetChildren();
        foreach(Node btn in children)
        {
            SelectButtonTemplate button = btn as SelectButtonTemplate;
            if(button == null)
            {
                continue;
            }
            _buttons.Add(button);
            button.OnSelectedButton += DifficultySelected;
        }
    }

    public void SetSelectedDifficultyButton(int index)
    {
        _buttons[index].ButtonPressed = true;
        _buttons[index].ButtonSelected();
    }

    public void DifficultySelected(int selection)
    {
        _selectedIndex = selection;
        for(int i = 0; i < _buttons.Count; i++)
        {
            if(i != _selectedIndex)
            {
                _buttons[i].ButtonDeselected();
            }
        }
        OnSelectedDifficulty?.Invoke(_selectedIndex);
    }

}
