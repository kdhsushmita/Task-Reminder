using BajraToDo.ViewModels;
namespace BajraToDo.Views;

public partial class CreateTaskPage : ContentPage
{
	public CreateTaskPage(CreateTaskViewModel createTaskViewModel)
	{
		InitializeComponent();
		BindingContext = createTaskViewModel;


        datepicker.MinimumDate = DateTime.Today;
	}
}