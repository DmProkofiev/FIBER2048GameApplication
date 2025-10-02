using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIBER2048GameApplication.Model
{
    public class Tile : INotifyPropertyChanged
    {
        private int _value;

        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Color));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public int Row { get; set; }
        public int Column { get; set; }

        public bool IsEmpty => Value == 0;

        public string Color => Value switch
        {
            0 => "#ccc0b3",      // Пустая ячейка
            2 => "#eee4da",      // 2
            4 => "#ede0c8",      // 4
            8 => "#f2b179",      // 8
            16 => "#f59563",     // 16
            32 => "#f67c5f",     // 32
            64 => "#f65e3b",     // 64
            128 => "#edcf72",    // 128
            256 => "#edcc61",    // 256
            512 => "#edc850",    // 512
            1024 => "#edc53f",   // 1024
            2048 => "#edc22e",   // 2048
            _ => "#3c3a32"       // Больше 2048
        };

        public string TextColor => Value < 8 ? "#776e65" : "#f9f6f2";

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
