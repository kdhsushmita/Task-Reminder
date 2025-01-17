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
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DbConfig>();
            builder.Services.AddSingleton<IListRepository, ListRepository>();
            builder.Services.AddSingleton<ITaskRepository, TaskRepository>();
            builder.Services.AddSingleton<ListPageViewModel>();
            builder.Services.AddSingleton<CreateListPage>();

            return builder.Build();
        }
    }
}
