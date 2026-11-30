using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAvatar.Client.Models;

namespace AiAvatar.Client.Services
{
    public interface IChatService
    {
        Task<AiResponseDto> SendMessageAsync(string avatarName, string userMessage);
    }

    public class MockChatService : IChatService
    {
        public async Task<AiResponseDto> SendMessageAsync(string avatarName, string userMessage)
        {
            // Имитация задержки генерации ответа нейросетью
            await Task.Delay(700);

            var lower = userMessage.ToLower();

            if (lower.Contains("привет") || lower.Contains("рад"))
            {
                return new AiResponseDto
                {
                    Emotion = AvatarEmotion.Smile,
                    Reply = $"Привет! Я {avatarName}. Отлично выглядишь сегодня! О чем поболтаем?"
                };
            }

            if (lower.Contains("груст") || lower.Contains("плохо") || lower.Contains("устал"))
            {
                return new AiResponseDto
                {
                    Emotion = AvatarEmotion.Sad,
                    Reply = "Мне жаль это слышать... Хочешь, просто посидим молча или обсудим, что случилось?"
                };
            }

            if (lower.Contains("дурак") || lower.Contains("бесишь"))
            {
                return new AiResponseDto
                {
                    Emotion = AvatarEmotion.Angry,
                    Reply = "Эй! Вообще-то это было обидно. Следи за словами."
                };
            }

            return new AiResponseDto
            {
                Emotion = AvatarEmotion.Neutral,
                Reply = $"Хм, интересная мысль про «{userMessage}». Расскажи подробнее!"
            };
        }
    }
}
