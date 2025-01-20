using SQLite;

namespace BajraToDo.Models
{
    public class ListItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string ListName { get; set; }
        public int TaskCountForList { get; set; }
    }
}
