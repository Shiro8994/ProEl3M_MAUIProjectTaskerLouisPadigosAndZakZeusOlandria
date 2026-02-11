using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Tasker.MVVM.MODEL;

namespace Tasker.MVVM.VIEWMODEL
{
    public class MainViewModel : INotifyPropertyChanged
    {
       
        public ObservableCollection<Category> Categories { get; } = new();
        public ObservableCollection<TaskItem> VisibleTasks { get; } = new();

        string filter = "All";
        Category? selectedCategory;
        TaskItem? selectedTask;

        public string Filter
        {
            get => filter;
            set
            {
                if (filter == value) return;
                filter = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public Category? SelectedCategory
        {
            get => selectedCategory;
            set
            {
                if (selectedCategory == value) return;
                selectedCategory = value;
                OnPropertyChanged();

                // ✅ update highlight flags
                foreach (var c in Categories)
                    c.IsSelected = (c == selectedCategory);

                SelectedTask = null;
                ApplyFilter();
            }
        }

        public TaskItem? SelectedTask
        {
            get => selectedTask;
            set
            {
                if (selectedTask == value) return;
                selectedTask = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            SeedData();
        }

        void SeedData()
        {
            var maui = new Category { Name = "Capstone Projects" };
            maui.Tasks.Add(new TaskItem { Title = "Chapter 1" });
            maui.Tasks.Add(new TaskItem { Title = "Chapter 2" });

            var tutorials = new Category { Name = ".Net Maui to do" };
            tutorials.Tasks.Add(new TaskItem { Title = "Upload new .Net Maui video on YouTube" });
            tutorials.Tasks.Add(new TaskItem { Title = "Fix Settings.cs class of the project" });

            var shopping = new Category { Name = "Groceries" };
            shopping.Tasks.Add(new TaskItem { Title = "Buy eggs" });
            shopping.Tasks.Add(new TaskItem { Title = "Go for the pepperoni pizza" });

            Categories.Add(maui);
            Categories.Add(tutorials);
            Categories.Add(shopping);

            HookAllTaskEvents();

            SelectedCategory = Categories.FirstOrDefault();
        }

        void HookAllTaskEvents()
        {
            foreach (var cat in Categories)
                HookCategory(cat);
        }

        void HookCategory(Category cat)
        {
            cat.Tasks.CollectionChanged += (_, __) =>
            {
                foreach (var t in cat.Tasks)
                {
                    t.PropertyChanged -= Task_PropertyChanged;
                    t.PropertyChanged += Task_PropertyChanged;
                }
                ApplyFilter();
            };

            foreach (var t in cat.Tasks)
                t.PropertyChanged += Task_PropertyChanged;
        }

        void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Only need to rebuild list when filter depends on IsDone
            if (e.PropertyName == nameof(TaskItem.IsDone) && Filter != "All")
                ApplyFilter();
        }

        public void ApplyFilter()
        {
            VisibleTasks.Clear();
            if (SelectedCategory == null) return;

            foreach (var task in SelectedCategory.Tasks)
            {
                if (Filter == "All" ||
                    (Filter == "Pending" && !task.IsDone) ||
                    (Filter == "Done" && task.IsDone))
                {
                    VisibleTasks.Add(task);
                }
            }

            if (SelectedTask != null && !VisibleTasks.Contains(SelectedTask))
                SelectedTask = null;
        }

        public void AddCategory(string name)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0) return;

            var cat = new Category { Name = name };
            Categories.Add(cat);
            HookCategory(cat);

            SelectedCategory = cat;
        }

        public void DeleteCategory(Category cat)
        {
            if (cat == null) return;

            if (SelectedCategory == cat)
            {
                SelectedCategory = null;
                SelectedTask = null;
            }

            Categories.Remove(cat);

            if (Categories.Count > 0 && SelectedCategory == null)
                SelectedCategory = Categories[0];

            ApplyFilter();
        }

        public void RenameCategory(Category cat, string newName)
        {
            if (cat == null) return;
            newName = (newName ?? "").Trim();
            if (newName.Length == 0) return;

            cat.Name = newName;
        }

        public void AddTask(Category cat, string title)
        {
            if (cat == null) return;
            title = (title ?? "").Trim();
            if (title.Length == 0) return;

            var t = new TaskItem { Title = title };
            t.PropertyChanged += Task_PropertyChanged;
            cat.Tasks.Add(t);

            ApplyFilter();
        }

        public void DeleteTask(Category cat, TaskItem task)
        {
            if (cat == null || task == null) return;

            if (SelectedTask == task)
                SelectedTask = null;

            cat.Tasks.Remove(task);
            ApplyFilter();
        }

        public void RenameTask(TaskItem task, string newTitle)
        {
            if (task == null) return;
            newTitle = (newTitle ?? "").Trim();
            if (newTitle.Length == 0) return;

            task.Title = newTitle;
            ApplyFilter();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
