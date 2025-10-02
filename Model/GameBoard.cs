using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIBER2048GameApplication.Model
{
    public class GameBoard : INotifyPropertyChanged
    {
        private const int GridSize = 4;
        private readonly Tile[,] _grid;
        private int _score;
        private int _bestScore;
        private bool _isGameOver;
        private Random _random;

        public ObservableCollection<Tile> Tiles { get; }

        public int Score
        {
            get => _score;
            private set
            {
                _score = value;
                OnPropertyChanged();
                if (_score > BestScore) BestScore = _score;
            }
        }

        public int BestScore
        {
            get => _bestScore;
            private set
            {
                _bestScore = value;
                OnPropertyChanged();
            }
        }

        public bool IsGameOver
        {
            get => _isGameOver;
            private set
            {
                _isGameOver = value;
                OnPropertyChanged();
            }
        }

        public GameBoard()
        {
            _grid = new Tile[GridSize, GridSize];
            Tiles = new ObservableCollection<Tile>();
            _random = new Random();
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            Tiles.Clear();
            for (int row = 0; row < GridSize; row++)
            {
                for (int col = 0; col < GridSize; col++)
                {
                    var tile = new Tile { Value = 0, Row = row, Column = col };
                    _grid[row, col] = tile;
                    Tiles.Add(tile);
                }
            }

            Score = 0;
            IsGameOver = false;
            AddRandomTile();
            AddRandomTile();
        }

        public void NewGame()
        {
            foreach (var tile in Tiles)
            {
                tile.Value = 0;
            }
            Score = 0;
            IsGameOver = false;
            AddRandomTile();
            AddRandomTile();
        }

        public bool Move(Direction direction)
        {
            if (IsGameOver) return false;

            var oldGrid = CopyGrid();
            bool moved = false;

            switch (direction)
            {
                case Direction.Left: moved = MoveLeft(); break;
                case Direction.Right: moved = MoveRight(); break;
                case Direction.Up: moved = MoveUp(); break;
                case Direction.Down: moved = MoveDown(); break;
            }

            if (moved)
            {
                AddRandomTile();
                CheckGameOver();
            }

            return moved;
        }

        private bool MoveLeft()
        {
            bool moved = false;
            for (int row = 0; row < GridSize; row++)
            {
                var line = GetRow(row);
                var newLine = MergeLine(line);
                if (!line.SequenceEqual(newLine.Select(t => t.Value)))
                {
                    moved = true;
                    SetRow(row, newLine);
                }
            }
            return moved;
        }

        private bool MoveRight()
        {
            bool moved = false;
            for (int row = 0; row < GridSize; row++)
            {
                var line = GetRow(row).Reverse().ToArray();
                var newLine = MergeLine(line).Reverse().ToArray();
                if (!line.SequenceEqual(newLine.Select(t => t.Value)))
                {
                    moved = true;
                    SetRow(row, newLine);
                }
            }
            return moved;
        }

        private bool MoveUp()
        {
            bool moved = false;
            for (int col = 0; col < GridSize; col++)
            {
                var line = GetColumn(col);
                var newLine = MergeLine(line);
                if (!line.SequenceEqual(newLine.Select(t => t.Value)))
                {
                    moved = true;
                    SetColumn(col, newLine);
                }
            }
            return moved;
        }

        private bool MoveDown()
        {
            bool moved = false;
            for (int col = 0; col < GridSize; col++)
            {
                var line = GetColumn(col).Reverse().ToArray();
                var newLine = MergeLine(line).Reverse().ToArray();
                if (!line.SequenceEqual(newLine.Select(t => t.Value)))
                {
                    moved = true;
                    SetColumn(col, newLine);
                }
            }
            return moved;
        }

        private Tile[] MergeLine(int[] line)
        {
            var tiles = line.Select(v => new Tile { Value = v }).Where(t => t.Value != 0).ToList();

            for (int i = 0; i < tiles.Count - 1; i++)
            {
                if (tiles[i].Value == tiles[i + 1].Value)
                {
                    tiles[i].Value *= 2;
                    Score += tiles[i].Value;
                    tiles.RemoveAt(i + 1);
                }
            }

            while (tiles.Count < GridSize)
            {
                tiles.Add(new Tile { Value = 0 });
            }

            return tiles.Take(GridSize).ToArray();
        }

        private Tile[] MergeLine(Tile[] line)
        {
            return MergeLine(line.Select(t => t.Value).ToArray());
        }

        private int[] GetRow(int row)
        {
            var result = new int[GridSize];
            for (int col = 0; col < GridSize; col++)
            {
                result[col] = _grid[row, col].Value;
            }
            return result;
        }

        private void SetRow(int row, Tile[] values)
        {
            for (int col = 0; col < GridSize; col++)
            {
                _grid[row, col].Value = values[col].Value;
            }
        }

        private int[] GetColumn(int col)
        {
            var result = new int[GridSize];
            for (int row = 0; row < GridSize; row++)
            {
                result[row] = _grid[row, col].Value;
            }
            return result;
        }

        private void SetColumn(int col, Tile[] values)
        {
            for (int row = 0; row < GridSize; row++)
            {
                _grid[row, col].Value = values[row].Value;
            }
        }

        private void AddRandomTile()
        {
            var emptyTiles = Tiles.Where(t => t.IsEmpty).ToList();
            if (emptyTiles.Count == 0) return;

            var tile = emptyTiles[_random.Next(emptyTiles.Count)];
            tile.Value = _random.Next(10) == 0 ? 4 : 2; // 10% chance for 4
        }

        private void CheckGameOver()
        {
            if (Tiles.Any(t => t.IsEmpty)) return;

            // возможные ходы
            for (int row = 0; row < GridSize; row++)
            {
                for (int col = 0; col < GridSize; col++)
                {
                    var current = _grid[row, col].Value;

                    // Проверка соседей
                    if (col < GridSize - 1 && current == _grid[row, col + 1].Value) return;
                    if (row < GridSize - 1 && current == _grid[row + 1, col].Value) return;
                }
            }

            IsGameOver = true;
        }

        private int[,] CopyGrid()
        {
            var copy = new int[GridSize, GridSize];
            for (int row = 0; row < GridSize; row++)
            {
                for (int col = 0; col < GridSize; col++)
                {
                    copy[row, col] = _grid[row, col].Value;
                }
            }
            return copy;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
