using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MemoMVVMWPF.Models;

public class CardMemo : INotifyPropertyChanged
{
    public bool ImageVisibility
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(ImageVisibility));
        }
    } = true;

    public string Path
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Path));
        }
    } = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name = null) =>
       PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
