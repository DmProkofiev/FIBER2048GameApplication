using FIBER2048GameApplication.Model;
using FIBER2048GameApplication.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FIBER2048GameApplication.ViewModel
{
    public class GameViewModel : INotifyPropertyChanged
    {
        public GameBoard Board { get; }

        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }
        public ICommand MoveUpCommand { get; }
        public ICommand MoveDownCommand { get; }
        public ICommand NewGameCommand { get; }

        public GameViewModel()
        {
            Board = new GameBoard();

            MoveLeftCommand = new RelayCommand(_ => Board.Move(Direction.Left));
            MoveRightCommand = new RelayCommand(_ => Board.Move(Direction.Right));
            MoveUpCommand = new RelayCommand(_ => Board.Move(Direction.Up));
            MoveDownCommand = new RelayCommand(_ => Board.Move(Direction.Down));
            NewGameCommand = new RelayCommand(_ => Board.NewGame());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
