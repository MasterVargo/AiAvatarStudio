using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using AiAvatar.Client.Models;
using AiAvatar.Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AiAvatar.Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IChatService _chatService;

    [ObservableProperty]
    private string _avatarName = "Алиса (Кибер-ассистент)";

    [ObservableProperty]
    private string _currentDialogueText = "Система запущена. Привет! Я готова к диалогу.";

    [ObservableProperty]
    private string _currentSpritePath = "/Assets/neutral.png";

    [ObservableProperty]
    private string _backgroundPath = "/Assets/bg_room.jpg";

    [ObservableProperty]
    private string _userInput = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    public ObservableCollection<ChatMessage> MessageHistory { get; } = new();

    public MainViewModel()
    {
        _chatService = new MockChatService();
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(UserInput) || IsBusy)
            return;

        var prompt = UserInput.Trim();
        UserInput = string.Empty;

        MessageHistory.Add(new ChatMessage { Sender = "Вы", Text = prompt });
        IsBusy = true;
        CurrentDialogueText = "...";

        try
        {
            var response = await _chatService.SendMessageAsync(AvatarName, prompt);

            CurrentDialogueText = response.Reply;
            CurrentSpritePath = GetSpriteByEmotion(response.Emotion);
            MessageHistory.Add(new ChatMessage { Sender = AvatarName, Text = response.Reply });
        }
        catch (Exception ex)
        {
            CurrentDialogueText = $"[Ошибка связи с сервером]: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string GetSpriteByEmotion(AvatarEmotion emotion) => emotion switch
    {
        AvatarEmotion.Smile => "/Assets/smile.png",
        AvatarEmotion.Sad => "/Assets/sad.png",
        AvatarEmotion.Angry => "/Assets/angry.png",
        AvatarEmotion.Surprised => "/Assets/surprised.png",
        _ => "/Assets/neutral.png"
    };
}
