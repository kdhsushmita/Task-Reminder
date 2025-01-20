using BajraToDo.ViewModels;

namespace BajraToDo.Views;

public partial class CreateListPage : ContentPage
{
	public CreateListPage(CreateListViewModel createlistViewModel)
	{
		InitializeComponent();

		BindingContext = createlistViewModel; 
	}
}