using System.Text.Json.Serialization;

namespace študencki_organizator.Models
{
    public sealed class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; } = DateTime.Today;
        public TaskPriority Priority { get; set; } = TaskPriority.Srednja;
        public bool IsCompleted { get; set; }

        [JsonIgnore]
        public bool IsOverdue => !IsCompleted && DueDate.Date < DateTime.Today;
    }
}
