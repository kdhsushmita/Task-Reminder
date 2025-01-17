using BajraToDo.Models;

namespace BajraToDo.Data
{
    public static class SeedData
    {
        public static List<ListItem> GetListItems()
        {
            return new List<ListItem>
            {
                new ListItem { ListName = "Personal Tasks" },
                new ListItem { ListName = "Work Tasks" },
                new ListItem { ListName = "Shopping List" }
            };
        }

        public static List<TaskItem> GetTaskItems(List<ListItem> listItems)
        {
            return new List<TaskItem>
            {
                new TaskItem
                {
                    TaskName = "Buy groceries",
                    IsCompleted = false,
                    Priority = "High",
                    TaskDate = DateTime.Now,
                    ListItemId = 1
                },
                new TaskItem
                {
                    TaskName = "Finish work report",
                    IsCompleted = false,
                    Priority = "Medium",
                    TaskDate = DateTime.Now,
                    ListItemId = 2
                },
                new TaskItem
                {
                    TaskName = "Call mom",
                    IsCompleted = false,
                    Priority = "Low",
                    TaskDate = DateTime.Now.AddDays(1),
                    ListItemId = 3
                },
                new TaskItem
                {
                    TaskName = "Call dad",
                    IsCompleted = false,
                    Priority = "Low",
                    TaskDate = DateTime.Now.AddDays(2),
                    ListItemId = 3
                }
            };
        }
    }
}
