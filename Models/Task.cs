using System;

namespace tasks_manager.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime Data { get; set; }
        public EnumStatusTasks Status { get; set; }
    }
}
