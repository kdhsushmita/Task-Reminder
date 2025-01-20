using BajraToDo.Data;
using BajraToDo.Repositories.Interfaces;
using BajraToDo.ViewModels;
using BajraToDo.Views;
using Microsoft.Extensions.Logging;

namespace BajraToDo
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Roboto-Regular.ttf", "RobotoRegular");
                    fonts.AddFont("Roboto-Semibold.ttf", "RobotoSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DbConfig>();
            builder.Services.AddSingleton<IListRepository, ListRepository>();
            builder.Services.AddSingleton<ITaskRepository, TaskRepository>();
            builder.Services.AddSingleton<CreateListViewModel>();
            builder.Services.AddSingleton<CreateTaskViewModel>();
            builder.Services.AddSingleton<CreateListPage>();
            builder.Services.AddSingleton<CreateTaskPage>();

            builder.Services.AddTransient<HomePageViewModel>();

            builder.Services.AddTransient<HomePage>();
            return builder.Build();
        }
    }
}
