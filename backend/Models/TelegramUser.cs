namespace backend.Models;

public class TelegramUser
{
    public Guid Id { get; set; }
    public required string TelegramId { get; set; }
    public required string FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Username { get; set; }
    public string? PhotoUrl { get; set; }
    public required long AuthDate { get; set; }
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
}
