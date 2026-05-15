namespace ChronusTodoApp.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
