using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MemoMVVMWPF.Models;

public class Player : INotifyPropertyChanged
{
    public string Name
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Name));
        }
    }

    public int Score
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Score));
        }
    } = 0;

    public override string ToString() => Name;

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name = null) =>
       PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
