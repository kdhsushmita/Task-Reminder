using BajraToDo.Models;
using SQLite;

namespace BajraToDo.Data
{
    public class DbConfig
    {
        private readonly SQLiteAsyncConnection _Connection;

        public DbConfig()
        {
            var dbPath = GetDatabasePath();
            _Connection = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);
        }

        private string GetDatabasePath()
        {
#if WINDOWS
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "SushmitaTodo.db3");
#elif ANDROID
            var downloadPath = Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads).AbsolutePath, "BajraTodo.db3");
            return downloadPath;
#else
            throw new InvalidOperationException("Unsupported platform");
#endif
        }

        public SQLiteAsyncConnection GetConnection()
        {
            return _Connection;
        }

        public async Task InitializeDatabaseAsync()
        {
            await _Connection.CreateTableAsync<ListItem>();
            await _Connection.CreateTableAsync<TaskItem>();
            await SeedDataAsync();
        }

        public async Task SeedDataAsync()
        {
            var lists = SeedData.GetListItems();
            var tasks = SeedData.GetTaskItems(lists);

            await _Connection.InsertAllAsync(lists);
            await _Connection.InsertAllAsync(tasks);
        }
    }
}
