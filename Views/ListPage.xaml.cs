using BajraToDo.ViewModels;

namespace BajraToDo.Views;

public partial class ListPage : ContentPage
{
	public ListPage(ListPageViewModel listPageViewModel)
	{
		InitializeComponent();

		BindingContext = listPageViewModel; 
	}
}