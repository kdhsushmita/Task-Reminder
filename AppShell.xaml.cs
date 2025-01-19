using BajraToDo.Views;

namespace BajraToDo
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ListPage), typeof(ListPage));
        }
    }
}
