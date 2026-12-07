namespace AiAvatar.Server.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public List<Avatar> Avatars { get; set; } = new();
}

public class Avatar
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public string Name { get; set; } = string.Empty;
    public string AppearanceTags { get; set; } = string.Empty;
    public string PersonalityTags { get; set; } = string.Empty;
    public string BackgroundPath { get; set; } = "/Assets/bg_room.jpg";

    public List<ChatMessageEntity> Messages { get; set; } = new();
}

public class ChatMessageEntity
{
    public int Id { get; set; }
    public int AvatarId { get; set; }
    public Avatar? Avatar { get; set; }

    public string Sender { get; set; } = string.Empty; // "User" или имя аватара
    public string Text { get; set; } = string.Empty;
    public string Emotion { get; set; } = "Neutral";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
