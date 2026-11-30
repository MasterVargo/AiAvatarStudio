using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAvatar.Client.Models;

public enum AvatarEmotion
{
    Neutral,
    Smile,
    Sad,
    Angry,
    Surprised
}

public class ChatMessage
{
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}

public class AiResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public AvatarEmotion Emotion { get; set; } = AvatarEmotion.Neutral;
}

