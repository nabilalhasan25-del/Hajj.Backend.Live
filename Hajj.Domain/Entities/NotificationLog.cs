namespace Hajj.Domain.Entities;

public class NotificationLog
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? TargetTopic { get; set; } // e.g. "all", "group_5"
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public Guid? SentByUserId { get; set; }
}
