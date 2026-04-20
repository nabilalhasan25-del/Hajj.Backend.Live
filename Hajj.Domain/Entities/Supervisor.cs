namespace Hajj.Domain.Entities;

public class Supervisor
{
    public Guid Id { get; set; }
    
    // The email used by the Supervisor to sign in via Google
    public string Email { get; set; } = string.Empty;
    
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key to the Group they supervise
    public Guid GroupId { get; set; }
    public Group? Group { get; set; } 
}
