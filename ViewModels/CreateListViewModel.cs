using System.Collections.ObjectModel;
using BajraToDo.Models;
using BajraToDo.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajraToDo.ViewModels
{
    public partial class CreateListViewModel : ObservableObject
    {
        #region Fields
        private readonly IListRepository _ListRepository;

        [ObservableProperty]
        private ObservableCollection<ListItem> _Lists;

        [ObservableProperty]
        private string _Name;
        #endregion

        #region Constructor
        public CreateListViewModel(IListRepository listRepository)
        {
            _ListRepository = listRepository;
            Lists = new ObservableCollection<ListItem>();
        }
        #endregion

        #region Methods
        [RelayCommand]
        public async Task SaveListItem()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter List Name", "OK");
                return;
            }

            if (Lists.Any(list => list.ListName.ToLower() == Name.ToLower()))
            {
                await Shell.Current.DisplayAlert("Error", "List name already exists. Please choose a different name.", "OK");
                return;
            }

            var listItem = new ListItem
            {
                ListName = Name
            };

            await _ListRepository.SaveListItemAsync(listItem);

            Lists.Add(listItem);

            MessagingCenter.Send(this, "ListAdded", listItem);

            Name = string.Empty;

            await Shell.Current.DisplayAlert("Success", "List added successfully!", "OK");
        }
        #endregion
    }
}
