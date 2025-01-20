using SQLite;

namespace BajraToDo.Models
{
    public class TaskItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public bool IsCompleted { get; set; }
        public string Priority { get; set; }
        public DateTime TaskDate { get; set; }
        public int ListItemId { get; set; }

    }

}
