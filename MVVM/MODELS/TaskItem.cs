using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Tasker.MVVM.MODEL
{
    public class TaskItem : INotifyPropertyChanged
    {
        string title = "";
        bool isDone;
        bool isSelected;

        public string Title
        {
            get => title;
            set { if (title == value) return; title = value; OnPropertyChanged(); }
        }

        public bool IsDone
        {
            get => isDone;
            set { if (isDone == value) return; isDone = value; OnPropertyChanged(); }
        }

        public bool IsSelected
        {
            get => isSelected;
            set { if (isSelected == value) return; isSelected = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
