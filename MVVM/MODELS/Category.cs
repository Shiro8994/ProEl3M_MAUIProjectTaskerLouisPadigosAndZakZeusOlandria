using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Tasker.MVVM.MODEL
{
    public class Category : INotifyPropertyChanged
    {
        string name = "";
        bool isSelected;

        public string Name
        {
            get => name;
            set { if (name == value) return; name = value; OnPropertyChanged(); }
        }

        public bool IsSelected
        {
            get => isSelected;
            set { if (isSelected == value) return; isSelected = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public int TaskCount => Tasks.Count;
        public int DoneCount => Tasks.Count(t => t.IsDone);

        public double Progress => TaskCount == 0 ? 0 : (double)DoneCount / TaskCount;

        public string ProgressPercentText
        {
            get
            {
                if (TaskCount == 0) return "0% (0/0 done)";
                int pct = (int)Math.Round(Progress * 100);
                return $"{pct}% ({DoneCount}/{TaskCount} done)";
            }
        }

        public Category()
        {
            Tasks.CollectionChanged += Tasks_CollectionChanged;
        }

        void Tasks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
                foreach (TaskItem t in e.OldItems)
                    t.PropertyChanged -= Task_PropertyChanged;

            if (e.NewItems != null)
                foreach (TaskItem t in e.NewItems)
                    t.PropertyChanged += Task_PropertyChanged;

            NotifyProgressChanged();
        }

        void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsDone))
                NotifyProgressChanged();
        }

        void NotifyProgressChanged()
        {
            OnPropertyChanged(nameof(TaskCount));
            OnPropertyChanged(nameof(DoneCount));
            OnPropertyChanged(nameof(Progress));
            OnPropertyChanged(nameof(ProgressPercentText));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
