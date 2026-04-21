namespace backend.Models;

public class DiscordUser
{
    public Guid Id { get; set; }
    public required string DiscordId { get; set; }
    public required string Username { get; set; }
    public string? Avatar { get; set; }
    public required string AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
}
