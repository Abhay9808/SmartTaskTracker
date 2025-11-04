using System;

namespace SmartTaskTracker.Core.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "To Do"; // To Do, In Progress, Done
        public string Priority { get; set; } = "Medium"; // Low, Medium, High
        public int AssignedToUserId { get; set; }
        public User? AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
    }
}
