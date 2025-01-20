using BajraToDo.Models;

namespace BajraToDo.Repositories.Interfaces
{
    public interface IListRepository
    {
        Task<ListItem[]> GetListsAsync();
        Task<int> SaveListItemAsync(ListItem listItem);
        Task<int> DeleteListItemAsync(ListItem listItem);
        Task<int> GetTaskCountByListIdAsync(int listItemId);
    }
}
