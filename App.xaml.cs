using BajraToDo.Data;
using BajraToDo.Views;

namespace BajraToDo
{
    public partial class App : Application
    {
        private readonly DbConfig _DbConfig;
        public App(DbConfig dbConfig, HomePage homePage)
        {
            InitializeComponent();

            MainPage = new NavigationPage(homePage);

            _DbConfig = dbConfig;
        }

        protected override async void OnStart()
        {
            base.OnStart();

            await _DbConfig.InitializeDatabaseAsync();
        }
    }
}
