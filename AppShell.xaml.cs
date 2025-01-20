using BajraToDo.Views;

namespace BajraToDo
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CreateTaskPage), typeof(CreateTaskPage));
            Routing.RegisterRoute(nameof(CreateListPage), typeof(CreateListPage));
        }
    }
}
