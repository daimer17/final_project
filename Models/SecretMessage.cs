namespace OneTimeSecret.Models;

public class SecretMessage
{
    public int Id { get; set; }
    public string Token { get; set; } = Guid.NewGuid().ToString();
    public string Content { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
}