    using Tasker.MVVM.MODEL;
    using Tasker.MVVM.VIEWMODEL;


    namespace Tasker
    {
        public partial class MainPage : ContentPage
        {
            int count = 0;
            public MainViewModel VM => BindingContext as MainViewModel;
            public MainPage()
            {
                InitializeComponent();
            }

            // ✅ Tap category card to select
            void Category_Tapped(object sender, TappedEventArgs e)
            {
                if (e.Parameter is Category cat)
                    VM.SelectedCategory = cat;
            }

            // Filter buttons
            void FilterAll_Clicked(object sender, EventArgs e) => VM.Filter = "All";
            void FilterPending_Clicked(object sender, EventArgs e) => VM.Filter = "Pending";
            void FilterDone_Clicked(object sender, EventArgs e) => VM.Filter = "Done";

            // Floating + button
            async void Fab_Clicked(object sender, EventArgs e)
            {
                var choice = await DisplayActionSheet("Create", "Cancel", null, "Add Task", "Add Category");
                if (choice == "Add Task") await AddTaskFlow();
                if (choice == "Add Category") await AddCategoryFlow();
            }

            async Task AddCategoryFlow()
            {
                string name = await DisplayPromptAsync("New Category", "Enter category name:");
                if (string.IsNullOrWhiteSpace(name)) return;

                VM.AddCategory(name);
            }

            async Task AddTaskFlow()
            {
                if (VM.SelectedCategory == null)
                {
                    await DisplayAlert("No category", "Please create/select a category first.", "OK");
                    return;
                }

                string title = await DisplayPromptAsync("New Task", "Enter task name:");
                if (string.IsNullOrWhiteSpace(title)) return;

                VM.AddTask(VM.SelectedCategory, title);
            }

            // CATEGORY BUTTONS
            async void DeleteCategoryBtn_Clicked(object sender, EventArgs e)
            {
                if (sender is Button btn && btn.CommandParameter is Category cat)
                {
                    bool ok = await DisplayAlert("Delete Category",
                        $"Delete \"{cat.Name}\" and its tasks?", "Delete", "Cancel");

                    if (ok) VM.DeleteCategory(cat);
                }
            }

            async void EditCategoryBtn_Clicked(object sender, EventArgs e)
            {
                if (sender is Button btn && btn.CommandParameter is Category cat)
                {
                    string newName = await DisplayPromptAsync("Edit Category", "Update name:", initialValue: cat.Name);
                    if (string.IsNullOrWhiteSpace(newName)) return;

                    VM.RenameCategory(cat, newName);
                }
            }

            // TASK BUTTONS
            async void DeleteTaskBtn_Clicked(object sender, EventArgs e)
            {
                if (VM.SelectedCategory == null) return;

                if (sender is Button btn && btn.CommandParameter is TaskItem task)
                {
                    bool ok = await DisplayAlert("Delete Task",
                        $"Delete \"{task.Title}\"?", "Delete", "Cancel");

                    if (ok) VM.DeleteTask(VM.SelectedCategory, task);
                }
            }

            async void EditTaskBtn_Clicked(object sender, EventArgs e)
            {
                if (sender is Button btn && btn.CommandParameter is TaskItem task)
                {
                    string newTitle = await DisplayPromptAsync("Edit Task", "Update task:", initialValue: task.Title);
                    if (string.IsNullOrWhiteSpace(newTitle)) return;

                    VM.RenameTask(task, newTitle);
                }
            }
        }
    }
