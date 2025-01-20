using BajraToDo.Models;
using BajraToDo.Repositories.Interfaces;
using SQLite;

namespace BajraToDo.Data
{
    public class TaskRepository : ITaskRepository
    {
        private readonly SQLiteAsyncConnection _Connection;

        public TaskRepository(DbConfig dbConfig)
        {
            _Connection = dbConfig.GetConnection();
        }

        public async Task<TaskItem[]> GetTasksByListAsync()
        {
            var query = @"
                        SELECT Task.*
                        FROM TaskItem as Task
                        LEFT JOIN ListItem as List
                        ON Task.ListItemId = List.Id
                        ";
            var tasks = await _Connection.QueryAsync<TaskItem>(query);
            return tasks.ToArray();
        }

        public async Task<int> SaveTaskItemAsync(TaskItem taskItem)
        {
            if (taskItem.Id != 0)
            {
                return await _Connection.UpdateAsync(taskItem);
            }
            else
            {
                return await _Connection.InsertAsync(taskItem);
            }
        }

        public async Task<int> DeleteTaskItemAsync(TaskItem taskItem)
        {
            return await _Connection.DeleteAsync(taskItem);
        }

        public async Task<TaskItem[]> GetTasksByPriorityAsync(string priority)
        {
            var query = @"
                        SELECT Task.* 
                        FROM TaskItem as Task
                        WHERE Task.Priority = ?
                        ORDER BY Task.Priority
                        ";
            var tasks = await _Connection.QueryAsync<TaskItem>(query, priority);
            return tasks.ToArray();
        }

        public async Task<TaskItem[]> GetPendingTasksAsync()
        {
            var query = @"
                        SELECT Task.* 
                        FROM TaskItem as Task
                        WHERE Task.IsCompleted = 0
                        ";
            var tasks = await _Connection.QueryAsync<TaskItem>(query);
            return tasks.ToArray();
        }

        public async Task<TaskItem[]> GetTasksByDateAsync(DateTime startDate, DateTime endDate)
        {
            var query = @"
                SELECT Task.* 
                FROM TaskItem as Task
                WHERE Task.TaskDate BETWEEN ? AND ?
                ";
            var tasks = await _Connection.QueryAsync<TaskItem>(query, startDate, endDate);
            return tasks.ToArray();
        }

        public async Task<TaskItem[]> GetTasksDueTodayAsync()
        {
            var today = DateTime.Now.Date;
            var startOfDayTicks = today.Ticks; 
            var endOfDayTicks = today.AddDays(1).Ticks - 1;

            var query = @"
                SELECT Task.* 
                FROM TaskItem as Task
                WHERE Task.TaskDate BETWEEN ? AND ?
            ";
            var tasks = await _Connection.QueryAsync<TaskItem>(query, startOfDayTicks, endOfDayTicks);
            return tasks.ToArray();
        }

        public async Task<int> MarkTaskAsCompletedAsync(int taskId)
        {
            var task = await _Connection.Table<TaskItem>().Where(t => t.Id == taskId).FirstOrDefaultAsync();
            if (task != null)
            {
                task.IsCompleted = true;
                return await _Connection.UpdateAsync(task);
            }
            return 0;
        }

       

    }
}
