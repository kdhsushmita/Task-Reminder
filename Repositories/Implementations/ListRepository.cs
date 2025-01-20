using BajraToDo.Models;
using BajraToDo.Repositories.Interfaces;
using SQLite;

namespace BajraToDo.Data
{
    public class ListRepository : IListRepository
    {
        private readonly SQLiteAsyncConnection _Connection;

        public ListRepository(DbConfig dbConfig)
        {
            _Connection = dbConfig.GetConnection();
        }

        public async Task<ListItem[]> GetListsAsync()
        {
            return await _Connection.Table<ListItem>().ToArrayAsync();
        }

        public async Task<int> SaveListItemAsync(ListItem listItem)
        {
            if (listItem.Id != 0)
            {
                return await _Connection.UpdateAsync(listItem);
            }
            else
            {
                return await _Connection.InsertAsync(listItem);
            }
        }

        public async Task<int> DeleteListItemAsync(ListItem listItem)
        {
            return await _Connection.DeleteAsync(listItem);
        }

        public async Task<int> GetTaskCountByListIdAsync(int listItemId)
        {
            var query = @"
                SELECT COUNT(*) 
                FROM TaskItem 
                WHERE ListItemId = ?";

            var taskCount = await _Connection.ExecuteScalarAsync<int>(query, listItemId);
            return taskCount;
        }
    }
}
