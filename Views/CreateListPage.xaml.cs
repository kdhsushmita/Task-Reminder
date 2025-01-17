using BajraToDo.ViewModels;

namespace BajraToDo.Views;

public partial class CreateListPage : ContentPage
{
	public CreateListPage(ListPageViewModel listPageViewModel)
	{
		InitializeComponent();

		BindingContext = listPageViewModel; 
	}
}