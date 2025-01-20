using System.Collections.ObjectModel;
using BajraToDo.Models;
using BajraToDo.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajraToDo.ViewModels
{
    public partial class ListPageViewModel : ObservableObject
    {
        #region Fields
        private readonly IListRepository _ListRepository;

        [ObservableProperty]
        private ObservableCollection<ListItem> _Lists;

        [ObservableProperty]
        private string _Name;
        #endregion

        #region Constructor
        public ListPageViewModel(IListRepository listRepository)
        {
            _ListRepository = listRepository;
            Lists = new ObservableCollection<ListItem>();
        }
        #endregion

        #region Methods
        [RelayCommand]
        public async Task SaveListItemAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
               await Shell.Current.DisplayAlert("Error", "Please enter List Name", "OK");
                return;
            }
            else
            {
                var listItem = new ListItem
                {
                    ListName = Name
                };
                await _ListRepository.SaveListItemAsync(listItem);

                Lists.Add(listItem);

                Name = string.Empty;

                await Shell.Current.DisplayAlert("Success", "List added successfully!", "OK");
            }
        }
        #endregion
    }
}
