using BajraToDo.Models;

namespace BajraToDo.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem[]> GetTasksByListAsync();
        Task<int> SaveTaskItemAsync(TaskItem taskItem);
        Task<int> DeleteTaskItemAsync(TaskItem taskItem);
        Task<TaskItem[]> GetTasksByPriorityAsync(string priority);
        Task<TaskItem[]> GetPendingTasksAsync();
        Task<TaskItem[]> GetTasksByDateAsync(DateTime targetDate);
        Task<TaskItem[]> GetTasksDueTodayAsync();
        Task<int> MarkTaskAsCompletedAsync(int taskId);
    }
}
