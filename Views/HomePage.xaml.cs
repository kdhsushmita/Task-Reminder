using BajraToDo.Repositories.Interfaces;
using BajraToDo.ViewModels;

namespace BajraToDo.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage(HomePageViewModel homePageViewModel)
        {
            InitializeComponent();
            BindingContext = homePageViewModel;
        }
    }
}
