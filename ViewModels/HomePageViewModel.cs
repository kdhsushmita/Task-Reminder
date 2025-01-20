using BajraToDo.Models;
using BajraToDo.Repositories.Interfaces;
using BajraToDo.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BajraToDo.ViewModels
{
    public partial class HomePageViewModel : ObservableObject
    {
        private readonly ITaskRepository _TaskRepository;
        private readonly IListRepository _ListRepository;

        [ObservableProperty]
        private ObservableCollection<TaskItem> _TodayTasks;

        [ObservableProperty]
        private int _TasksTodayCount;

        [ObservableProperty]
        private int _TasksUpcomingCount;

        [ObservableProperty]
        private ObservableCollection<TaskItem> _PendingTasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> _AllTasks;

        [ObservableProperty]
        private ObservableCollection<ListItem> _AllLists;

        [ObservableProperty]
        private string _CurrentDate;

        [ObservableProperty]
        private DateTime _SelectedDate;

        [ObservableProperty]
        private int _TasksOverdueCount;

        [ObservableProperty]
        private int _TaskCountForList;
        public ICommand NavigateToCreateTaskPageCommand { get; }
        public ICommand NavigateToCreateListPageCommand { get; }

        public HomePageViewModel(ITaskRepository taskRepository, IListRepository listRepository)
        {
            SelectedDate = DateTime.Now;
            CurrentDate = SelectedDate.ToString("d MMMM yyyy");

            _TaskRepository = taskRepository;
            _ListRepository = listRepository;

            _TodayTasks = new ObservableCollection<TaskItem>();
            _AllTasks = new ObservableCollection<TaskItem>();

            _PendingTasks = new ObservableCollection<TaskItem>();
            _AllLists = new ObservableCollection<ListItem>();

            NavigateToCreateTaskPageCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(CreateTaskPage));
            });

            NavigateToCreateListPageCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(CreateListPage));
            });

            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            await LoadTodayTasksAsync();
            await LoadUpcomingTasksAsync();
            await LoadAllTasksAsync();
            await LoadAllListsAsync();
            await LoadPendingTasksAsync();
        }

        private async Task LoadTodayTasksAsync()
        {
            try
            {
                var tasks = await _TaskRepository.GetTasksDueTodayAsync();
                _TodayTasks.Clear();
                foreach (var task in tasks)
                {
                    _TodayTasks.Add(task);
                }
                TasksTodayCount = tasks.Count();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching tasks: {ex.Message}");
            }
        }

        private async Task LoadUpcomingTasksAsync()
        {
            try
            {
                var startOfTomorrow = DateTime.Today.AddDays(1); 
                var endOfTomorrow = startOfTomorrow.AddDays(1).AddTicks(-1); 

                var tasks = await _TaskRepository.GetTasksByDateAsync(startOfTomorrow, endOfTomorrow);

                TasksUpcomingCount = tasks.Length; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching upcoming tasks: {ex.Message}");
            }
        }

        private async Task LoadPendingTasksAsync()
        {
            try
            {
                var pendingTasks = await _TaskRepository.GetPendingTasksAsync();

                _PendingTasks.Clear();

                var overdueTasks = pendingTasks.Where(t => t.TaskDate < DateTime.Now.Date).ToList();

                foreach (var task in overdueTasks)
                {
                    _PendingTasks.Add(task);
                }

                TasksOverdueCount = _PendingTasks.Count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching pending tasks: {ex.Message}");
            }
        }

        private async Task LoadAllTasksAsync()
        {
            try
            {
                var tasks = await _TaskRepository.GetTasksByListAsync();
                _AllTasks.Clear();
                foreach (var task in tasks)
                {
                    _AllTasks.Add(task);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all tasks: {ex.Message}");
            }
        }

        private async Task LoadAllListsAsync()
        {
            try
            {
                var lists = await _ListRepository.GetListsAsync();
                _AllLists.Clear();
                foreach (var list in lists)
                {
                    list.TaskCountForList = await _ListRepository.GetTaskCountByListIdAsync(list.Id);
                    _AllLists.Add(list);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching lists: {ex.Message}");
            }
        }

    }
}
