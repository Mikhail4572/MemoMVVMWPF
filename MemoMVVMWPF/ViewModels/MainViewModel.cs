using MemoMVVMWPF.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace MemoMVVMWPF.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private IList<Player> _players =
    [
       new()
       { 
           Name = "x"
       },
       new()
       {
           Name = "y"
       }
    ];
    
    public Player CurrentPlayer
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(CurrentPlayer));
        }
    }

    private int _countSelect = 0;

    public ObservableCollection<CardMemo> CardMemos { get; set; }

    public CardMemo SelectedCard
    {
        get => field;
        set
        {
            bool guessed = false;
            if (value is not null)
            {
                _countSelect++;
                if (field is not null && field.Path == value.Path && _countSelect == 2)
                {
                    CurrentPlayer.Score++;
                    guessed = true;
                    _countSelect = 0;
                    field.ImageVisibility = true;
                    value.ImageVisibility = true;

                    //Thread.Sleep(10000);

                    MessageBox.Show($"игрок {CurrentPlayer} угадал");

                    //CurrentPlayer = CurrentPlayer.Name == _players[0].Name ? _players[1] : _players[0];

                    CardMemos.Remove(CardMemos.First(x => x.Path == field.Path));
                    CardMemos.Remove(CardMemos.First(x => x.Path == value.Path));
                    value = null;

                    if (IsEndGame())
                    {
                        if (_players[0].Score != _players[1].Score)
                        {
                            var winner = _players.MaxBy(x => x.Score);

                            MessageBox.Show($"{winner} выиграл");
                        }
                        else
                        {
                            MessageBox.Show("Ничья");
                        }

                        var newWindow = new MainWindow();
                        var oldWindow = App.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                        newWindow.Show();
                        oldWindow?.Close();
                    }
                }
                else if (field is not null && field.Path != value.Path && _countSelect == 2)
                {
                    CurrentPlayer = CurrentPlayer == _players[0] ? _players[1] : _players[0];
                    field.ImageVisibility = false;
                    value.ImageVisibility = false;
                    _countSelect = 0;
                }
                else
                    value.ImageVisibility = true;

            }
            else
            {
                _countSelect = 0;
                // CurrentPlayer = CurrentPlayer == _players[0] ? _players[1] : _players[0];
            }
            

            field = value;
            OnPropertyChanged(nameof(SelectedCard));
        }
    }

    private bool IsEndGame() =>
       CardMemos.Count == 0;

    public MainViewModel() 
    {
        CurrentPlayer = _players[0];

        var path = Path.Combine(AppContext.BaseDirectory, "Images");

        var imagesPath = Directory.GetFiles(path).AsEnumerable();

        imagesPath = imagesPath.Concat(imagesPath);

        CardMemos = [.. imagesPath.Select(x => new CardMemo
        {
            Path = x,
            ImageVisibility = false
        })];

        _ = FisherYates();
    }

    // алгоритм Фишера–Йетса
    public async Task FisherYates()
    {
        for (int i = CardMemos.Count - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);

            (CardMemos[i], CardMemos[j]) = (CardMemos[j], CardMemos[i]);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name = null) =>
       PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
