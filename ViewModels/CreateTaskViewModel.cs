using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BajraToDo.Models;
using BajraToDo.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajraToDo.ViewModels
{
    public partial class CreateTaskViewModel : ObservableObject
    {
        #region Fields
        private readonly IListRepository _ListRepository;
        private readonly ITaskRepository _TaskRepository;

        [ObservableProperty]
        private ObservableCollection<ListItem> _Lists;

        [ObservableProperty]
        private ObservableCollection<TaskItem> _Tasks;

        [ObservableProperty]
        private string _Name;

        [ObservableProperty]
        private string _Priority;

        [ObservableProperty]
        private DateTime _Date;

        [ObservableProperty]
        private DateTime _Time;

        [ObservableProperty]
        private ListItem _SelectedList;
        #endregion

        #region Constructor
        public CreateTaskViewModel(IListRepository listRepository, ITaskRepository taskRepository)
        {
            _ListRepository = listRepository;
            _TaskRepository = taskRepository;
            Tasks = new ObservableCollection<TaskItem>();
            LoadLists();

            MessagingCenter.Subscribe<CreateListViewModel, ListItem>(this, "ListAdded", (sender, newList) =>
            {
                Lists.Add(newList);
            });
        }
        #endregion

        #region Methods
        private async void LoadLists()
        {
            var lists = await _ListRepository.GetListsAsync();
            Lists = new ObservableCollection<ListItem>(lists);
        }

        [RelayCommand]
        public async Task SaveTaskItem()
        {
            if (string.IsNullOrWhiteSpace(Name) || (string.IsNullOrWhiteSpace(Priority) || SelectedList == null))
            {
                await Shell.Current.DisplayAlert("Error", "Please Enter All Fields", "OK");
                return;
            }

            if (Date == default)
            {
                Date = DateTime.Today;
            }

            if (Time == default)
            {
                Time = DateTime.Now;
            }

            if (Tasks.Any(task => task.ListItemId == SelectedList.Id && task.TaskName.ToLower() == Name.ToLower()))
            {
                await Shell.Current.DisplayAlert("Error", "Task with the same name already exists in the selected list.", "OK");
                return;
            }

            var taskItem = new TaskItem
            {
                TaskName = Name,
                Priority = Priority,
                TaskDate = new DateTime(Date.Year, Date.Month, Date.Day,
                                      Time.Hour, Time.Minute, Time.Second),
                ListItemId = SelectedList.Id,
                IsCompleted = false
            };

            Tasks.Add(taskItem);

            await _TaskRepository.SaveTaskItemAsync(taskItem);

            Name = string.Empty;
            Priority = string.Empty;
            SelectedList = null;

            LoadLists();            

            await Shell.Current.DisplayAlert("Success", "List added successfully!", "OK");
        }
        #endregion
    }
}
