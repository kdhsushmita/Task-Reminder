using BajraToDo.Repositories.Interfaces;
using BajraToDo.ViewModels;

namespace BajraToDo.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage(ITaskRepository taskRepository, IListRepository listRepository)
        {
            InitializeComponent();
            BindingContext = new HomePageViewModel(taskRepository, listRepository);
        }
    }
}
