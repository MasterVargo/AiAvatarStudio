using AiAvatar.Server.Data;
using AiAvatar.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiAvatar.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly AppDbContext _db;

    public ChatController(AppDbContext db)
    {
        _db = db;
    }

    // Получить список всех аватаров
    [HttpGet("avatars")]
    public async Task<IActionResult> GetAvatars()
    {
        var avatars = await _db.Avatars.ToListAsync();
        return Ok(avatars);
    }

    // Получить историю сообщений конкретного аватара
    [HttpGet("history/{avatarId}")]
    public async Task<IActionResult> GetHistory(int avatarId)
    {
        var messages = await _db.Messages
            .Where(m => m.AvatarId == avatarId)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();
        return Ok(messages);
    }

    // Отправить сообщение аватару и сохранить диалог в БД
    [HttpPost("send")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
    {
        var avatar = await _db.Avatars.FindAsync(request.AvatarId);
        if (avatar == null) return NotFound("Аватар не найден");

        // 1. Сохраняем сообщение пользователя в SQLite
        var userMsg = new ChatMessageEntity
        {
            AvatarId = avatar.Id,
            Sender = "Вы",
            Text = request.Text,
            Emotion = "Neutral"
        };
        _db.Messages.Add(userMsg);

        // 2. Генерируем ответ (пока заглушка, следующим шагом подключим Ollama)
        var (reply, emotion) = GenerateSimpleReply(avatar.Name, request.Text);

        // 3. Сохраняем ответ ИИ в SQLite
        var aiMsg = new ChatMessageEntity
        {
            AvatarId = avatar.Id,
            Sender = avatar.Name,
            Text = reply,
            Emotion = emotion
        };
        _db.Messages.Add(aiMsg);
        await _db.SaveChangesAsync();

        return Ok(new { Reply = reply, Emotion = emotion });
    }

    private static (string reply, string emotion) GenerateSimpleReply(string name, string text)
    {
        var lower = text.ToLower();
        if (lower.Contains("привет"))
            return ($"Привет! Я {name}, и наше общение теперь сохраняется в базу данных!", "Smile");
        if (lower.Contains("груст") || lower.Contains("устал"))
            return ("Не переживай, мы всё успеем сдать вовремя. Расскажи, что случилось?", "Sad");

        return ($"Я запомнила твое сообщение: «{text}». Оно уже в SQLite!", "Neutral");
    }
}

public record SendMessageRequest(int AvatarId, string Text);
